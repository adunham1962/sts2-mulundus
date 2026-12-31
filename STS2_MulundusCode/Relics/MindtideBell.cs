using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Rooms;

namespace STS2_Mulundus.STS2_MulundusCode.Relics;

[Pool(typeof(EventRelicPool))]
public class MindtideBell : STS2_MulundusRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    
    public override string PackedIconPath => "res://STS2_Mulundus/images/relics/mindtide_bell.png";

    private const int CardsRequired = 4;
    private int _cardsPlayedThisTurn;

    public override bool ShowCounter => true;
    public override int DisplayAmount => _cardsPlayedThisTurn;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CardKeyword.Ethereal)
    ];

    public override async Task AfterCardPlayedLate(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner ||
            _cardsPlayedThisTurn >= CardsRequired ||
            !Owner.Creature.IsAlive ||
            Owner.Creature.CombatState?.CurrentSide != Owner.Creature.Side)
            return;

        SetCounter(_cardsPlayedThisTurn + 1);

        if (_cardsPlayedThisTurn != CardsRequired)
            return;

        var pool = Owner.Character.CardPool
            .GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint)
            .Where(card => !card.EnergyCost.CostsX && !card.Keywords.Contains(CardKeyword.Unplayable));

        var generatedCard = CardFactory.GetDistinctForCombat(
            Owner, pool, 1, Owner.RunState.Rng.CombatCardGeneration).FirstOrDefault();

        if (generatedCard is null)
            return;

        Flash();

        if (!generatedCard.Keywords.Contains(CardKeyword.Ethereal))
            generatedCard.AddKeyword(CardKeyword.Ethereal);

        generatedCard.SetToFreeThisTurn();
        await CardPileCmd.AddGeneratedCardToCombat(generatedCard, PileType.Hand, Owner);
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
        _cardsPlayedThisTurn = amount;
        Status = amount == CardsRequired - 1 ? RelicStatus.Active : RelicStatus.Normal;
        InvokeDisplayAmountChanged();
    }
}
