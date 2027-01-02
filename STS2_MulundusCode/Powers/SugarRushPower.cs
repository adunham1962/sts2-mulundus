using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Cards.Token;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class SugarRushPower() : CustomPowerModel()
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromCard<Goodberry>(), HoverTipFactory.FromKeyword(CardKeyword.Ethereal)];

    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/sugar_rush_power.png";

    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/sugar_rush_power.png";

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card is Goodberry && cardPlay.Card.Owner == Owner.Player)
        {
            Flash();
            var drawnCards = await CardPileCmd.Draw(choiceContext, Amount, cardPlay.Card.Owner);
            foreach (var card in drawnCards)
            {
                if (!card.Keywords.Contains(CardKeyword.Ethereal))
                    card.AddKeyword(CardKeyword.Ethereal);
            }
        }
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}