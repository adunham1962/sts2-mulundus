using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.RelicPools;
using STS2_Mulundus.STS2_MulundusCode.Cards.Ancient;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class LeviathansCovenant : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/leviathans_covenant.png";
    
    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<TideOfRenewal>(),
        ..HoverTipFactory.FromEnchantment<Imbued>()
    ];

    public override async Task AfterObtained()
    {
        var card = Owner.RunState.CreateCard(ModelDb.Card<TideOfRenewal>(), Owner);

        CardCmd.Enchant<Imbued>(card, 1m);

        var result = await CardPileCmd.Add(card, PileType.Deck);

        CardCmd.PreviewCardPileAdd([result], 2f);
    }
}