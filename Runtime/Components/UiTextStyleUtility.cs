using System;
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

        public static void Apply(TMP_Text text, UiTextStyleData style, UiTheme theme, UiTextStyleBinding binding)
        {
            if (text is UiText styledText)
            {
                binding.Release();
                styledText.ApplyTextStyle(style, theme);
                return;
            }

            ApplyCore(text, style, theme, binding);
        }

        public static void ApplyCore(TMP_Text text, UiTextStyleData style, UiTheme theme, UiTextStyleBinding binding)
        {
            if (text == null || style == null)
            {
                binding.Release();
                return;
            }

            text.color = style.color.Resolve(theme);
            text.fontSize = style.fontSize;
            text.fontStyle = style.fontStyle;
            text.alignment = style.alignment;
            if (style.font != null)
                text.font = style.font;
            binding.Apply(text, theme != null ? theme.StyleSheet : null, style.tmpStyleName);
        }
    }

    // Only the two native values overridden by GPUI are retained. The snapshot
    // is serialized with the owning control because TMP's sheet and style
    // selection are themselves serialized, including in editor preview.
    [Serializable]
    internal sealed class UiTextStyleBinding
    {
        [SerializeField] private TMP_Text target;
        [SerializeField] private TMP_StyleSheet authoredSheet;
        [SerializeField] private int authoredStyleHash;
        [SerializeField] private TMP_StyleSheet appliedSheet;
        [SerializeField] private int appliedStyleHash;
        [SerializeField] private bool ownsStyle;

        public void Apply(TMP_Text text, TMP_StyleSheet themeSheet, string styleName)
        {
            if (target != text)
                Release();

            bool explicitStyle = !string.IsNullOrWhiteSpace(styleName);
            bool nextOwns = themeSheet != null || explicitStyle;
            // TMP's native textStyle getter requires a project Settings asset.
            // Leave its authored sheet and selection intact until that asset exists.
            if (text == null || (!ownsStyle && !nextOwns) || TMP_Settings.LoadDefaultSettings() == null)
                return;

            TMP_StyleSheet currentSheet = text.styleSheet;
            int currentHash = text.textStyle.hashCode;
            if (!ownsStyle || currentSheet != appliedSheet)
                authoredSheet = currentSheet;
            if (!ownsStyle || currentHash != appliedStyleHash)
                authoredStyleHash = currentHash;

            TMP_StyleSheet desiredSheet = themeSheet != null ? themeSheet : authoredSheet;
            TMP_Style desiredStyle = explicitStyle
                ? Resolve(desiredSheet, styleName.Trim())
                : Resolve(desiredSheet, authoredStyleHash);
            SetNativeStyle(text, currentSheet, currentHash, desiredSheet, desiredStyle);

            ownsStyle = nextOwns;
            target = nextOwns ? text : null;
            appliedSheet = nextOwns ? desiredSheet : null;
            appliedStyleHash = nextOwns ? desiredStyle.hashCode : 0;
            if (!nextOwns)
            {
                authoredSheet = null;
                authoredStyleHash = 0;
            }
        }

        public void Release()
        {
            if (ownsStyle && target != null)
            {
                TMP_StyleSheet currentSheet = target.styleSheet;
                bool hasSettings = TMP_Settings.LoadDefaultSettings() != null;
                if (hasSettings || currentSheet == appliedSheet)
                {
                    int currentHash = hasSettings ? target.textStyle.hashCode : appliedStyleHash;
                    TMP_StyleSheet desiredSheet = currentSheet == appliedSheet ? authoredSheet : currentSheet;
                    int desiredHash = currentHash == appliedStyleHash ? authoredStyleHash : currentHash;
                    SetNativeStyle(target, currentSheet, currentHash, desiredSheet, Resolve(desiredSheet, desiredHash));
                }
            }

            target = null;
            authoredSheet = null;
            authoredStyleHash = 0;
            appliedSheet = null;
            appliedStyleHash = 0;
            ownsStyle = false;
        }

        // Raw TMP dropdown options inherit the native values from their
        // authored template. Carry that template's baseline into each live
        // clone rather than mistaking its inherited theme for authored data.
        public UiTextStyleBinding CopyFor(TMP_Text clone)
        {
            if (!ownsStyle || clone == null)
                return new UiTextStyleBinding();

            return new UiTextStyleBinding
            {
                target = clone,
                authoredSheet = authoredSheet,
                authoredStyleHash = authoredStyleHash,
                appliedSheet = appliedSheet,
                appliedStyleHash = appliedStyleHash,
                ownsStyle = true
            };
        }

        private static TMP_Style Resolve(TMP_StyleSheet sheet, string name) =>
            (sheet != null ? sheet.GetStyle(name) : null) ??
            (DefaultSheet != null ? DefaultSheet.GetStyle(name) : null) ?? TMP_Style.NormalStyle;

        private static TMP_Style Resolve(TMP_StyleSheet sheet, int hash) =>
            (sheet != null ? sheet.GetStyle(hash) : null) ??
            (DefaultSheet != null ? DefaultSheet.GetStyle(hash) : null) ?? TMP_Style.NormalStyle;

        private static TMP_StyleSheet DefaultSheet =>
            TMP_Settings.LoadDefaultSettings() != null ? TMP_Settings.defaultStyleSheet : null;

        private static void SetNativeStyle(TMP_Text text, TMP_StyleSheet currentSheet, int currentHash,
            TMP_StyleSheet desiredSheet, TMP_Style desiredStyle)
        {
            if (currentSheet != desiredSheet)
                text.styleSheet = desiredSheet;
            if (currentSheet != desiredSheet || currentHash != desiredStyle.hashCode)
                text.textStyle = desiredStyle;
        }
    }
}
