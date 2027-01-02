using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Rare;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class MartialDanceDexterityPower : TemporaryDexterityPower, ICustomPower
{
    public string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/martial_dance_temp_dex_power.png";
    public string CustomBigIconPath => "res://STS2_Mulundus/images/powers/martial_dance_temp_dex_power.png";

    public override AbstractModel OriginModel => ModelDb.Card<MartialDance>();
}
