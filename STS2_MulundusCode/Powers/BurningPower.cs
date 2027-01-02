using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;
public class BurningPower : STS2_MulundusPower
{
    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/burning_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/burning_power.png";

    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner) || !Owner.IsAlive || Amount <= 0)
            return;

        Flash();

        await CreatureCmd.Damage(choiceContext, Owner, Amount, ValueProp.Unblockable | ValueProp.Unpowered, Owner);

        if (!Owner.IsAlive || Owner.GetPower<BurningPower>() != this)
            return;

        var decay = Math.Max(1, Amount / 2);

        await PowerCmd.ModifyAmount(choiceContext, this, -decay, null, null);
    }
}