using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using STS2_Mulundus.STS2_MulundusCode.Cards.Curse;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class WitchsFavor : STS2_MulundusRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Ancient;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromCard<WitchsCurse>()
    ];

    // Artist: max.icons (flaticon.com) and Austin (creator of STS2_Mulundus)
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/witchs_favor.png";
    
    public override async Task AfterObtained()
    {
        var cards = PileType.Deck.GetPile(Owner).Cards.Where(c =>
            c.Keywords.Contains(CardKeyword.Exhaust) || c.Keywords.Contains(CardKeyword.Ethereal));

        foreach (var card in cards)
        {
            if (card.Keywords.Contains(CardKeyword.Ethereal))
                card.RemoveKeyword(CardKeyword.Ethereal);
            if (card.Keywords.Contains(CardKeyword.Exhaust))
                card.RemoveKeyword(CardKeyword.Exhaust);
        }
        
        var cardPileAddResultList = new List<CardPileAddResult>(1);
        var c = ModelDb.Card<WitchsCurse>();
        var cardPileAddResult = await CardPileCmd.Add(Owner.RunState.CreateCard(c, Owner), PileType.Deck);
        cardPileAddResultList.Add(cardPileAddResult);
        CardCmd.PreviewCardPileAdd(cardPileAddResultList, 2f);
    }
}