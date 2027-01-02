using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Cards.Token;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class CarboLoadPower : STS2_MulundusPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromCard<Goodberry>(), HoverTipFactory.FromKeyword(HeartwoodRangerKeywords.Sow), HoverTipFactory.FromPower<SownPower>()];

    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/carbo_load_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/carbo_load_power.png";

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card is not Goodberry || cardPlay.Card.Owner != Owner.Player ||
            CombatState.CurrentSide != Owner.Side || !Owner.IsAlive)
            return;

        Flash();
        await PowerCmd.Apply<SownPower>(choiceContext, Owner, Amount, Owner, null);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side == Owner.Side && participants.Contains(Owner))
            await PowerCmd.Remove(this);
    }
}
