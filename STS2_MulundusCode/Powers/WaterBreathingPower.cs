using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class WaterBreathingPower : CustomPowerModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromKeyword(EmeraldMonkKeywords.Ebb), HoverTipFactory.FromKeyword(EmeraldMonkKeywords.Flow)];

    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/water_breathing_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/water_breathing_power.png";

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        if (card.Owner.Creature == Owner && (card.HasEbb() || card.HasFlow()))
        {
            await CreatureCmd.Heal(Owner, Amount);
        }
    }

    public override Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side == CombatSide.Player)
        {
            PowerCmd.Remove<WaterBreathingPower>(Owner);
        }
        return Task.CompletedTask;
    }
}