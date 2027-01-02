using MegaCrit.Sts2.Core.HoverTips;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using STS2_Mulundus.STS2_MulundusCode.Cards.Token;
using STS2_Mulundus.STS2_MulundusCode.Enchantments;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class TavernEarningsPower : CustomPowerModel
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [..base.ExtraHoverTips, HoverTipFactory.FromCard<CrispAle>(), ..HoverTipFactory.FromEnchantment<Tipsy>()];

    public override string CustomPackedIconPath => "res://STS2_Mulundus/images/powers/tavern_earnings_power.png";
    public override string CustomBigIconPath => "res://STS2_Mulundus/images/powers/tavern_earnings_power.png";

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override Task AfterCombatEnd(CombatRoom room)
    {
        var player = Owner.Player;
        if (player is null)
            return Task.CompletedTask;

        var exhaustPile = PileType.Exhaust.GetPile(player);
        var aleCount = exhaustPile.Cards.Count(c => c is CrispAle);
        var tipsyCount = player.Piles
            .Where(p => p.IsCombatPile)
            .Sum(p => p.Cards.Count(c => c.Enchantment is Tipsy));

        var gold = aleCount + tipsyCount;
        if (gold <= 0) return Task.CompletedTask;
        Flash();
        room.AddExtraReward(player, new GoldReward(gold, player));

        return Task.CompletedTask;
    }
}