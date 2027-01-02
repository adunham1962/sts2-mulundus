using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using STS2_Mulundus.STS2_MulundusCode.Enchantments;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class ArbitersEarring : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/arbiters_earring.png";
    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        HoverTipFactory.FromEnchantment<Amp>().Concat(HoverTipFactory.FromEnchantment<Dampen>());

    public override async Task AfterObtained()
    {
        var amp = ModelDb.Enchantment<Amp>();
        var dampen = ModelDb.Enchantment<Dampen>();
        var deck = PileType.Deck.GetPile(Owner).Cards;
        var attacks = deck.Where(amp.CanEnchant).ToList();
        var skills = deck.Where(dampen.CanEnchant).ToList();
        var selected = new List<CardModel>();
        var usedCosts = new HashSet<int>();

        while (selected.Count < skills.Count)
        {
            var candidates = attacks.Where(card => !usedCosts.Contains(CostKey(card))).ToList();
            if (candidates.Count == 0)
                break;

            var prefs = new CardSelectorPrefs(
                new LocString("relics", "STS2_MULUNDUS-ARBITERS_EARRING.selectionScreenPrompt"), 0, 1)
            {
                RequireManualConfirmation = true
            };

            var card = (await CardSelectCmd.FromDeckForEnchantment(candidates, amp, 1, prefs)).FirstOrDefault();
            if (card is null || !candidates.Contains(card) || !usedCosts.Add(CostKey(card)))
                break;

            selected.Add(card);
        }

        // Only commit paired enchantments after selection is complete.
        foreach (var attack in selected)
        {
            CardCmd.Enchant<Amp>(attack, 1m);
            CardCmd.Preview(attack);
        }

        for (var i = 0; i < selected.Count; i++)
        {
            var index = Owner.RunState.Rng.Shuffle.NextInt(skills.Count);
            var skill = skills[index];
            skills.RemoveAt(index);
            CardCmd.Enchant<Dampen>(skill, 1m);
            CardCmd.Preview(skill);
        }
    }

    private static int CostKey(CardModel card) =>
        card.EnergyCost.CostsX ? -1 : card.EnergyCost.GetResolved();
}
