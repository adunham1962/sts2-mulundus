using BaseLib.Utils;
using MegaCrit.Sts2.Core.HoverTips;
using STS2_Mulundus.STS2_MulundusCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Rare;
[Pool(typeof(HeartwoodRangerCardPool))]
public class BrambledMenace : HeartWoodRangerCard
{
    public BrambledMenace() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithKeyword(HeartwoodRangerKeywords.Cultivate);
        WithTips(_ => [HoverTipFactory.FromPower<SownPower>(), HoverTipFactory.FromPower<ThornsPower>()]);
        WithTags(MulundusTags.Wood);
    }

    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/brambled_menace.png";
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await Cultivate<ThornsPower>(choiceContext, Owner.Creature);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}