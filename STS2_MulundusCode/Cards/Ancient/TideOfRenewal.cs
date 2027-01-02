using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.CardPools;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Cards.Ancient;

[Pool(typeof(EventCardPool))]
public class TideOfRenewal : ConstructedCardModel
{
    public override string PortraitPath => "res://STS2_Mulundus/images/card_portraits/tide_of_renewal.png";

    public TideOfRenewal()
        : base(1, CardType.Skill, CardRarity.Ancient, TargetType.Self)
    {
        WithTips(_ => [HoverTipFactory.FromPower<SownPower>()]);
        WithBlock(7);
        WithPower<DrenchedPower>(3);
        WithTags(MulundusTags.Water);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardBlock(this, play);
    }

    public override async Task AfterCardPlayedLate(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Card != this || CombatState is null)
            return;

        var targets = CombatState.Creatures
            .Where(creature => creature.IsAlive)
            .ToList();

        await PowerCmd.Apply<DrenchedPower>(
            choiceContext,
            targets,
            DynamicVars["DrenchedPower"].BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3);
        DynamicVars["DrenchedPower"].UpgradeValueBy(1);
    }
}