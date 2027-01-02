using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class KiInfusedStrikesPower : CustomPowerModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromPower<WisdomPower>()];

    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/empowered_strikes_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/empowered_strikes_power.png";
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer == Owner && cardSource is not null && cardSource.Tags.Contains(CardTag.Strike))
        {
            return Amount * Owner.GetPowerAmount<WisdomPower>();
        }

        return 0;
    }
}