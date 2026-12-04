using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class CuttingEdgePower : CustomPowerModel
{
    // ARTIST: Magnific (flaticon.com)
    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/cutting_edge_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/cutting_edge_power.png";
    
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier,
        CardModel? cardSource)
    {
        if (power.Type != PowerType.Debuff) return;
        if (Owner.CombatState is null) return;
        if (amount < 1) return;
        if (cardSource is null) return;
        if (power.Owner != Owner) return;

        await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), Owner.CombatState.HittableEnemies, new DamageVar(Amount, ValueProp.Unpowered), Owner);
    }
}