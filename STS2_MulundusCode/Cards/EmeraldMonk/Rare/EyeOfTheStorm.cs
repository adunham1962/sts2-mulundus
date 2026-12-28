using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Rare;

[Pool(typeof(EmeraldMonkCardPool))]
public class EyeOfTheStorm : EmeraldMonkCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/eye_of_the_storm.png";
    public EyeOfTheStorm() : base(0, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
    {
        WithCalculatedVar("CalculatedDrenchedPower", 1, 1,
            (card, _) => CombatManager.Instance.History.CardPlaysFinished.Count(e =>
                e.HappenedThisTurn(e.CardPlay.Card.CombatState) && e.CardPlay.Card.Owner == card.Owner && e.CardPlay.Card.Type == CardType.Skill));
        WithKeyword(CardKeyword.Exhaust);
        WithTags(MulundusTags.Water);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState != null)
            await PowerCmd.Apply<DrenchedPower>(choiceContext, CombatState.HittableEnemies,
                (DynamicVars["CalculatedDrenchedPower"] as CalculatedVar)!.Calculate(null), Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}