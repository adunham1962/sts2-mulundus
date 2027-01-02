using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.HoverTips;
using STS2_Mulundus.STS2_MulundusCode.Powers;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Uncommon;
[Pool(typeof(HeartwoodRangerCardPool))]
public class WeirdingWood : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/weirding_wood.png";
    public WeirdingWood() : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithDamage(4);
        WithTags(MulundusTags.Wood);
        WithKeyword(CardKeyword.Exhaust);
        WithTips(_ => [HoverTipFactory.FromPower<ThornsPower>(), HoverTipFactory.FromPower<ConstrictingVinesPower>()]);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (Pile?.Type != PileType.Exhaust || side != Owner.Creature.Side ||
            !participants.Contains(Owner.Creature) || !Owner.Creature.IsAlive || CombatState is null)
            return;
        await PowerCmd.Apply<ThornsPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
        var enemies = CombatState.HittableEnemies.ToList();
        if (enemies.Count > 0)
            await PowerCmd.Apply<ConstrictingVinesPower>(choiceContext,
                enemies[Owner.RunState.Rng.CombatTargets.NextInt(enemies.Count)], 1, Owner.Creature, this);
    }
}