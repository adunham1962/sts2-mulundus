using MegaCrit.Sts2.Core.Models;

namespace STS2_Mulundus.STS2_MulundusCode.Extensions;

public static class CardSubtypeExtensions
{
    public static IEnumerable<string> GetSubtypeNames(
        this CardModel card)
    {

        if (card.Tags.Contains(MulundusTags.Stance))
            yield return "Stance";
        
        if (card.IsWater())
            yield return "Water";

        if (card.Tags.Contains(MulundusTags.Fire))
        {
            yield return "Fire";
        }
        
        if (card.Tags.Contains(MulundusTags.Wood))
        {
            yield return "Wood";
        }
    }
}