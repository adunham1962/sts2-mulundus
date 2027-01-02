using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class AbyssalJourneyPower() : CustomPowerModel()
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromPower<PoisonPower>()];

    
    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/abyssal_journey_power.png";

    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/abyssal_journey_power.png";

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (!Owner.HasPower<PoisonPower>()) 
          await CreatureCmd.LoseMaxHp(choiceContext, Owner, 1, false);
    }

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
}