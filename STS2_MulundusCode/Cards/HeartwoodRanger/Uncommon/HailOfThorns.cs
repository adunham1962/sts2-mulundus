using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Uncommon;
[Pool(typeof(HeartwoodRangerCardPool))]
public class HailOfThorns : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/hail_of_thorns.png";
    public HailOfThorns() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.RandomEnemy)
    {
        WithDamage(1);
        WithKeyword(MulundusKeywords.Consume);
        WithTips(_ => [HoverTipFactory.FromPower<ThornsPower>()]);
        WithTags(MulundusTags.Wood);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CombatState is null || Owner.Creature.GetPowerAmount<ThornsPower>() <= 0)
            return;

        var hits = await Consume<ThornsPower>(Owner.Creature);
        if (hits > 0 && CombatState.HittableEnemies.Count > 0)
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .WithHitCount(hits).FromCard(this, play)
                .TargetingRandomOpponents(CombatState).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(1);
    }
}