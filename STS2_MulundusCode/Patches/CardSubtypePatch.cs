using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.addons.mega_text;
using STS2_Mulundus.STS2_MulundusCode.Extensions;

namespace STS2_Mulundus.STS2_MulundusCode.Patches;

[HarmonyPatch]
public static class CardSubtypePatch
{
    [HarmonyPatch(typeof(NCard), "UpdateTypePlaque")]
    [HarmonyPostfix]
    public static void UpdateSubtypePlaque(NCard __instance, MegaLabel ____typeLabel)
    {
        var card = __instance.Model;

        if (card == null)
            return;

        var subtypes = card.GetSubtypeNames().ToArray();

        if (subtypes.Length == 0)
            return;

        var cardType = card.Type
            .ToLocString()
            .GetFormattedText();

        var subtypeText = string.Join(" · ", subtypes);

        ____typeLabel.SetTextAutoSize(
            $"{cardType} — {subtypeText}"
        );
    }
    
    [HarmonyPatch(typeof(NCard), "UpdateTypePlaqueSizeAndPosition")]
    [HarmonyPostfix]
    public static void ResizeSubtypePlaque(NCard __instance, MegaLabel ____typeLabel, NinePatchRect ____typePlaque)
    {
        var card = __instance.Model;

        if (card == null || !card.GetSubtypeNames().Any())
            return;

        var font = ____typeLabel.GetThemeFont("font");
        var fontSize = ____typeLabel.GetThemeFontSize("font_size");

        var textWidth = font.GetStringSize(
            ____typeLabel.Text,
            HorizontalAlignment.Left,
            -1,
            fontSize
        ).X;

        var requiredWidth = Mathf.Max(
            61f,
            Mathf.Ceil(textWidth + 17f)
        );

        var originalSize = ____typePlaque.Size;

        if (originalSize.X >= requiredWidth)
            return;

        var centerX =
            ____typePlaque.Position.X + originalSize.X / 2f;

        ____typePlaque.Size = new Vector2(
            requiredWidth,
            originalSize.Y
        );

        ____typePlaque.Position = new Vector2(
            centerX - ____typePlaque.Size.X / 2f,
            ____typePlaque.Position.Y
        );
    }
}