using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class LivingBastionPower() : CustomPowerModel()
{
    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/living_bastion_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/living_bastion_power.png";


    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != CombatSide.Player) return;
        await CreatureCmd.Heal(Owner, Amount);
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}