using TMPro;
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [ExecuteAlways]
    [AddComponentMenu("RedCorp GPUI/Display/Text")]
    public sealed class UiText : TextMeshProUGUI, IUiStyledElement
    {
        [SerializeField] private UiComponentStyleMode styleMode = UiComponentStyleMode.StyleAsset;
        [SerializeField] private TextUiStyle authoredStyle;
        [SerializeField] private UiTextStyleData localStyle = new UiTextStyleData();
        private UiTheme activeTheme;

        public UiTextStyleData LocalStyle => localStyle ?? (localStyle = new UiTextStyleData());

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

        public void RefreshStyle()
        {
            if (UiTextStyleUtility.IsOwnedText(this))
                return;

            TextUiStyle style = styleMode == UiComponentStyleMode.StyleAsset
                ? UiStyleResolver.ResolveEffectiveStyle(authoredStyle, activeTheme)
                : null;
            ApplyTextStyle(style != null ? style.Data : LocalStyle, activeTheme);
        }

        public void ApplyTextStyle(UiTextStyleData style, UiTheme theme)
        {
            if (style == null)
                return;

            color = style.color.Resolve(theme);
            fontSize = style.fontSize;
            fontStyle = style.fontStyle;
            alignment = style.alignment;
            if (style.font != null)
                font = style.font;
            if (theme != null && theme.StyleSheet != null)
                styleSheet = theme.StyleSheet;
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
