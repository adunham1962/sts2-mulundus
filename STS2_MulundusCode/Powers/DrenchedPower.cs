using MegaCrit.Sts2.Core.HoverTips;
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
using MegaCrit.Sts2.Core.ValueProps;
using STS2_Mulundus.STS2_MulundusCode.Extensions;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class DrenchedPower : CustomPowerModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromKeyword(MulundusKeywords.Consume), HoverTipFactory.FromKeyword(HeartwoodRangerKeywords.Sow), HoverTipFactory.FromPower<SownPower>()];

    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/drenched_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/drenched_power.png";
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // Random-target attacks may have no explicit CardPlay.Target. Track actual recipients
    // instead of treating every enemy as a target.
    private HashSet<CardModel>? _randomHitCards;

    public override Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target,
        DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target == Owner && cardSource is { TargetType: TargetType.RandomEnemy } &&
            dealer == cardSource.Owner.Creature &&
            (cardSource.IsWood() || cardSource.IsWater() || cardSource.IsFire()))
        {
            (_randomHitCards ??= []).Add(cardSource);
        }

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        var randomHit = _randomHitCards?.Remove(card) == true;

        var consumesWood = card.IsWood();
        var consumesWater = card.IsWater() && (card.Type == CardType.Attack || card.GainsBlock);
        var consumesFire = card.IsFire();
        if (!consumesWood && !consumesWater && !consumesFire)
            return;

        if (!cardPlay.TargetsCreature(Owner, randomHit) || Owner.GetPower<DrenchedPower>() != this)
            return;

        var amount = Amount;
        var caster = card.Owner.Creature;
        var combatState = CombatState;
        if (amount <= 0) return;

        // All matching elemental reactions use the same snapshot; consume only once.
        await PowerCmd.Remove(this);

        if (consumesWood && caster.IsAlive)
            await PowerCmd.Apply<SownPower>(choiceContext, caster, amount, caster, card);

        if (consumesFire && combatState.HittableEnemies.Count > 0)
            await DamageCmd.Attack(amount).TargetingAllOpponents(combatState).Execute(choiceContext);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side is CombatSide.Enemy && Owner.HasPower<DrenchedPower>())
        {
            await CommonActions.Apply<DrenchedPower>(choiceContext, Owner, null, -1);
        }
    }
}
