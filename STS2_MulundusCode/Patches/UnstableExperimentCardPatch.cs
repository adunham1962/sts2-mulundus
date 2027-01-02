using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace STS2_Mulundus.STS2_MulundusCode.Patches;

public static class UnstableExperimentCardPatch
{
    private static readonly SavedSpireField<CardModel, bool> IsExperimental =
        new(() => false, "STS2_Mulundus_UnstableExperiment");

    public static void Apply(CardModel card)
    {
        IsExperimental[card] = true;
        InfiniteDriftCostPatch.ApplyCost(card, 1);
        if (!card.Keywords.Contains(CardKeyword.Ethereal))
            card.AddKeyword(CardKeyword.Ethereal);
    }

    [HarmonyPatch(typeof(CardModel), nameof(CardModel.FromSerializable))]
    private static class RestoreEthereal
    {
        [HarmonyPostfix]
        private static void Postfix(CardModel __result)
        {
            if (IsExperimental[__result] && !__result.Keywords.Contains(CardKeyword.Ethereal))
                __result.AddKeyword(CardKeyword.Ethereal);
        }
    }

    [HarmonyPatch(typeof(CardEnergyCost), "Clone")]
    private static class CopyMarker
    {
        [HarmonyPostfix]
        private static void Postfix(CardModel ____card, CardModel newCard)
        {
            if (IsExperimental[____card])
                IsExperimental[newCard] = true;
        }
    }
}
