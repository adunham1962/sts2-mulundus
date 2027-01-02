using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Gold;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Rooms;
using STS2_Mulundus.STS2_MulundusCode.Relics;

namespace STS2_Mulundus.STS2_MulundusCode.Patches;

[HarmonyPatch(typeof(PlayerCmd), nameof(PlayerCmd.LoseGold))]
public static class BenefactorsLedgerPatch
{
    [HarmonyPrefix]
    private static void Prefix(Player player, out int __state)
    {
        __state = player.Gold;
    }

    [HarmonyPostfix]
    private static void Postfix(Player player, GoldLossType goldLossType, int __state, ref Task __result)
    {
        // Remote shop purchases sync only the amount lost, not the GoldLossType.
        // In a shop, ordinary gold loss also represents a purchase.
        if (goldLossType != GoldLossType.Spent &&
            !(goldLossType == GoldLossType.Lost && player.RunState.CurrentRoom?.RoomType == RoomType.Shop))
            return;

        var ledger = player.Relics.OfType<BenefactorsLedger>().FirstOrDefault();
        if (ledger is not null)
            __result = RecordSpending(__result, player, ledger, __state);
    }

    private static async Task RecordSpending(Task original, Player player, BenefactorsLedger ledger, int goldBefore)
    {
        await original;
        await ledger.RecordSpending(Math.Max(0, goldBefore - player.Gold));
    }
}
