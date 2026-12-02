using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Enchantments;

public class Fumes : CustomEnchantmentModel
{
    protected override string CustomIconPath => "res://STS2_Mulundus/images/enchantments/fumes.png";
    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (cardPlay.Card != Card) return;
        if (cardPlay.Card.CombatState?.HittableEnemies != null)
            await PowerCmd.Apply<PoisonPower>(context, cardPlay.Card.CombatState.HittableEnemies, 3, cardPlay.Card.Owner.Creature, cardPlay.Card);
    }
}