using STS2_Mulundus.STS2_MulundusCode.Cards.Token;
using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Rare;

[Pool(typeof(EmeraldMonkCardPool))]
public class DrunkenMastery : EmeraldMonkCard
{
    public DrunkenMastery() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithTips(_ => [HoverTipFactory.FromKeyword(EmeraldMonkKeywords.Ebb), HoverTipFactory.FromKeyword(EmeraldMonkKeywords.Flow), HoverTipFactory.FromCard<CrispAle>()]);
    }

    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/drunken_master.png";
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<DrunkenMasteryPower>(choiceContext, this, 1);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}