using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using STS2_Mulundus.STS2_MulundusCode.Enchantments;
using STS2_Mulundus.STS2_MulundusCode.Relics;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class ForgesFumingCoals() : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/forges_fuming_coals.png";
    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<Fumes>();
    public override async Task AfterObtained()
    {
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 3);

        foreach (var card in (await CardSelectCmd.FromDeckForTransformation(Owner, prefs)).ToList())
        {
            CardCmd.Enchant<Fumes>(card, 1M);
            var child = NCardEnchantVfx.Create(card);
            if (child == null) continue;
            var instance = NRun.Instance;
            instance?.GlobalUi.CardPreviewContainer.AddChildSafely(child);
        }
    }
}