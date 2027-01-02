using STS2_Mulundus.STS2_MulundusCode.Cards.Token;
using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Uncommon;
[Pool(typeof(HeartwoodRangerCardPool))]
public class SugarRush : HeartWoodRangerCard
{
    public SugarRush() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
        WithTips(_ => [HoverTipFactory.FromCard<Goodberry>(), HoverTipFactory.FromKeyword(CardKeyword.Ethereal)]);
    }

    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/sugar_rush.png";
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<SugarRushPower>(choiceContext, this, 1);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}