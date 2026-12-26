using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Rare;

[Pool(typeof(EmeraldMonkCardPool))]
public class BodyAndMind : EmeraldMonkCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/body_and_mind.png";
    public BodyAndMind() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        WithKeyword(CardKeyword.Exhaust);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var cards = PileType.Draw.GetPile(Owner).Cards
            .Where(c => c.Type is CardType.Attack or CardType.Skill)
            .ToList();

        // Ensure a valid combination exists.
        if (cards.All(c => c.Type != CardType.Attack) || cards.All(c => c.Type != CardType.Skill))
        {
            return;
        }

        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 2)
        {
            RequireManualConfirmation = true
        };

        var selected = (await CardSelectCmd.FromSimpleGrid(
            choiceContext, cards, Owner, prefs)).ToList();

        // Validate the selections.
        if (selected.Count != 2 ||
            selected.Count(c => c.Type == CardType.Attack) != 1 ||
            selected.Count(c => c.Type == CardType.Skill) != 1)
        {
            return;
        }

        foreach (var card in selected)
        {
            await CardPileCmd.Add(card, PileType.Hand);
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}