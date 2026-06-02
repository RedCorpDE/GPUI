using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [ExecuteAlways]
    [AddComponentMenu("RedCorp GPUI/Display/Panel")]
    public sealed class UiPanel : MonoBehaviour, IUiStyledElement
    {
        [SerializeField] private UiComponentStyleMode styleMode = UiComponentStyleMode.StyleAsset;
        [SerializeField] private PanelUiStyle authoredStyle;
        [SerializeField] private UiPanelStyleData localStyle = new UiPanelStyleData();
        [SerializeField] private UiRectShape background;
        private UiTheme activeTheme;

        public UiPanelStyleData LocalStyle => localStyle ?? (localStyle = new UiPanelStyleData());
        public UiRectShape Background => background;

        private void OnEnable()
        {
            RefreshThemeScope();
            RefreshStyle();
        }

        public void RefreshThemeScope()
        {
            activeTheme = UiThemeLookup.FindActiveTheme(this, authoredStyle);
        }

        public void RefreshStyle()
        {
            PanelUiStyle style = styleMode == UiComponentStyleMode.StyleAsset
                ? UiStyleResolver.ResolveEffectiveStyle(authoredStyle, activeTheme)
                : null;
            ApplyPanelStyle(style != null ? style.Data : LocalStyle, activeTheme);
        }

        public void ApplyPanelStyle(UiPanelStyleData style, UiTheme theme)
        {
            if (background == null)
                background = GetComponent<UiRectShape>();
            if (background == null)
                background = gameObject.AddComponent<UiRectShape>();

            background.Apply(style, theme);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (Application.isPlaying)
                return;

            RefreshThemeScope();
            RefreshStyle();
        }
#endif
    }
}
