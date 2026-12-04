using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Common;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class BloomPower : CustomTemporaryPowerModelWrapper<Bloom, StrengthPower>
{
    // ARTIST: GOWI (flaticon.com)
    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/bloom_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/bloom_power.png";
    public override AbstractModel OriginModel => ModelDb.Card<Bloom>();
}