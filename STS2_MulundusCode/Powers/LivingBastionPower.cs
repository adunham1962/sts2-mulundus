using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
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


    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromKeyword(HeartwoodRangerKeywords.Sow)];

    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != Owner.Side || !participants.Contains(Owner) || !Owner.IsAlive) return;
        Flash();
        await CreatureCmd.Heal(Owner, Amount * 2);
        await PowerCmd.Apply<SownPower>(choiceContext, Owner, Amount, Owner, null);
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}