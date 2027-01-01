using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using STS2_Mulundus.STS2_MulundusCode.Cards.Token;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Uncommon;

[Pool(typeof(HeartwoodRangerCardPool))]
public class GoodberryCache : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/goodberry_cache.png";

    public GoodberryCache() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithCards(3);
        WithTips(_ => [HoverTipFactory.FromCard<Goodberry>()]);
        WithKeyword(CardKeyword.Exhaust);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var berries = PileType.Exhaust.GetPile(Owner).Cards
            .Where(card => card is Goodberry && card.Owner == Owner)
            .ToList();
        var max = Math.Min(DynamicVars.Cards.IntValue, berries.Count);
        if (max <= 0) return;

        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 0, max)
        {
            RequireManualConfirmation = true
        };

        var selected = (await CardSelectCmd.FromSimpleGrid(choiceContext, berries, Owner, prefs)).ToList();
        foreach (var berry in selected.Where(card => card is Goodberry && card.Owner == Owner &&
                     card.Pile?.Type == PileType.Exhaust).Distinct().Take(max))
        {
            await CardPileCmd.Add(berry, PileType.Hand);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(2);
    }
}
