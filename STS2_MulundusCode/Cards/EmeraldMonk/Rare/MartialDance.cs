using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Rare;

[Pool(typeof(EmeraldMonkCardPool))]
public class MartialDance : EmeraldMonkCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/martial_dance.png";
    public MartialDance() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithTips(_ => [HoverTipFactory.FromKeyword(EmeraldMonkKeywords.Stance), HoverTipFactory.FromPower<DexterityPower>()]);
        WithPower<MartialDancePower>(1);
    }
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<MartialDancePower>(choiceContext, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["MartialDancePower"].UpgradeValueBy(1);
    }
}