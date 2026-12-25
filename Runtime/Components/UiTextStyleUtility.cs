using TMPro;
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    internal static class UiTextStyleUtility
    {
        // Parent controls author the appearance of explicitly assigned visual slots.
        // A nested slot must not resolve its own standalone style immediately
        // after its parent's state/theme refresh.
        public static bool IsOwnedText(UiText text)
        {
            for (Transform current = text.transform.parent; current != null; current = current.parent)
            {
                if (current.TryGetComponent(out UiButton button) && button.isActiveAndEnabled && button.OwnsText(text))
                    return true;
                if (current.TryGetComponent(out UiToggle toggle) && toggle.isActiveAndEnabled && toggle.OwnsText(text))
                    return true;
                if (current.TryGetComponent(out UiProgressBar progress) && progress.isActiveAndEnabled && progress.OwnsText(text))
                    return true;
                if (current.TryGetComponent(out UiInputField input) && input.isActiveAndEnabled && input.OwnsText(text))
                    return true;
                if (current.TryGetComponent(out UiDropdown dropdown) && dropdown.isActiveAndEnabled && dropdown.OwnsText(text))
                    return true;
            }

            return false;
        }

        public static bool IsOwnedImage(UiImage image)
        {
            for (Transform current = image.transform.parent; current != null; current = current.parent)
            {
                if (current.TryGetComponent(out UiButton button) && button.isActiveAndEnabled && button.OwnsImage(image))
                    return true;
                if (current.TryGetComponent(out UiToggle toggle) && toggle.isActiveAndEnabled && toggle.OwnsImage(image))
                    return true;
                if (current.TryGetComponent(out UiDropdown dropdown) && dropdown.isActiveAndEnabled && dropdown.OwnsImage(image))
                    return true;
            }

            return false;
        }

        public static void Apply(TMP_Text text, UiTextStyleData style, UiTheme theme)
        {
            if (text == null || style == null)
                return;

            text.color = style.color.Resolve(theme);
            text.fontSize = style.fontSize;
            text.fontStyle = style.fontStyle;
            text.alignment = style.alignment;
            if (style.font != null)
                text.font = style.font;
            if (theme != null && theme.StyleSheet != null)
                text.styleSheet = theme.StyleSheet;
        }
    }
}
