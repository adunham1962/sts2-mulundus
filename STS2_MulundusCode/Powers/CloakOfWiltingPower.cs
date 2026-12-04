using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class CloakOfWiltingPower() : CustomPowerModel()
{
    // ARTISTS: Combo of Irfansusanto20 (flaticon.com), Magnific (flaticon.com), and Austin (owner of STS2_Mulundus)
    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/cloak_of_wilting_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/cloak_of_wilting_power.png";
    public override decimal ModifyMaxEnergy(Player player, decimal amount)
    {
        return player != Owner.Player ? amount : amount + Amount;
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}