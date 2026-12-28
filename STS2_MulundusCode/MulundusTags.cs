using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace STS2_Mulundus.STS2_MulundusCode;

public static class MulundusTags
{
    [CustomEnum] public static CardTag Stance;

    [CustomEnum] public static CardTag Water;
    
    public static bool IsWater(this CardModel card)
    {
        return card.Tags.Contains(Water);
    }
}