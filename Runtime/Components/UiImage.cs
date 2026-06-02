using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    [ExecuteAlways]
    [AddComponentMenu("RedCorp GPUI/Display/Image")]
    public sealed class UiImage : Image, IUiStyledElement
    {
        [SerializeField] private UiComponentStyleMode styleMode = UiComponentStyleMode.StyleAsset;
        [SerializeField] private ImageUiStyle authoredStyle;
        [SerializeField] private UiImageStyleData localStyle = new UiImageStyleData();
        private UiTheme activeTheme;

        public UiImageStyleData LocalStyle => localStyle ?? (localStyle = new UiImageStyleData());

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
            ImageUiStyle style = styleMode == UiComponentStyleMode.StyleAsset
                ? UiStyleResolver.ResolveEffectiveStyle(authoredStyle, activeTheme)
                : null;
            ApplyImageStyle(style != null ? style.Data : LocalStyle, activeTheme);
        }

        public void ApplyImageStyle(UiImageStyleData style, UiTheme theme)
        {
            if (style == null)
                return;

            color = style.tint.Resolve(theme);
            Sprite resolvedSprite = style.sprite.Resolve(theme);
            if (resolvedSprite != null)
                sprite = resolvedSprite;
            material = style.material.Resolve(theme);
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
