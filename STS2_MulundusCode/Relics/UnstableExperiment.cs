using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.RelicPools;
using STS2_Mulundus.STS2_MulundusCode.Patches;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class UnstableExperiment : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/unstable_experiment.png";
    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CardKeyword.Ethereal),
        HoverTipFactory.Static(StaticHoverTip.Transform)
    ];

    public override async Task AfterObtained()
    {
        var loss = Math.Min(5, Owner.Creature.MaxHp - 1);
        if (loss > 0)
            await CreatureCmd.LoseMaxHp(new ThrowingPlayerChoiceContext(), Owner.Creature, loss, false);

        var count = Math.Min(5, PileType.Deck.GetPile(Owner).Cards.Count(c => c.IsTransformable));
        if (count == 0)
            return;

        var prefs = new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, count);
        var selected = (await CardSelectCmd.FromDeckForTransformation(Owner, prefs)).ToList();
        var rng = Owner.PlayerRng.Transformations;

        foreach (var original in selected)
        {
            var pool = CardFactory.GetDefaultTransformationOptions(original, false)
                .Where(card => !card.EnergyCost.CostsX).ToList();
            if (pool.Count == 0)
                continue;

            var replacement = CardFactory.CreateRandomCardForTransform(original, pool, false, rng);
            UnstableExperimentCardPatch.Apply(replacement);
            var result = await CardCmd.Transform(original, replacement);
            if (result?.cardAdded is { } added)
                UnstableExperimentCardPatch.Apply(added);
        }
    }
}
