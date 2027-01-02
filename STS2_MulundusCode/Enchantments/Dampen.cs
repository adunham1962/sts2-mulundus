using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;

namespace STS2_Mulundus.STS2_MulundusCode.Enchantments;

public class Dampen : CustomEnchantmentModel
{
    protected override string CustomIconPath => Godot.ResourceLoader.Exists("res://STS2_Mulundus/images/enchantments/dampen.png")
        ? "res://STS2_Mulundus/images/enchantments/dampen.png"
        : "res://STS2_Mulundus/images/enchantments/tipsy.png";

    private bool _usedThisCombat;

    public override bool CanEnchant(CardModel card) =>
        base.CanEnchant(card) && card.Type == CardType.Skill &&
        card.Enchantment is null && !card.EnergyCost.CostsX &&
        !card.Keywords.Contains(CardKeyword.Unplayable);

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (_usedThisCombat || card != Card || card.EnergyCost.CostsX || originalCost < 0)
            return false;

        modifiedCost = originalCost + 1m;
        return true;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card != Card || _usedThisCombat)
            return Task.CompletedTask;

        _usedThisCombat = true;
        Card.InvokeEnergyCostChanged();
        return Task.CompletedTask;
    }

    public override Task BeforeCombatStart()
    {
        _usedThisCombat = false;
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _usedThisCombat = false;
        return Task.CompletedTask;
    }
}
