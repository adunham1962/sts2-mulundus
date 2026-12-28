using MegaCrit.Sts2.Core.Models;

namespace STS2_Mulundus.STS2_MulundusCode.Extensions;

public static class CardSubtypeExtensions
{
    public static IEnumerable<string> GetSubtypeNames(
        this CardModel card)
    {

        if (card.Tags.Contains(MulundusTags.Stance))
            yield return "Stance";
        
        if (card.Tags.Contains(MulundusTags.Water))
            yield return "Water";
    }
}