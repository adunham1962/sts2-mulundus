using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2_Mulundus.STS2_MulundusCode.Powers;

namespace STS2_Mulundus.STS2_MulundusCode.Patches;

[HarmonyPatch(typeof(CardPileCmd))]
public static class CardDrawPatch
{
    [HarmonyPatch(nameof(CardPileCmd.Draw), typeof(PlayerChoiceContext), typeof(decimal), typeof(Player), typeof(bool))]
    [HarmonyPrefix]
    public static void DrawAdditivePatch(PlayerChoiceContext choiceContext, ref decimal count, Player player, bool fromHandDraw)
    {
        if (count <= 0 || fromHandDraw)
            return;

        if (choiceContext.LastInvolvedModel is not CardModel card || card.Owner != player || card.Pile?.Type != PileType.Play)
            return;

        count += player.Creature.GetPowerAmount<IntelligencePower>();
    }
}