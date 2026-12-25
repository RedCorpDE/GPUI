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
            if (UiTextStyleUtility.IsOwnedImage(this))
                return;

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
