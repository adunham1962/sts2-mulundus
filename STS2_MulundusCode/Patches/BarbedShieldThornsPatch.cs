using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Patches;

[HarmonyPatch(typeof(ThornsPower), nameof(ThornsPower.BeforeDamageReceived))]
public static class BarbedShieldThornsPatch
{
    [HarmonyPrefix]
    private static bool Prefix(ThornsPower __instance, PlayerChoiceContext choiceContext,
        Creature target, ValueProp props, Creature? dealer, ref Task __result)
    {
        var shield = __instance.Owner.GetPower<BarbedShieldPower>();
        if (shield is null || shield.Amount <= 0 || dealer is null ||
            !shield.IsIncomingAttack(target, dealer, props))
            return true;

        // Replace only the empowered retaliation. Preserve the native Thorns
        // timing, source and damage flags, without modifying its Power Amount.
        __result = Retaliate(choiceContext, __instance, shield, dealer);
        return false;
    }

    private static async Task Retaliate(PlayerChoiceContext choiceContext, ThornsPower thorns,
        BarbedShieldPower shield, Creature attacker)
    {
        var damage = thorns.Amount * 2m;
        await shield.ConsumeCharge(choiceContext);
        await CreatureCmd.Damage(choiceContext, attacker, damage,
            ValueProp.Unpowered | ValueProp.SkipHurtAnim, thorns.Owner, null, null);
    }
}
