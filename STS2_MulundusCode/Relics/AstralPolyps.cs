using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using STS2_Mulundus.STS2_MulundusCode.Cards.Ancient;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class AstralPolyps : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override bool HasUponPickupEffect => true;
    
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/astral_polyps.png";

    private const int MirageCount = 3;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<Mirage>()
    ];

    public override async Task AfterObtained()
    {
        var results = new List<CardPileAddResult>(MirageCount);

        for (var i = 0; i < MirageCount; i++)
        {
            var card = Owner.RunState.CreateCard(ModelDb.Card<Mirage>(), Owner);
            results.Add(await CardPileCmd.Add(card, PileType.Deck));
        }

        CardCmd.PreviewCardPileAdd(results, 2f);
    }
}
