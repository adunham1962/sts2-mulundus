using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Rare;

[Pool(typeof(HeartwoodRangerCardPool))]
public class SanguineHarvest : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/sanguine_harvest.png";

    public SanguineHarvest() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
        WithDamage(10);
        WithKeyword(MulundusKeywords.Consume);
        WithKeyword(HeartwoodRangerKeywords.Sow);
        WithTips(_ => [HoverTipFactory.FromPower<BleedPower>(), HoverTipFactory.FromPower<SownPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (play.Target is not { IsAlive: true } target) return;

        var amount = target.GetPowerAmount<BleedPower>() > 0
            ? await Consume<BleedPower>(target)
            : 0;

        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        if (amount <= 0) return;

        if (target.IsAlive)
            await CreatureCmd.Damage(choiceContext, target, amount,
                ValueProp.Unpowered | ValueProp.Unblockable, Owner.Creature);

        await Sow(choiceContext, amount);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(5);
    }
}
