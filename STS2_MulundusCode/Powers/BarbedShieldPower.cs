using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class BarbedShieldPower : STS2_MulundusPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromPower<ThornsPower>()];

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    internal bool IsIncomingAttack(Creature target, Creature? dealer, ValueProp props) =>
        target == Owner && Owner.IsAlive && dealer is not null &&
        dealer.Side != Owner.Side && props.IsPoweredAttack();

    internal async Task ConsumeCharge(PlayerChoiceContext choiceContext)
    {
        Flash();
        if (Amount <= 1)
            await PowerCmd.Remove(this);
        else
            await PowerCmd.ModifyAmount(choiceContext, this, -1, Owner, null);
    }

    public override async Task BeforeDamageReceived(PlayerChoiceContext choiceContext, Creature target, decimal amount,
        ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        // An incoming hit uses the charge even when there are no Thorns to amplify.
        // When Thorns are present, BarbedShieldThornsPatch consumes it instead.
        if (IsIncomingAttack(target, dealer, props) && Owner.GetPowerAmount<ThornsPower>() <= 0)
            await ConsumeCharge(choiceContext);
    }

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side == Owner.Side && participants.Contains(Owner))
            await PowerCmd.Remove(this);
    }
}
