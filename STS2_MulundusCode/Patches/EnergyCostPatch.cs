using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using STS2_Mulundus.STS2_MulundusCode.Enchantments;

namespace STS2_Mulundus.STS2_MulundusCode.Patches;

[HarmonyPatch (typeof(Hook))]
public static class EnergyCostPatch
{
    [HarmonyPatch(nameof(Hook.ModifyEnergyCostInCombat))]
    [HarmonyPostfix]
    public static void EbbAndFlowCostPatch(CardModel card, decimal originalCost, ref decimal __result)
    {
        if (card.EnergyCost.CostsX ||
            originalCost < 0 ||
            __result <= 0)
        {
            return;
        }
        
        var waterbending = card.Enchantment as Waterbending;
        
        // Ignore cards without any relevant keywords or enchantments.
        if (!card.HasEbb() &&
            !card.HasFlow() &&
            waterbending is null)
        {
            return;
        }
        
        var lastCard = CombatManager.Instance.History
            .CardPlaysFinished
            .LastOrDefault(e => e.Actor == card.Owner.Creature)
            ?.CardPlay.Card;
        
        if (lastCard is null)
            return;
        
        decimal reduction = 0;
        // Ebb
        if (card.HasEbb() && lastCard.Type == CardType.Attack)
            reduction += 1;
        // Flow
        if (card.HasFlow() && lastCard.Type == CardType.Skill)
            reduction += 1;
        // Waterbending
        if (waterbending is not null && lastCard.Type != card.Type)
            reduction += waterbending.Amount;
        
        __result = Math.Max(0m, __result - reduction);
    }
}