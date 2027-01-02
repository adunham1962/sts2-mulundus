using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Rare;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class BloomingFormStrengthPower : TemporaryStrengthPower, ICustomPower
{
    public string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/blooming_form_power.png";
    public string CustomBigIconPath => "res://STS2_Mulundus/images/powers/blooming_form_power.png";

    public override AbstractModel OriginModel => ModelDb.Card<BloomingForm>();
}
