using HarmonyLib;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Screens.CardSelection;

namespace STS2_Mulundus.STS2_MulundusCode.Patches;

[HarmonyPatch(typeof(NSimpleCardSelectScreen), "OnCardClicked")]
public static class CardSelectionPatch
{
    [HarmonyPrefix]
    public static bool BodyAndMindSelection(
        CardModel card,
        HashSet<CardModel> ____selectedCards,
        CardSelectorPrefs ____prefs)
    {
        // Only apply this restriction to Body and Mind.
        if (____prefs.Prompt.LocEntryKey !=
            "STS2_MULUNDUS-BODY_AND_MIND.selectionScreenPrompt")
        {
            return true;
        }

        // Always allow deselecting an already selected card.
        if (____selectedCards.Contains(card))
            return true;

        // Prevent selecting unsupported card types.
        if (card.Type is not (CardType.Attack or CardType.Skill))
            return false;

        // Prevent selecting another card of the same type.
        return !____selectedCards.Any(c => c.Type == card.Type);
    }
}