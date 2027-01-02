using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Rare;
[Pool(typeof(HeartwoodRangerCardPool))]
public class PoisonedBarbs : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/poisoned_barbs.png";
    public PoisonedBarbs() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithTips(_ => [HoverTipFactory.FromPower<ThornsPower>(), HoverTipFactory.FromPower<PoisonPower>()]);
        WithPower<PoisonBarbsPower>(1);
        WithKeyword(HeartwoodRangerKeywords.Grim);
        WithTags(MulundusTags.Wood);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<PoisonBarbsPower>(choiceContext, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["PoisonBarbsPower"].UpgradeValueBy(1);
    }
}