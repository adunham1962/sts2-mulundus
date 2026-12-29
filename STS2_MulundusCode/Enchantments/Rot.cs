using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace STS2_Mulundus.STS2_MulundusCode.Enchantments;

public class Rot : CustomEnchantmentModel
{
    protected override string CustomIconPath => "res://STS2_Mulundus/images/enchantments/rot.png";

    public override bool CanEnchant(CardModel card)
    {
        return base.CanEnchant(card) &&
               card.Type == CardType.Attack;
    }

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (cardSource != Card || dealer != Card.Owner.Creature || !target.IsMonster || !target.IsAlive || result.UnblockedDamage <= 0)
            return;

        await PowerCmd.Apply<PoisonPower>(choiceContext, target, result.UnblockedDamage, dealer, Card);
    }
}