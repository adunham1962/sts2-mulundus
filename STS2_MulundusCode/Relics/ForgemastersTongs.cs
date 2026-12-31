using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class ForgemastersTongs : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/forgemasters_tongs.png";

    private const int UpgradeCount = 2;

    public override async Task AfterCombatVictory(CombatRoom room)
    {
        if (room.RoomType != RoomType.Elite)
            return;

        var eligibleCount = PileType.Deck.GetPile(Owner).Cards.Count(card => card.IsUpgradable);
        var count = Math.Min(UpgradeCount, eligibleCount);

        if (count == 0)
            return;

        Flash();

        var prefs = new CardSelectorPrefs(CardSelectorPrefs.UpgradeSelectionPrompt, count);
        var selectedCards = await CardSelectCmd.FromDeckForUpgrade(Owner, prefs);

        foreach (var card in selectedCards.ToList())
        {
            CardCmd.Upgrade(card);
        }
    }
}
