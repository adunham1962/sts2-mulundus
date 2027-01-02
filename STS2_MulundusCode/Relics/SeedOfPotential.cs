using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class SeedOfPotential : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/seed_of_potential.png";
    private int _rewardsTaken;

    [SavedProperty]
    public int RewardsTaken
    {
        get => _rewardsTaken;
        set
        {
            AssertMutable();
            _rewardsTaken = value;
            InvokeDisplayAmountChanged();
        }
    }

    public override bool ShowCounter => true;
    public override int DisplayAmount => RewardsTaken;

    public override Task AfterRewardTaken(Player player, Reward reward)
    {
        if (player != Owner || reward is not CardReward) return Task.CompletedTask;
        RewardsTaken++;
        if (RewardsTaken < 3) return Task.CompletedTask;
        RewardsTaken = 0;
        var cards = PileType.Deck.GetPile(Owner).Cards.Where(c => c.IsUpgradable).ToList();
        if (cards.Count > 0)
        {
            Flash();
            CardCmd.Upgrade(cards[Owner.PlayerRng.Rewards.NextInt(cards.Count)]);
        }
        return Task.CompletedTask;
    }
}
