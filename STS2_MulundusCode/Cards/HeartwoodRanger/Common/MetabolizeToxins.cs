using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using STS2_Mulundus.STS2_MulundusCode.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Common;
[Pool(typeof(HeartwoodRangerCardPool))]
public class MetabolizeToxins : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/metabolize.png";

    public MetabolizeToxins() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithKeyword(MulundusKeywords.Consume);
        WithKeyword(CardKeyword.Exhaust);
        WithKeyword(HeartwoodRangerKeywords.Sow);
        WithTips(_ => [HoverTipFactory.FromPower<PoisonPower>(), HoverTipFactory.FromPower<SownPower>()]);
        WithTags(MulundusTags.Wood);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (Owner.Creature.GetPowerAmount<PoisonPower>() <= 0)
            return;

        var amount = await Consume<PoisonPower>(Owner.Creature);
        await Sow(choiceContext, amount);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}