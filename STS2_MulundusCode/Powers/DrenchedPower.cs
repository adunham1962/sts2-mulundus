using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class DrenchedPower : CustomPowerModel
{
    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/drenched_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/drenched_power.png";
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var card = cardPlay.Card;

        var consumesWater =
            card.IsWater() &&
            (card.Type == CardType.Attack || card.GainsBlock);

        var consumesFire = card.IsFire();
        var consumesWood = card.IsWood() &&
                           (
                               (card.DynamicVars.ContainsKey("ThornsPower") &&
                                card.DynamicVars["ThornsPower"].BaseValue > 0)
                               ||
                               (card.DynamicVars.ContainsKey("ConstrictPower") &&
                                card.DynamicVars["ConstrictPower"].BaseValue > 0)
                           );

        if (!consumesWater && !consumesFire && !consumesWood)
            return;

        if (cardPlay.Card.IsFire())
        {
            await DamageCmd.Attack(Amount).TargetingAllOpponents(CombatState).Execute(choiceContext);
        }
        
        switch (cardPlay.Card.TargetType)
        {
            case TargetType.Self:
                if (Owner == card.Owner.Creature)
                    await PowerCmd.Remove(this);
                break;
            case TargetType.AllEnemies:
            {
                if (Owner.IsEnemy)
                    await PowerCmd.Remove(this);
                break;
            }
            case TargetType.AllAllies:
            {
                if (Owner.IsPlayer)
                    await PowerCmd.Remove(this);
                break;
            }
            case TargetType.AnyEnemy:
            case TargetType.RandomEnemy:
            case TargetType.AnyPlayer:
            case TargetType.AnyAlly:
                if (Owner == cardPlay.Target)
                    await PowerCmd.Remove<DrenchedPower>(cardPlay.Target);
                break;
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side is CombatSide.Enemy && Owner.HasPower<DrenchedPower>())
        {
            await CommonActions.Apply<DrenchedPower>(choiceContext, Owner, null, -1);
        }
    }
    
    public override decimal ModifyPowerAmountGivenAdditive(PowerModel power, Creature giver, decimal amount, Creature? target, CardModel? cardSource)
    {
        if (amount <= 0 || cardSource?.IsWood() != true || target != Owner)
            return 0m;

        return power is ThornsPower or ConstrictPower ? Amount : 0m;
    }
}