using TMPro;
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [ExecuteAlways]
    [AddComponentMenu("RedCorp GPUI/Controls/Dropdown")]
    public sealed class UiDropdown : TMP_Dropdown, IUiStyledElement
    {
        [SerializeField] private UiComponentStyleMode styleMode = UiComponentStyleMode.StyleAsset;
        [SerializeField] private DropdownUiStyle authoredStyle;
        [SerializeField] private UiDropdownStyleData localStyle = new UiDropdownStyleData();
        [SerializeField] private UiRectShape background;
        [SerializeField] private UiImage arrow;
        [SerializeField] private UiRectShape itemBackground;
        private UiTheme activeTheme;

        public UiDropdownStyleData LocalStyle => localStyle ?? (localStyle = new UiDropdownStyleData());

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

        internal bool OwnsText(UiText text) => captionText == text || itemText == text;
        internal bool OwnsImage(UiImage image) => arrow == image;

        public void RefreshStyle()
        {
            DropdownUiStyle style = styleMode == UiComponentStyleMode.StyleAsset
                ? UiStyleResolver.ResolveEffectiveStyle(authoredStyle, activeTheme)
                : null;
            ApplyDropdownStyle(style != null ? style.Data : LocalStyle, activeTheme);
        }

        private void ApplyDropdownStyle(UiDropdownStyleData style, UiTheme theme)
        {
            if (style == null)
                return;

            if (background != null)
                background.Apply(style.background, theme);
            UiTextStyleUtility.Apply(captionText, style.caption, theme);
            UiTextStyleUtility.Apply(itemText, style.itemText, theme);
            if (arrow != null)
                arrow.ApplyImageStyle(style.arrow, theme);
            if (itemBackground != null)
                itemBackground.Apply(style.itemBackground, theme);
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
