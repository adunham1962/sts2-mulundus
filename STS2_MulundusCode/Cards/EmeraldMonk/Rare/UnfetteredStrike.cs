using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Rare;

[Pool(typeof(EmeraldMonkCardPool))]
public class UnfetteredStrike : EmeraldMonkCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/unfettered_strike.png";
    public UnfetteredStrike() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithTips(_ => [HoverTipFactory.FromKeyword(EmeraldMonkKeywords.Stance)]);
        WithTags(CardTag.Strike);
        WithDamage(10);
        WithKeyword(MulundusKeywords.Dexterous);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        
        var cards = PileType.Hand.GetPile(Owner).Cards
            .Where(c => c.IsStance())
            .ToList();

        if (cards.All(c => !c.IsStance())) return;
        
        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
        var selected = (await CardSelectCmd.FromSimpleGrid(choiceContext, cards, Owner, prefs)).ToList();
        foreach (var card in selected)
        {
            await PlayAgainstRandom(card, choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4);
    }
}