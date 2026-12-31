using BaseLib.Abstracts;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.Ancient;

[Pool(typeof(EventCardPool))]
public class ReclaimTheFallen : ConstructedCardModel
{
    private const string ReclaimPortrait = "res://STS2_Mulundus/images/card_portraits/reclaim_the_fallen.png";

    public override string PortraitPath => ResourceLoader.Exists(ReclaimPortrait)
        ? ReclaimPortrait
        : "res://STS2_Mulundus/images/card_portraits/eternitys_resolve.png";

    public ReclaimTheFallen() : base(0, CardType.Skill, CardRarity.Ancient, TargetType.Self)
    {
        WithKeyword(CardKeyword.Exhaust);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var attacks = PileType.Draw.GetPile(Owner).Cards
            .Concat(PileType.Discard.GetPile(Owner).Cards)
            .Where(card => card.Type == CardType.Attack)
            .ToList();

        if (attacks.Count == 0)
            return;

        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
        var card = (await CardSelectCmd.FromSimpleGrid(choiceContext, attacks, Owner, prefs)).FirstOrDefault();

        if (card is null)
            return;

        await CardPileCmd.Add(card, PileType.Hand);

        // The selected card is the combat instance, not its permanent deck version.
        if (card.IsUpgradable)
            CardCmd.Upgrade(card);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
