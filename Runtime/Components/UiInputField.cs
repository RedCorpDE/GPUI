using TMPro;
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [ExecuteAlways]
    [AddComponentMenu("RedCorp GPUI/Controls/Input Field")]
    public sealed class UiInputField : TMP_InputField, IUiStyledElement
    {
        [SerializeField] private UiComponentStyleMode styleMode = UiComponentStyleMode.StyleAsset;
        [SerializeField] private InputFieldUiStyle authoredStyle;
        [SerializeField] private UiInputFieldStyleData localStyle = new UiInputFieldStyleData();
        [SerializeField] private UiRectShape background;
        private UiTheme activeTheme;

        public UiInputFieldStyleData LocalStyle => localStyle ?? (localStyle = new UiInputFieldStyleData());

        protected override void OnEnable()
        {
            base.OnEnable();
            RefreshThemeScope();
            RefreshStyle();
        }

        public void RefreshThemeScope()
        {
            activeTheme = UiThemeLookup.FindActiveTheme(this, authoredStyle);
        }

        public void RefreshStyle()
        {
            InputFieldUiStyle style = styleMode == UiComponentStyleMode.StyleAsset
                ? UiStyleResolver.ResolveEffectiveStyle(authoredStyle, activeTheme)
                : null;
            ApplyInputFieldStyle(style != null ? style.Data : LocalStyle, activeTheme);
        }

        private void ApplyInputFieldStyle(UiInputFieldStyleData style, UiTheme theme)
        {
            if (style == null)
                return;

            if (background != null)
                background.Apply(style.background, theme);
            UiTextStyleUtility.Apply(textComponent, style.text, theme);
            UiTextStyleUtility.Apply(placeholder as TMP_Text, style.placeholder, theme);
            caretColor = style.caretColor.Resolve(theme);
            selectionColor = style.selectionColor.Resolve(theme);
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            if (Application.isPlaying)
                return;

            RefreshThemeScope();
            RefreshStyle();
        }
#endif
    }
}
