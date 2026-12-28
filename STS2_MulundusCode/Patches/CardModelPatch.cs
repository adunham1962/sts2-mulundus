using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2_Mulundus.STS2_MulundusCode.Cards;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Patches;

[HarmonyPatch(typeof(AbstractModel))]
public class CardModelPatches
{
    [HarmonyPatch(nameof(AbstractModel.ModifyDamageAdditive))]
    [HarmonyPostfix]
    public static void DamageAdditivePatch(AbstractModel __instance, ref decimal __result, Creature? target, ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (__instance is not CardModel card ||
            cardSource != card ||
            dealer is null ||
            !props.IsPoweredAttack())
            return;

        // Dexterous damage modifier
        if (card.IsDexterous())
        {
            __result -= dealer.GetPowerAmount<StrengthPower>();
            __result += dealer.GetPowerAmount<DexterityPower>();
        }

        if (card.Tags.Contains(MulundusTags.Water) && target is not null)
            __result += target.GetPowerAmount<DrenchedPower>();
        
    }

    [HarmonyPatch(nameof(AbstractModel.ModifyBlockAdditive))]
    [HarmonyPostfix]
    public static void BlockAdditivePatch(AbstractModel __instance, ref decimal __result, ValueProp props, CardModel? cardSource)
    {
        if (__instance is not CardModel card || cardSource != card || __instance != cardSource || !props.IsPoweredCardOrMonsterMoveBlock()) return;
        if (cardSource.IsBrutish())
        {
            __result -= cardSource.Owner.Creature.GetPowerAmount<DexterityPower>();
            __result += cardSource.Owner.Creature.GetPowerAmount<StrengthPower>();
        }

        if (cardSource.IsWater() && cardSource.GainsBlock)
        {
            __result += cardSource.Owner.Creature.GetPowerAmount<DrenchedPower>();
        }
    }

}