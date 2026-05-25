using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    public static class GPUIElementAppearanceApplier
    {
        public static void ApplyBackground(Image image, GPUIBackgroundAppearance appearance, GPUIPalette palette)
        {
            if (image == null)
                return;

            image.color = appearance.Fill.Resolve(palette);
            image.sprite = appearance.Sprite;
            image.material = appearance.Material;
        }

        public static void ApplyText(TMP_Text text, GPUIDetailAppearance appearance, GPUIPalette palette)
        {
            if (text == null)
                return;

            text.color = appearance.Text.Resolve(palette);
            if (!GPUIPaletteResolver.TryResolveTypography(palette, appearance.Typography, out GPUITypographyDefinition typography))
                return;

            if (typography.Font != null)
                text.font = typography.Font;

            if (typography.Size > 0f)
                text.fontSize = typography.Size;

            text.fontStyle = typography.Style;
        }

        public static void ApplyIcon(Image image, GPUIDetailAppearance appearance, GPUIPalette palette)
        {
            if (image == null)
                return;

            image.color = appearance.Icon.Resolve(palette);
        }
    }
}
