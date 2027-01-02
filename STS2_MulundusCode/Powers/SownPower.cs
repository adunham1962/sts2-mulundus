using STS2_Mulundus.STS2_MulundusCode.Cards.Token;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2_Mulundus.STS2_MulundusCode.Extensions;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class SownPower : STS2_MulundusPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromKeyword(HeartwoodRangerKeywords.Cultivate), HoverTipFactory.FromKeyword(MulundusKeywords.Consume), HoverTipFactory.FromCard<Goodberry>()];

    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/sown_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/sown_power.png";

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private HashSet<CardModel>? _randomHitCards;

    public override Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target,
        DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target == Owner && cardSource is { TargetType: TargetType.RandomEnemy } &&
            dealer == cardSource.Owner.Creature && cardSource.IsWater())
        {
            (_randomHitCards ??= []).Add(cardSource);
        }

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        var randomHit = _randomHitCards?.Remove(card) == true;
        if (!card.IsWater() || !Owner.IsAlive || Owner.GetPower<SownPower>() != this ||
            !cardPlay.TargetsCreature(Owner, randomHit))
            return;

        var energy = cardPlay.Resources.EnergySpent;
        if (energy <= 0) return;

        Flash();
        await PowerCmd.ModifyAmount(choiceContext, this, energy, card.Owner.Creature, card);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != Owner.Side || !participants.Contains(Owner) || !Owner.IsAlive ||
            Owner.Player is not { } player || Owner.CombatState is not { } combat || Amount < 10)
            return;

        Flash();
        await PowerCmd.ModifyAmount(choiceContext, this, -10, Owner, null);
        var berry = combat.CreateCard<Goodberry>(player);
        await CardPileCmd.AddGeneratedCardToCombat(berry, PileType.Hand, player);
    }
}
