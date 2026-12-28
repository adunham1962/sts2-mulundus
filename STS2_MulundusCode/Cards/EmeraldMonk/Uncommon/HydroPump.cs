using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Uncommon;
[Pool(typeof(EmeraldMonkCardPool))]
public class HydroPump : EmeraldMonkCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/hydro_pump.png";
    public HydroPump() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithCalculatedDamage(10, 10, (card, _) =>
        {
            if (card.CombatState == null)
                return 0;

            var lastCard = CombatManager.Instance.History
                .CardPlaysFinished
                .LastOrDefault(e => e.Actor == card.Owner.Creature)
                ?.CardPlay.Card;

            return lastCard?.Type == CardType.Power ? 1 : 0;
        });        WithKeyword(EmeraldMonkKeywords.Flow);
        WithTags(MulundusTags.Water);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(2);
        DynamicVars.ExtraDamage.UpgradeValueBy(2);
    }
}