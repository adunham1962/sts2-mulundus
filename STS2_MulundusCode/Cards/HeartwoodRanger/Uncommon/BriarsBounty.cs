using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Cards.Token;
using STS2_Mulundus.STS2_MulundusCode.Character;
using ConstrictPower = STS2_Mulundus.STS2_MulundusCode.Powers.ConstrictPower;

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
    }
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        if (CombatState != null && ShouldGetBerries)
        {
            var berries = Goodberry.Create(Owner, 2, CombatState).ToList();

            foreach (var berry in berries)
            {
                if (IsUpgraded)
                    CardCmd.Upgrade(berry);

                await CardPileCmd.AddGeneratedCardToCombat(berry, PileType.Hand, Owner);
            }
        }
    }
    
    private bool ShouldGetBerries => Owner.Creature.HasPower<ThornsPower>() && CombatState != null &&
                                     CombatState.HittableEnemies.Any(c =>
                                         c.HasPower<ConstrictPower>());

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}