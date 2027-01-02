using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class MulticulturalismPower : CustomPowerModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromPower<WisdomPower>()];

    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/multiculturalism_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/multiculturalism_power.png";

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private bool _triggeredThisTurn;

    public override Task AfterEnergyReset(Player player)
    {
        if (player == Owner.Player)
            _triggeredThisTurn = false;

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = Owner.Player;
        var card = cardPlay.Card;
        if (_triggeredThisTurn || player is null || card.Owner != player ||
            !Owner.IsAlive || CombatState is null || CombatState.CurrentSide != Owner.Side ||
            card.Type is not (CardType.Attack or CardType.Skill))
            return;

        var history = CombatManager.Instance.History;
        var createdCards = history.Entries.OfType<CardGeneratedEntry>()
            .Select(entry => entry.Card)
            .Where(created => created.Owner == player)
            .ToHashSet();

        if (!createdCards.Contains(card))
            return;

        var otherType = card.Type == CardType.Attack ? CardType.Skill : CardType.Attack;
        if (!history.CardPlaysFinished.Any(entry => entry.Actor == Owner &&
                entry.HappenedThisTurn(CombatState) && entry.CardPlay.Card.Type == otherType &&
                createdCards.Contains(entry.CardPlay.Card)))
            return;

        _triggeredThisTurn = true;
        Flash();
        await PowerCmd.Apply<WisdomPower>(choiceContext, Owner, Amount, Owner, null);
    }
}
