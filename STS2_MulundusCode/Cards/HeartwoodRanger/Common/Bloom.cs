using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Common;
[Pool(typeof(HeartwoodRangerCardPool))]
public class Bloom : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/bloom.png";
    
    public Bloom() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithKeyword(HeartwoodRangerKeywords.Sow);
        WithPower<SownPower>(3);
        WithKeyword(CardKeyword.Exhaust);
        WithTags(MulundusTags.Wood);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await Sow(choiceContext, DynamicVars["SownPower"].IntValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["SownPower"].UpgradeValueBy(3);
    }
}