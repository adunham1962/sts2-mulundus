using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class SkeletalCompanion : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool HasUponPickupEffect => true;

    // Artist: max.icons (flaticon.com)
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/skeletal_companion.png";
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<Reanimate>(),
        ..HoverTipFactory.FromEnchantment<Imbued>()
    ];

    public override async Task AfterObtained()
    {
        var card = Owner.RunState.CreateCard(ModelDb.Card<Reanimate>(), Owner);

        CardCmd.Enchant<Imbued>(card, 1m);

        var result = await CardPileCmd.Add(card, PileType.Deck);

        CardCmd.PreviewCardPileAdd([result], 2f);
    }
}