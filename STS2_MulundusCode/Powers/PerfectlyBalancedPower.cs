using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class PerfectlyBalancedPower : CustomPowerModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromKeyword(EmeraldMonkKeywords.Balanced)];

    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/perfectlty_balanced_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/perfectlty_balanced_power.png";

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private bool _triggeredThisTurn;
    private bool _isFlushing;

    public override Task AfterEnergyReset(Player player)
    {
        if (player == Owner.Player)
        {
            _triggeredThisTurn = false;
            _isFlushing = false;
        }

        return Task.CompletedTask;
    }

    public override Task BeforeFlush(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == Owner.Player)
            _isFlushing = true;

        return Task.CompletedTask;
    }

    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        var player = Owner.Player;
        if (player is null || card.Owner != player ||
            card.Type is not (CardType.Attack or CardType.Skill) ||
            Owner.HasPower<BalancePower>())
            return;

        var wasInHand = oldPileType == PileType.Hand;
        var isInHand = card.Pile?.Type == PileType.Hand;

        // Adding or removing exactly one Attack or Skill changes natural Balance.
        if (wasInHand != isInHand && player.IsNaturallyBalanced())
            await TryGainEnergy(player);
    }

    // Called only when the Balance skill changes the owner from unbalanced to Balanced.
    public Task OnForcedBalanceActivated(Player player) =>
        player == Owner.Player ? TryGainEnergy(player) : Task.CompletedTask;

    private async Task TryGainEnergy(Player player)
    {
        if (_triggeredThisTurn || _isFlushing || !Owner.IsAlive || CombatState?.CurrentSide != Owner.Side)
            return;

        _triggeredThisTurn = true;
        Flash();
        await PlayerCmd.GainEnergy(Amount, player);
    }
}
