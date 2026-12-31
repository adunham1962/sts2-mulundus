using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Uncommon;

[Pool(typeof(EmeraldMonkCardPool))]
public class Light : EmeraldMonkCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/light.png";
    public Light() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithPower<LightPower>(1);
        WithTips(_ => [HoverTipFactory.FromPower<VulnerablePower>()]);
    }
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<LightPower>(choiceContext, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["LightPower"].UpgradeValueBy(1);
    }
}