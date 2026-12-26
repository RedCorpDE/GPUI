using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    [ExecuteAlways]
    [AddComponentMenu("Red Corp/Modular General Purpose UI Framework/Display/Image")]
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

        public override void CrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale)
        {
            // Native Toggle invokes Graphic.CrossFadeAlpha even for
            // SetIsOnWithoutNotify and silent ToggleGroup changes. Only the
            // explicitly owned GPUI checkmark redirects that effect.
            if (Application.IsPlaying(gameObject))
            {
                UiToggle toggle = GetComponentInParent<UiToggle>(true);
                if (toggle != null && toggle.TryApplyNativeCheckmarkEffect(this, alpha, duration))
                    return;
            }

            base.CrossFadeAlpha(alpha, duration, ignoreTimeScale);
        }

        internal void ResetNativeToggleAlpha()
        {
#if UNITY_EDITOR
            if (!Application.IsPlaying(gameObject))
            {
                canvasRenderer.SetAlpha(1f);
                return;
            }
#endif
            // Stop any earlier native alpha tween. GPUI's CanvasGroup is the
            // sole alpha owner; otherwise the native renderer also multiplies
            // the authored off/on alpha.
            base.CrossFadeAlpha(1f, 0f, true);
        }

        public void ApplyImageStyle(UiImageStyleData style, UiTheme theme)
        {
            if (style == null)
                return;

            color = style.tint.Resolve(theme);
            Sprite resolvedSprite = style.sprite.Resolve(theme);
            // A configured token owns its resolution, including a null
            // value/fallback. An entirely unconfigured sprite reference
            // deliberately preserves an authored native sprite.
            if (resolvedSprite != null || (style.sprite.useToken && style.sprite.token != null))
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
