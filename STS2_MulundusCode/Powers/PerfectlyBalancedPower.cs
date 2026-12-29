using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class PerfectlyBalancedPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        var player = Owner.Player;

        if (player == null || card.Owner != player)
            return;

        var wasInHand = oldPileType == PileType.Hand;
        var isInHand = card.Pile?.Type == PileType.Hand;

        // Ignore moves that do not change hand composition.
        if (wasInHand == isInHand)
            return;

        // Powers and other card types cannot change Balance.
        if (card.Type != CardType.Attack && card.Type != CardType.Skill)
            return;

        var hand = PileType.Hand.GetPile(player).Cards;

        var attacks = hand.Count(c => c.Type == CardType.Attack);
        var skills = hand.Count(c => c.Type == CardType.Skill);

        if (attacks == skills) 
            await PlayerCmd.GainEnergy(Amount, player);
    }
}