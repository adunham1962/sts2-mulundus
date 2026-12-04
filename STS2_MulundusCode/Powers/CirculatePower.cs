using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Uncommon;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class CirculatePower : CustomTemporaryPowerModelWrapper<Circulate, DexterityPower>
{
    public override AbstractModel OriginModel => ModelDb.Card<Circulate>();
    // ARTIST: Smashicons (flaticon.com)
    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/circulate_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/circulate_power.png";
}