using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class IntelligencePower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // Artist: VectorPortal (flaticon.com)
    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/intelligence_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/intelligence_power.png";
}