using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Uncommon;

[Pool(typeof(HeartwoodRangerCardPool))]
public class AggravateWounds : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/aggravate_wounds.png";

    public AggravateWounds() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithCalculatedDamage(7, 2, (card, target) => ConsumableBleed(target));
        WithKeyword(MulundusKeywords.Consume);
        WithTips(_ => [HoverTipFactory.FromPower<BleedPower>()]);
    }

    private static int ConsumableBleed(Creature? target) =>
        target is { IsAlive: true, IsMonster: true } && !HasIntent(target, IntentType.Attack)
            ? Math.Max(0, target.GetPowerAmount<BleedPower>())
            : 0;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (play.Target is not { IsAlive: true } target) return;

        var damage = DynamicVars.CalculatedDamage.Calculate(target);
        if (ConsumableBleed(target) > 0)
            await Consume<BleedPower>(target);

        await DamageCmd.Attack(damage).FromCard(this, play).Targeting(target).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(3);
    }
}
