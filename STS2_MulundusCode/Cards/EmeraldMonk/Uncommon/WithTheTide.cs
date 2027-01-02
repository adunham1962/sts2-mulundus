using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Uncommon;
[Pool(typeof(EmeraldMonkCardPool))]
public class WithTheTide : EmeraldMonkCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/with_the_tide.png";
    public WithTheTide() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithPower<WithTheTidePower>(1);
        WithTips(_ => [HoverTipFactory.FromPower<StrengthPower>(), HoverTipFactory.FromPower<DexterityPower>()]);
        WithKeyword(EmeraldMonkKeywords.Ebb);
        WithKeyword(EmeraldMonkKeywords.Flow);
        WithTags(MulundusTags.Water);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<WithTheTidePower>(choiceContext, this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["WithTheTidePower"].UpgradeValueBy(1);
    }
}