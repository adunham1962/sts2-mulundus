using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Character;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Rare;

[Pool(typeof(HeartwoodRangerCardPool))]
public class BrambleMantle : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/bramble_mantle.png";
    public BrambleMantle() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithTips(_ => [HoverTipFactory.FromPower<ThornsPower>()]);
        WithPower<BrambleMantlePower>(4);
        WithTags(MulundusTags.Wood);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.ApplySelf<BrambleMantlePower>(choiceContext, this);
        Owner.Creature.GetPower<BrambleMantlePower>()?.RegisterApplication();
    }

    protected override void OnUpgrade()
    {
        DynamicVars["BrambleMantlePower"].UpgradeValueBy(2);
    }
}