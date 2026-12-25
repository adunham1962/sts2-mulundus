using HarmonyLib;
using MegaCrit.Sts2.Core.Helpers.Models;
using MegaCrit.Sts2.Core.Models;

namespace STS2_Mulundus.STS2_MulundusCode.Patches;

[HarmonyPatch(typeof(CardCostHelper), "TryModifyEnergyCostWithHooks")]
public class EnergyCostColorPatch
{
    [HarmonyPostfix]
    public static void EnergyCostColorFix(CardModel card, ref decimal hookModifiedCost, ref bool __result)
    {
        var previousCost = hookModifiedCost;

        EnergyCostPatch.EbbAndFlowCostPatch(card, previousCost, ref hookModifiedCost);
        
        if (hookModifiedCost != previousCost)
        {
            __result = true;
        }
    }
}