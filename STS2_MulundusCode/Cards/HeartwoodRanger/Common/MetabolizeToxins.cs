using MegaCrit.Sts2.Core.Commands;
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

    public MetabolizeToxins() : base(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithKeyword(MulundusKeywords.Consume);
        WithKeyword(CardKeyword.Exhaust);
        WithTips(_ => [HoverTipFactory.FromPower<PoisonPower>()]);
        WithTags(MulundusTags.Wood);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (play.Target is not { IsAlive: true } target || Owner.Creature.GetPowerAmount<PoisonPower>() <= 0)
            return;

        var amount = await Consume<PoisonPower>(Owner.Creature);
        await PowerCmd.Apply<PoisonPower>(choiceContext, target, amount, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}