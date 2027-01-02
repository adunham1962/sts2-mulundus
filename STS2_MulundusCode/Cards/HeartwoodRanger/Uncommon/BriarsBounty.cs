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
        WithCards(2);
        WithTips(_ => [HoverTipFactory.FromKeyword(HeartwoodRangerKeywords.Cultivate), HoverTipFactory.FromCard<Goodberry>()]);
    }
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var cultivated = HasCultivatedThisTurn;
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        if (CombatState is null || !cultivated) return;

        var amount = DynamicVars.Cards.IntValue;
        foreach (var berry in Goodberry.Create(Owner, amount, CombatState))
        {
            if (IsUpgraded)
                CardCmd.Upgrade(berry);
            await CardPileCmd.AddGeneratedCardToCombat(berry, PileType.Hand, Owner);
        }
    }
    
    private bool ShouldGetBerries => HasCultivatedThisTurn;

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}