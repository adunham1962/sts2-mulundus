using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class BleedPower : STS2_MulundusPower
{
    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/bleed_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/bleed_power.png";

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != Owner.Side || !participants.Contains(Owner) || !Owner.IsAlive || Amount <= 0)
            return;

        var attacked = CombatManager.Instance.History.Entries.OfType<CreatureAttackedEntry>()
            .Any(entry => entry.Actor == Owner && entry.HappenedThisTurn(CombatState));

        Flash();
        if (attacked)
            await CreatureCmd.Damage(choiceContext, Owner, Amount, ValueProp.Unpowered | ValueProp.Unblockable, Owner);
        else
            await PowerCmd.Remove(this);
    }
}
