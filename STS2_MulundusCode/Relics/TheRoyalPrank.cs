using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class TheRoyalPrank : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/the_royal_prank.png";
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.Static(StaticHoverTip.Transform)];

    private bool _transformed;
    [SavedProperty]
    public bool Transformed
    {
        get => _transformed;
        set { AssertMutable(); _transformed = value; }
    }

    public override CardCreationOptions ModifyCardRewardCreationOptionsLate(Player player, CardCreationOptions options)
    {
        if (player != Owner || Owner.RunState.CurrentActIndex != 0) return options;
        var filter = options.CardPoolFilter;
        var rare = new CardCreationOptions(options.CardPools, options.Source, CardRarityOddsType.Uniform,
            c => c.Rarity == CardRarity.Rare && (filter?.Invoke(c) ?? true)).WithFlags(options.Flags);
        if (options.RngOverride is { } rng) rare.WithRngOverride(rng);
        if (rare.GetPossibleCards(player).Take(3).Count() < 3)
            rare.WithCardPools([player.Character.CardPool]).WithFilter(c => c.Rarity == CardRarity.Rare);
        return rare;
    }

    // Some event rewards supply their cards directly instead of using creation options.
    public override bool TryModifyCardRewardOptionsLate(Player player, List<CardCreationResult> cardRewardOptions,
        CardCreationOptions creationOptions)
    {
        if (player != Owner || Owner.RunState.CurrentActIndex != 0) return false;
        var used = cardRewardOptions.Where(r => r.Card.Rarity == CardRarity.Rare)
            .Select(r => r.Card.CanonicalInstance).ToList();
        var changed = false;
        foreach (var result in cardRewardOptions.Where(r => r.Card.Rarity != CardRarity.Rare))
        {
            var options = CardCreationOptions.ForNonCombatWithUniformOdds([player.Character.CardPool],
                c => c.Rarity == CardRarity.Rare);
            var candidates = options.GetPossibleCards(player).Except(used).ToList();
            if (candidates.Count == 0) continue;
            var replacement = player.RunState.CreateCard(candidates[player.PlayerRng.Rewards.NextInt(candidates.Count)], player);
            if (result.Card.IsUpgraded && replacement.IsUpgradable)
                CardCmd.Upgrade(replacement, CardPreviewStyle.None);
            used.Add(replacement.CanonicalInstance);
            result.ModifyCard(replacement, this);
            changed = true;
        }
        return changed;
    }

    public override async Task AfterActEntered()
    {
        if (Owner.RunState.CurrentActIndex != 1 || Transformed) return;
        Transformed = true;
        var transformations = PileType.Deck.GetPile(Owner).Cards
            .Where(c => c.Rarity == CardRarity.Rare && c.IsTransformable)
            .Select(c => new CardTransformation(c)).ToList();
        if (transformations.Count == 0) return;
        Flash();
        await CardCmd.Transform(transformations, Owner.PlayerRng.Transformations);
    }
}
