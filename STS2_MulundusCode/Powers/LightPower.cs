using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class LightPower : CustomPowerModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromPower<VulnerablePower>()];

    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/light_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/light_power.png";

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player || !Owner.IsAlive || CombatState is null)
            return;

        var attackers = CombatState.HittableEnemies
            .Where(enemy => enemy.Monster?.NextMove.Intents.Any(intent => intent.IntentType == IntentType.Attack) == true)
            .ToList();

        if (attackers.Count == 0)
            return;

        var target = attackers[player.RunState.Rng.CombatTargets.NextInt(attackers.Count)];
        Flash();
        await PowerCmd.Apply<VulnerablePower>(choiceContext, target, Amount, Owner, null);
    }
}
