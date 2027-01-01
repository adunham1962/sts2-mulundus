using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Utils;
using STS2_Mulundus.STS2_MulundusCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Common;
[Pool(typeof(HeartwoodRangerCardPool))]
public class ToxicStrike : HeartWoodRangerCard 
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/toxic_strike.png";
    public ToxicStrike() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithCalculatedDamage(7, 1, (card, _) => card.Owner.Creature.GetPowerAmount<PoisonPower>());
        WithTags(CardTag.Strike, MulundusTags.Wood);
        WithKeyword(HeartwoodRangerKeywords.Cultivate);
        WithTips(_ => [HoverTipFactory.FromPower<SownPower>(), HoverTipFactory.FromPower<PoisonPower>()]);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await Cultivate<PoisonPower>(choiceContext, Owner.Creature);
        if (play.Target is { IsAlive: true })
            await CommonActions.CardAttack(this, play).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(2);
    }
}