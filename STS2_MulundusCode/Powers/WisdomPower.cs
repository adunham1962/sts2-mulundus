using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class WisdomPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // Artist: Smashicons (flaticon.com)
    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/wisdom_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/wisdom_power.png";
    public override async Task AfterFlush(PlayerChoiceContext choiceContext, Player player, IReadOnlyCollection<CardModel> flushedCards,
        IReadOnlyCollection<CardModel> retainedCards)
    {
        if (player.Creature != Owner || !Owner.IsAlive) return;

        var cards = flushedCards.Concat(retainedCards);
        var types = cards.GroupBy(c => c.Type);
        var block = types.Count() * Amount;

        await CreatureCmd.GainBlock(Owner, new BlockVar(block, ValueProp.Unpowered), null);
    }
}