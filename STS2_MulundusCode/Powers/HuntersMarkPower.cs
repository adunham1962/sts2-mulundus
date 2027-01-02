using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class HuntersMarkPower : CustomPowerModel
{
    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/hunters_mark_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/hunters_mark_power.png";

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? cardPlay)
    {
        return target is not null && target == Owner && cardSource is not null && cardSource.Type == CardType.Attack ? Amount : 0;
    }
}