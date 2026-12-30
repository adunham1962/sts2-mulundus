using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace STS2_Mulundus.STS2_MulundusCode.Enchantments;

public class Firebending : CustomEnchantmentModel
{
    protected override string CustomIconPath => "res://STS2_Mulundus/images/enchantments/firebending.png";

    public override bool CanEnchant(CardModel card)
    {
        return base.CanEnchant(card) && !card.IsFire() && !card.Keywords.Contains(CardKeyword.Unplayable);
    }
}