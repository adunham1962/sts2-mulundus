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
        var hand = PileType.Hand.GetPile(Owner.Player).Cards;

        var attacks = hand.Count(c => c.Type == CardType.Attack);
        var skills = hand.Count(c => c.Type == CardType.Skill);

        Log.Info(
            $"[PerfectlyBalanced] Card: {card.Id.Entry}, " +
            $"Old pile: {oldPileType}, " +
            $"New pile: {card.Pile?.Type}, " +
            $"Attacks: {attacks}, Skills: {skills}");

        if (attacks == skills)
        {
            Log.Info($"[PerfectlyBalanced] Granting {Amount} energy");
            await PlayerCmd.GainEnergy(Amount, Owner.Player);
        }
    }
}