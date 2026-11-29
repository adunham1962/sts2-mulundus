using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using STS2_Mulundus.STS2_MulundusCode.Cards.Token;
using STS2_Mulundus.STS2_MulundusCode.Enchantments;

namespace STS2_Mulundus.STS2_MulundusCode.Powers;

public class TavernEarningsPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override bool TryModifyRewards(Player player, List<Reward> rewards, AbstractRoom? room)
    {
        if (player.Creature != Owner || room is null || room.RoomType != RoomType.Monster) return false;
        var exhaustPile = player.Piles.First(p => p.Type == PileType.Exhaust);
        var piles = player.Piles;
        var gold = exhaustPile.Cards.Count(c => c is CrispAle) + piles.Sum(nonExhaustPile => nonExhaustPile.Cards.Count(c => c.Enchantment is Tipsy));
        rewards.Add(new GoldReward(gold, player));
        return true;
    }
}