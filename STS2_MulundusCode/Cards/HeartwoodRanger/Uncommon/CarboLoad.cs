using STS2_Mulundus.STS2_MulundusCode.Cards.Token;
using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Uncommon;

[Pool(typeof(HeartwoodRangerCardPool))]
public class CarboLoad : HeartWoodRangerCard
{
    
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/carbo_load.png";
    public CarboLoad() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithTips(_ => [HoverTipFactory.FromCard<Goodberry>(), HoverTipFactory.FromPower<SownPower>()]);
        WithPower<CarboLoadPower>(1);
        WithKeyword(HeartwoodRangerKeywords.Sow);
        WithKeyword(CardKeyword.Exhaust);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<CarboLoadPower>(choiceContext, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["CarboLoadPower"].UpgradeValueBy(1);
    }
}