using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Cards.Token;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class CrispAleStrengthPower : CustomTemporaryPowerModelWrapper<CrispAle, StrengthPower>
{
    public override AbstractModel OriginModel => ModelDb.Card<CrispAle>();
    
    // ARTIST: Ylivdesign (flaticon.com)
    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/crisp_ale_strength_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/crisp_ale_strength_power.png";
}