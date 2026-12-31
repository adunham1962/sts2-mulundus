using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class UnquenchableFlame : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/unquenchable_fire.png";

    private bool _usedThisTurn;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<BurningPower>()
    ];

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (_usedThisTurn || card.Owner != Owner)
            return;

        var combatState = Owner.Creature.CombatState;

        if (combatState is null)
            return;

        _usedThisTurn = true;

        Flash();

        await PlayerCmd.GainEnergy(1m, Owner);

        var enemies = combatState.HittableEnemies.ToList();

        if (enemies.Count == 0)
            return;

        var index = Owner.RunState.Rng.CombatTargets.NextInt(enemies.Count);

        await PowerCmd.Apply<BurningPower>(choiceContext, enemies[index], 4m, Owner.Creature, null);
    }

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side == Owner.Creature.Side && participants.Contains(Owner.Creature))
        {
            _usedThisTurn = false;
        }

        return Task.CompletedTask;
    }

    public override Task BeforeCombatStart()
    {
        _usedThisTurn = false;

        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        _usedThisTurn = false;

        return Task.CompletedTask;
    }
}