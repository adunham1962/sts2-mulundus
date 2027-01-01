using BaseLib.Utils;
using MegaCrit.Sts2.Core.HoverTips;
using STS2_Mulundus.STS2_MulundusCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Character;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.HeartwoodRanger.Rare;

[Pool(typeof(HeartwoodRangerCardPool))]
public class DeathBloom : HeartWoodRangerCard
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/death_bloom.png";
    public DeathBloom() : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
        WithPower<SownPower>(3);
        WithKeyword(HeartwoodRangerKeywords.Cultivate);
        WithKeyword(HeartwoodRangerKeywords.Sow);
        WithKeyword(CardKeyword.Exhaust);
        WithEnergyTip();
        WithTips(_ => [HoverTipFactory.FromPower<PoisonPower>()]);
        WithTags(MulundusTags.Wood);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var amount = await ConsumeSown();
        if (amount > 0)
        {
            await PlayerCmd.GainEnergy(amount, Owner);
            await PowerCmd.Apply<PoisonPower>(choiceContext, Owner.Creature, amount, Owner.Creature, this);
        }

        await Sow(choiceContext, DynamicVars["SownPower"].IntValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["SownPower"].UpgradeValueBy(3);
    }
}