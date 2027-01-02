using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using STS2_Mulundus.STS2_MulundusCode.Patches;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class TheInfiniteDrift : STS2_MulundusRelic
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.Static(StaticHoverTip.Transform)];

    public override RelicRarity Rarity => RelicRarity.Ancient;
    
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/the_infinite_drift.png";

    public override async Task AfterCombatVictory(CombatRoom room)
    {
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1);
        var original = (await CardSelectCmd.FromDeckForTransformation(Owner, prefs)).FirstOrDefault();

        if (original is null)
            return;

        Flash();

        var result = await CardCmd.TransformToRandom(original, Owner.PlayerRng.Transformations);
        var replacement = result.cardAdded;

        if (replacement is null || replacement.EnergyCost.CostsX)
            return;

        InfiniteDriftCostPatch.ApplyCost(replacement, 1);
    }
}
