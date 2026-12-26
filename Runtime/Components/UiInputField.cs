using TMPro;
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [ExecuteAlways]
    [AddComponentMenu("Red Corp/Modular General Purpose UI Framework/Controls/Input Field")]
    public sealed class UiInputField : TMP_InputField, IUiStyledElement
    {
        [SerializeField] private UiComponentStyleMode styleMode = UiComponentStyleMode.StyleAsset;
        [SerializeField] private InputFieldUiStyle authoredStyle;
        [SerializeField] private UiInputFieldStyleData localStyle = new UiInputFieldStyleData();
        [SerializeField] private UiRectShape background;
        [SerializeField, HideInInspector] private UiTextStyleBinding textBinding = new UiTextStyleBinding();
        [SerializeField, HideInInspector] private UiTextStyleBinding placeholderBinding = new UiTextStyleBinding();
        private UiTheme activeTheme;

        public UiInputFieldStyleData LocalStyle => localStyle ?? (localStyle = new UiInputFieldStyleData());

        protected override void OnEnable()
        {
            base.OnEnable();
            RefreshThemeScope();
            RefreshStyle();
        }

        protected override void OnTransformParentChanged()
        {
            base.OnTransformParentChanged();
#if UNITY_EDITOR
            if (!Application.IsPlaying(gameObject))
            {
                UiEditorRefreshQueue.Enqueue(this, RefreshEditorStyle);
                return;
            }
#endif
            RefreshThemeScope();
            RefreshStyle();
        }

        public void RefreshThemeScope()
        {
            activeTheme = UiThemeLookup.FindActiveTheme(this, authoredStyle);
        }

        internal bool OwnsText(UiText text) => textComponent == text || placeholder == text;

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
            UiTextStyleUtility.Apply(textComponent, style.text, theme, textBinding ?? (textBinding = new UiTextStyleBinding()));
            UiTextStyleUtility.Apply(placeholder as TMP_Text, style.placeholder, theme, placeholderBinding ?? (placeholderBinding = new UiTextStyleBinding()));
            // TMP otherwise reads textComponent.color instead of the
            // configured caretColor, even after its setter succeeds.
            customCaretColor = true;
            caretColor = style.caretColor.Resolve(theme);
            selectionColor = style.selectionColor.Resolve(theme);
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            UiEditorRefreshQueue.Enqueue(this, RefreshEditorStyle);
        }

        private void RefreshEditorStyle()
        {
            if (!Application.IsPlaying(gameObject))
            {
                RefreshThemeScope();
                RefreshStyle();
            }
        }
#endif
    }
}
