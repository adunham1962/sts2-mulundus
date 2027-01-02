using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Common;
[Pool(typeof(HeartwoodRangerCardPool))]
public class LeapOfFaith : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/leap_of_faith.png";
    public LeapOfFaith() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithTip(CardKeyword.Exhaust);
        WithBlock(8);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardBlock(this, play);
        var drawPile = CardPile.Get(PileType.Draw, Owner);
        if (drawPile is not null && drawPile is not { IsEmpty: true })
        {
            await CardCmd.Exhaust(choiceContext, drawPile.Cards[0]);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3);
    }
}