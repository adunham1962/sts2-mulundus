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
        WithEnergy(3);
        WithKeyword(HeartwoodRangerKeywords.Cultivate);
        WithKeyword(CardKeyword.Exhaust);
        WithEnergyTip();
        WithTips(_ => [HoverTipFactory.FromPower<StrengthPower>()]);
        WithTags(MulundusTags.Wood);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
        await Cultivate<DeathBloomStrengthPower>(choiceContext, Owner.Creature);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}