using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using STS2_Mulundus.STS2_MulundusCode.Powers;
using MegaCrit.Sts2.Core.Models;

namespace STS2_Mulundus.STS2_MulundusCode;

public static class EmeraldMonkKeywords
{
    [CustomEnum, KeywordProperties(AutoKeywordPosition.None)]
    public static CardKeyword Sink;
    
    [CustomEnum, KeywordProperties(AutoKeywordPosition.None)]
    public static CardKeyword Stance;
    
    [CustomEnum, KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Ebb;

    [CustomEnum, KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Flow;

    [CustomEnum, KeywordProperties(AutoKeywordPosition.None)]
    public static CardKeyword Balanced;
    
    public static bool IsNaturallyBalanced(this Player player, CardModel? playingCard = null)
    {
        var hand = PileType.Hand.GetPile(player).Cards;
        var attacks = hand.Count(card => card.Type == CardType.Attack);
        var skills = hand.Count(card => card.Type == CardType.Skill);

        if (playingCard is not null && !hand.Contains(playingCard))
        {
            if (playingCard.Type == CardType.Attack) attacks++;
            if (playingCard.Type == CardType.Skill) skills++;
        }

        return attacks == skills;
    }

    public static bool IsBalanced(this Player player, CardModel? playingCard = null) =>
        player.Creature.HasPower<BalancePower>() || player.IsNaturallyBalanced(playingCard);

    public static bool HasEbb (this CardModel card) => card.Keywords.Contains(Ebb);
    
    public static bool HasFlow (this CardModel card) => card.Keywords.Contains(Flow);
    
    public static bool HasSink(this CardModel card)
    {
        return card.Keywords.Contains(Sink);
    }

    public static bool IsStance(this CardModel card)
    {
        return card.Keywords.Contains(Stance);
    }
}