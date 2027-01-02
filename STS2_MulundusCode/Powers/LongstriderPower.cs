using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class LongstriderPower : STS2_MulundusPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromPower<DexterityPower>()];

    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/longstrider_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/longstrider_power.png";

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player || !Owner.IsAlive)
            return;

        var amount = Amount;
        Flash();
        await PowerCmd.Remove(this);
        if (amount <= 0)
            return;

        await PowerCmd.Apply<DexterityPower>(choiceContext, player.Creature, amount, player.Creature, null);
        await CardPileCmd.Draw(choiceContext, amount, player);
    }
}
