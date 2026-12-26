using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using STS2_Mulundus.STS2_MulundusCode.Cards.Token;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class DrunkenMasteryPower : CustomPowerModel
{
    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/drunken_mastery_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/drunken_mastery_power.png";
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if ((cardPlay.Resources.EnergySpent >= cardPlay.Card.EnergyCost.Canonical || !cardPlay.Card.HasEbb()) &&
            !cardPlay.Card.HasFlow() || Owner.Player is null || cardPlay.Player.Creature.CombatState == null) return Task.CompletedTask;
        var ales = CrispAle.Create(Owner.Player, Amount, cardPlay.Player.Creature.CombatState);
        CardPileCmd.AddGeneratedCardsToCombat(ales, PileType.Hand, Owner.Player);
        return Task.CompletedTask;
    }
}