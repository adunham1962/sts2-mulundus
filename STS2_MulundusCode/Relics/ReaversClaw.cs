using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using STS2_Mulundus.STS2_MulundusCode.Enchantments;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class ReaversClaw : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool HasUponPickupEffect => true;

    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/reavers_claw.png";

    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<Rot>();

    public override async Task AfterObtained()
    {
        var enchantment = ModelDb.Enchantment<Rot>();

        var eligibleCards = PileType.Deck.GetPile(Owner).Cards.Where(enchantment.CanEnchant).ToList();

        var count = Math.Min(3, eligibleCards.Count);

        if (count == 0)
            return;

        var prefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, count);

        var selectedCards = await CardSelectCmd.FromDeckForEnchantment(eligibleCards, enchantment, 1, prefs);

        foreach (var card in selectedCards.ToList())
        {
            CardCmd.Enchant<Rot>(card, 1M);
            CardCmd.Preview(card);
        }
    }
}