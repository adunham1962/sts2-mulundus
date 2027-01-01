using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.HoverTips;
using STS2_Mulundus.STS2_MulundusCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Uncommon;
[Pool(typeof(HeartwoodRangerCardPool))]
public class ToxicStrength : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/toxic_strength.png";
    public ToxicStrength() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithKeyword(HeartwoodRangerKeywords.Cultivate);
        WithTips(_ => [HoverTipFactory.FromPower<SownPower>(), HoverTipFactory.FromPower<PoisonPower>(), HoverTipFactory.FromPower<StrengthPower>()]);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await Cultivate<PoisonPower>(choiceContext, Owner.Creature);
        var amount = Owner.Creature.GetPowerAmount<PoisonPower>();
        if (amount > 0)
            await PowerCmd.Apply<ToxicStrengthPower>(choiceContext, Owner.Creature, amount, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}