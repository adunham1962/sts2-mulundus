using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace STS2_Mulundus.STS2_MulundusCode.Patches;

public static class InfiniteDriftCostPatch
{
    // The native custom base cost is cloned, but it is not included in SerializableCard.
    // Keep a separate saved value per card instance without occupying its enchantment slot.
    public static readonly SavedSpireField<CardModel, int> DriftCost =
        new(() => -1, "STS2_Mulundus_InfiniteDriftCost");

    public static void ApplyCost(CardModel card, int cost)
    {
        DriftCost[card] = cost;
        card.EnergyCost.SetCustomBaseCost(cost);
    }

    [HarmonyPatch(typeof(CardModel), nameof(CardModel.FromSerializable))]
    private static class RestoreCost
    {
        [HarmonyPostfix]
        private static void Postfix(CardModel __result)
        {
            var cost = DriftCost[__result];
            if (cost >= 0 && !__result.EnergyCost.CostsX)
                __result.EnergyCost.SetCustomBaseCost(cost);
        }
    }

    [HarmonyPatch(typeof(CardEnergyCost), "Clone")]
    private static class CopyCostMarker
    {
        [HarmonyPostfix]
        private static void Postfix(CardModel ____card, CardModel newCard)
        {
            var cost = DriftCost[____card];
            if (cost >= 0)
                DriftCost[newCard] = cost;
        }
    }

    [HarmonyPatch(typeof(CardEnergyCost), nameof(CardEnergyCost.SetCustomBaseCost))]
    private static class TrackCostChanges
    {
        [HarmonyPostfix]
        private static void Postfix(CardModel ____card, int newBaseCost)
        {
            // During deserialization, upgrades are replayed before the card has a pile.
            // Do not overwrite the saved cost until the card is actually in a pile.
            if (DriftCost[____card] >= 0 && ____card.Pile is not null)
                DriftCost[____card] = newBaseCost;
        }
    }
}
