using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_Mulundus.STS2_MulundusCode.Cards.EmeraldMonk.Special;

namespace STS2_Mulundus.STS2_MulundusCode.Patches;

[HarmonyPatch(typeof(SlipperyPower), nameof(SlipperyPower.GetScaledAmountForMultiplayer))]
public static class SlipperyPowerPatch
{
    [HarmonyPostfix]
    public static void Postfix(decimal amount, CardModel? cardSource, ref decimal __result)
    {
        if (cardSource is ConjureFog)
        {
            __result = amount;
        }
    }
}