using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Common;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class WitherStrengthPower : TemporaryStrengthPower, ICustomPower
{
    public string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/necrotic_wave_power.png";
    public string CustomBigIconPath => "res://STS2_Mulundus/images/powers/necrotic_wave_power.png";

    public override AbstractModel OriginModel => ModelDb.Card<Wither>();
}
