using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class HeatSink : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/heat_sink.png";

    private bool _usedThisTurn;

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (_usedThisTurn ||
            target != Owner.Creature ||
            dealer is null ||
            !dealer.IsMonster ||
            dealer.Side == Owner.Creature.Side ||
            !props.IsPoweredAttack() ||
            !result.WasFullyBlocked ||
            result.BlockedDamage <= 0)
            return;

        _usedThisTurn = true;

        Flash();

        await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, null);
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