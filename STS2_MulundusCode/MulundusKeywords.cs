using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace STS2_Mulundus.STS2_MulundusCode;

public static class MulundusKeywords
{
    [CustomEnum, KeywordProperties(AutoKeywordPosition.None)]
    public static CardKeyword Absorb;
    [CustomEnum, KeywordProperties(AutoKeywordPosition.None)]
    public static CardKeyword Consume;
    [CustomEnum, KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Dexterous;
    [CustomEnum, KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Brutish;
    
    public static bool IsDexterous(this CardModel card)
    {
        return card.Keywords.Contains(Dexterous);
    }

    public static bool IsBrutish(this CardModel card)
    {
        return card.Keywords.Contains(Brutish);
    }
}