using BaseLib.Utils;
using MegaCrit.Sts2.Core.HoverTips;
using STS2_Mulundus.STS2_MulundusCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Common;
[Pool(typeof(HeartwoodRangerCardPool))]
public class ToxicFortitude : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/toxic_fortitude.png";
    public ToxicFortitude() : base(2, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithCalculatedBlock(12, (card, _) => card.Owner.Creature.GetPowerAmount<PoisonPower>());
        WithKeyword(HeartwoodRangerKeywords.Cultivate);
        WithTips(_ => [HoverTipFactory.FromPower<SownPower>(), HoverTipFactory.FromPower<PoisonPower>()]);
        WithKeyword(MulundusKeywords.Brutish);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await Cultivate<PoisonPower>(choiceContext, Owner.Creature);
        await CommonActions.CardBlock(this, play);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(4);
    }
}