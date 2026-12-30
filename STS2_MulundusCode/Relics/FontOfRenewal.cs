using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class FontOfRenewal : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    private int _damageFreeTurns;
    private bool _tookDamage;
    private bool _trackingTurn;
    
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/font_of_renewal.png";

    public override bool ShowCounter => true;
    public override int DisplayAmount => _damageFreeTurns;

    public override Task BeforeCombatStart()
    {
        ResetTracking();

        return Task.CompletedTask;
    }

    public override Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side != Owner.Creature.Side || !participants.Contains(Owner.Creature))
            return Task.CompletedTask;

        RecordCurrentTurn();

        _trackingTurn = true;
        _tookDamage = false;

        return Task.CompletedTask;
    }

    public override Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (_trackingTurn && result.Receiver == Owner.Creature && result.UnblockedDamage > 0)
        {
            _tookDamage = true;
        }

        return Task.CompletedTask;
    }

    private void RecordCurrentTurn()
    {
        if (!_trackingTurn)
            return;

        if (!_tookDamage)
        {
            _damageFreeTurns += 1;

            InvokeDisplayAmountChanged();
        }

        _trackingTurn = false;
    }

    public override async Task AfterCombatEnd(CombatRoom room)
    {
        RecordCurrentTurn();

        var healing = _damageFreeTurns;

        ResetTracking();

        if (healing <= 0 || !Owner.Creature.IsAlive)
            return;

        Flash();

        await CreatureCmd.Heal(Owner.Creature, healing);
    }

    private void ResetTracking()
    {
        _damageFreeTurns = 0;
        _tookDamage = false;
        _trackingTurn = false;

        InvokeDisplayAmountChanged();
    }
}