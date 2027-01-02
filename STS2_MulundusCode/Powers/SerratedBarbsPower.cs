using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class SerratedBarbsPower : CustomPowerModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromPower<ThornsPower>(), HoverTipFactory.FromPower<BleedPower>()];

    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/serrated_barbs_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/serrated_barbs_power.png";

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result,
        ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || !Owner.IsAlive || dealer is not { IsMonster: true, IsAlive: true } ||
            dealer.Side == Owner.Side || !props.IsPoweredAttack() || Owner.GetPowerAmount<ThornsPower>() <= 0)
            return;

        Flash();
        await PowerCmd.Apply<BleedPower>(choiceContext, dealer, Amount, Owner, null);
    }
}
