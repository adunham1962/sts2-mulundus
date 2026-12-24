using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace STS2_Mulundus.STS2_MulundusCode.Patches;

[HarmonyPatch(typeof(AbstractModel))]
public class CardModelPatches
{
    [HarmonyPatch(nameof(AbstractModel.ModifyDamageAdditive))]
    [HarmonyPostfix]
    public static void DexterousPatch(AbstractModel __instance, ref decimal __result, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (__instance is not CardModel card || cardSource != card || dealer is null || !cardSource.IsDexterous() || __instance != cardSource || !props.IsPoweredAttack()) return;
        __result -= dealer.GetPowerAmount<StrengthPower>();
        __result += dealer.GetPowerAmount<DexterityPower>();
    }

    [HarmonyPatch(nameof(AbstractModel.ModifyBlockAdditive))]
    [HarmonyPostfix]
    public static void BrutishPatch(AbstractModel __instance, ref decimal __result, ValueProp props, CardModel? cardSource)
    {
        if (__instance is not CardModel card || cardSource != card || !cardSource.IsBrutish() ||
            __instance != cardSource || !props.IsPoweredCardOrMonsterMoveBlock()) return;
        __result -= cardSource.Owner.Creature.GetPowerAmount<DexterityPower>();
        __result += cardSource.Owner.Creature.GetPowerAmount<StrengthPower>();
    }

}