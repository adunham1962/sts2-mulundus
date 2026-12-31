using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class HammerOfPerfection : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/hammer_of_perfection.png";

    private bool _usedThisTurn;

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;

        if (_usedThisTurn || card.Owner != Owner || !card.IsUpgraded || card.EnergyCost.CostsX || originalCost <= 0)
            return false;

        modifiedCost = Math.Max(0m, originalCost - 1m);
        return true;
    }

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (_usedThisTurn || cardPlay.Card.Owner != Owner || !cardPlay.Card.IsUpgraded)
            return Task.CompletedTask;

        _usedThisTurn = true;
        Flash();
        RefreshUpgradedCardCosts();
        return Task.CompletedTask;
    }

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != Owner.Creature.Side || !participants.Contains(Owner.Creature)) return Task.CompletedTask;
        _usedThisTurn = false;
        RefreshUpgradedCardCosts();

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

    private void RefreshUpgradedCardCosts()
    {
        if (Owner.PlayerCombatState is null)
            return;

        foreach (var card in PileType.Hand.GetPile(Owner).Cards.Where(card => card.IsUpgraded).ToList())
            card.InvokeEnergyCostChanged();
    }
}
