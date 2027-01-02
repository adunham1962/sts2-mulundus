using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class BloomingFormPower() : CustomPowerModel()
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromPower<StrengthPower>()];

    
    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/blooming_form_power.png";

    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/blooming_form_power.png";

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner.Player || !cardPlay.Card.IsWood() || !Owner.IsAlive)
            return;

        Flash();
        await PowerCmd.Apply<BloomingFormStrengthPower>(choiceContext, Owner, Amount, Owner, null);
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}