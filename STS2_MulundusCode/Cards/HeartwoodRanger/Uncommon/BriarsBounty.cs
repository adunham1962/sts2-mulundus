using BaseLib.Utils;
using MegaCrit.Sts2.Core.HoverTips;
using STS2_Mulundus.STS2_MulundusCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Cards.Token;
using STS2_Mulundus.STS2_MulundusCode.Character;
using ConstrictingVinesPower = STS2_Mulundus.STS2_MulundusCode.Powers.ConstrictingVinesPower;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Uncommon;

[Pool(typeof(HeartwoodRangerCardPool))]
public class BriarsBounty : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/briars_bounty.png";
    protected override bool ShouldGlowGoldInternal => ShouldGetBerries;

    public BriarsBounty() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithDamage(8);
        WithTags(MulundusTags.Wood);
        WithKeyword(HeartwoodRangerKeywords.Cultivate);
        WithTips(_ => [HoverTipFactory.FromPower<SownPower>(), HoverTipFactory.FromPower<ConstrictingVinesPower>(), HoverTipFactory.FromCard<Goodberry>()]);
    }
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var targetWasConstricted = play.Target?.HasPower<ConstrictingVinesPower>() == true;
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        if (CombatState is null || !targetWasConstricted) return;

        var amount = await ConsumeSown();
        foreach (var berry in Goodberry.Create(Owner, amount, CombatState))
        {
            if (IsUpgraded)
                CardCmd.Upgrade(berry);
            await CardPileCmd.AddGeneratedCardToCombat(berry, PileType.Hand, Owner);
        }
    }
    
    private bool ShouldGetBerries => Owner.Creature.GetPowerAmount<SownPower>() > 0 && CombatState != null &&
                                     CombatState.HittableEnemies.Any(c =>
                                         c.HasPower<ConstrictingVinesPower>());

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}