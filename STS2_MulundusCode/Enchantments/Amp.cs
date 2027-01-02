using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace STS2_Mulundus.STS2_MulundusCode.Enchantments;

public class Amp : CustomEnchantmentModel
{
    protected override string CustomIconPath => Godot.ResourceLoader.Exists("res://STS2_Mulundus/images/enchantments/amp.png")
        ? "res://STS2_Mulundus/images/enchantments/amp.png"
        : "res://STS2_Mulundus/images/enchantments/astral_reinforcement.png";

    private bool _usedThisCombat;

    public override bool CanEnchant(CardModel card) =>
        base.CanEnchant(card) && card.Type == CardType.Attack &&
        card.Enchantment is null && !card.Keywords.Contains(CardKeyword.Unplayable);

    public override decimal EnchantDamageMultiplicative(decimal originalDamage, ValueProp props) =>
        _usedThisCombat ? 1m : 2m;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card != Card || _usedThisCombat)
            return;

        _usedThisCombat = true;
        if (Card.Owner.Creature.IsAlive)
            await CardPileCmd.Draw(choiceContext, 1, Card.Owner);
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
