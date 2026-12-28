using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace STS2_Mulundus.STS2_MulundusCode.Enchantments;

public class Waterbending : CustomEnchantmentModel
{
    
    protected override string CustomIconPath => "res://STS2_Mulundus/images/enchantments/waterbending.png";

    public override bool CanEnchant(CardModel card)
    {
        return base.CanEnchant(card) &&
               !card.IsWater() &&
               !card.Keywords.Contains(CardKeyword.Unplayable);
    }
}