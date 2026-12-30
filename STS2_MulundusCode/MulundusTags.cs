using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using STS2_Mulundus.STS2_MulundusCode.Enchantments;

namespace STS2_Mulundus.STS2_MulundusCode;

public static class MulundusTags
{
    [CustomEnum] public static CardTag Stance;

    [CustomEnum] public static CardTag Water;
    
    [CustomEnum] public static CardTag Fire;
    
    [CustomEnum] public static CardTag Wood;

    public static bool IsWood(this CardModel card)
    {
        return card.Tags.Contains(Wood);
    }
    
    public static bool IsWater(this CardModel card)
    {
        return card.Tags.Contains(Water) || card.Enchantment is Waterbending;
    }

    public static bool IsFire(this CardModel card)
    {
        return card.Tags.Contains(Fire) || card.Enchantment is Firebending;
    }
}