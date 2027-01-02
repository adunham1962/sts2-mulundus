using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Uncommon;

[Pool(typeof(HeartwoodRangerCardPool))]
public class DreadArmament : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/dread_armament.png";

    public DreadArmament() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithTip(CardKeyword.Exhaust);
        WithDamage(10);
        WithVar("ExhaustAmount", 1);
        WithTags(MulundusTags.Wood);
    }
    

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target)
            .WithHitFx("vfx/vfx_thrash").Execute(choiceContext);

        for (var i = 0; i < DynamicVars["ExhaustAmount"].BaseValue; i++)
        {
            var pile = PileType.Draw.GetPile(Owner);
            if (pile.Cards.Count == 0) break;
            var exhaustedCard = Owner.RunState.Rng.CombatCardSelection.NextItem(pile.Cards);
            if (exhaustedCard is null) break;
            if (exhaustedCard.Type == CardType.Attack)
            {
                var damage = exhaustedCard.DynamicVars.ContainsKey("CalculatedDamage")
                    ? exhaustedCard.DynamicVars.CalculatedDamage.Calculate(null)
                    : exhaustedCard.DynamicVars.ContainsKey("Damage")
                        ? exhaustedCard.DynamicVars.Damage.BaseValue
                        : exhaustedCard.DynamicVars.ContainsKey("OstyDamage")
                            ? exhaustedCard.DynamicVars.OstyDamage.BaseValue
                            : 0M;
                DynamicVars.Damage.BaseValue += Math.Max(0, damage);
            }

            await CardCmd.Exhaust(choiceContext, exhaustedCard);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["ExhaustAmount"].UpgradeValueBy(1);
    }
}