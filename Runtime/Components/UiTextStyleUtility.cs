using TMPro;

namespace RedCorp.GPUI.Runtime
{
    internal static class UiTextStyleUtility
    {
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
