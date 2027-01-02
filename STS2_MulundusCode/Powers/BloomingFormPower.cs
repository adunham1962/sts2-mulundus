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
        [..base.ExtraHoverTips, HoverTipFactory.FromKeyword(CardKeyword.Exhaust), HoverTipFactory.FromKeyword(HeartwoodRangerKeywords.Sow), HoverTipFactory.FromPower<SownPower>()];

    
    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/blooming_form_power.png";

    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/blooming_form_power.png";

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (card.Owner != Owner.Player || !Owner.IsAlive)
            return;

        Flash();
        await PowerCmd.Apply<SownPower>(choiceContext, Owner, Amount, Owner, null);
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}