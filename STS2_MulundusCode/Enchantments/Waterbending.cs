using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk;

namespace STS2_Mulundus.STS2_MulundusCode.Enchantments;

public class Waterbending : CustomEnchantmentModel
{
    
    protected override string CustomIconPath => "res://STS2_Mulundus/images/enchantments/waterbending.png";

    public override bool CanEnchant(CardModel card)
    {
        if (card.HasEbb() || card.HasFlow())
            return false;

        return base.CanEnchant(card) &&
               !card.Keywords.Contains(CardKeyword.Unplayable) &&
               !card.EnergyCost.CostsX;
    }
}