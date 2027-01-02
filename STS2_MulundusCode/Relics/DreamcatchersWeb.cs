using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class DreamcatchersWeb : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/dreamcatchers_web.png";

    private const int MaxTriggersPerTurn = 2;
    private int _triggersThisTurn;

    public override bool ShowCounter => true;
    public override int DisplayAmount => _triggersThisTurn;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CardKeyword.Ethereal),
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust)
    ];

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (!causedByEthereal || card.Owner != Owner || _triggersThisTurn >= MaxTriggersPerTurn ||
            !Owner.Creature.IsAlive || Owner.Creature.CombatState is null)
            return;

        SetCounter(_triggersThisTurn + 1);
        Flash();
        await PowerCmd.Apply<EnergyNextTurnPower>(choiceContext, Owner.Creature, 1m, Owner.Creature, null);
    }

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side == Owner.Creature.Side && participants.Contains(Owner.Creature))
            SetCounter(0);

        return Task.CompletedTask;
    }

    public override Task BeforeCombatStart()
    {
        SetCounter(0);
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        SetCounter(0);
        return Task.CompletedTask;
    }

    private void SetCounter(int amount)
    {
        AssertMutable();
        _triggersThisTurn = amount;
        InvokeDisplayAmountChanged();
    }
}
