using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger;

public abstract class HeartWoodRangerCard(int cost, CardType type, CardRarity rarity, TargetType target) :
    MulundusCard(cost, type, rarity, target)
{
    
    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        var rangerCard = card as HeartWoodRangerCard;
        if (rangerCard == this && card.IsGrim())
        {
            await PlayAgainstRandom(card, choiceContext);
            await CardPileCmd.Add(rangerCard, PileType.Exhaust);
        }
    }
    
    //Image size:
    //Normal art: 1000x760 (Using 500x380 should also work, it will simply be scaled.)
    //Full art: 606x852
    //public override string CustomPortraitPath => "Cilef Base Upscale.png".BigCardImagePath();

    //Smaller variants of card images for efficiency:
    //Smaller variant of fullart: 250x350
    //Smaller variant of normalart: 250x190
}