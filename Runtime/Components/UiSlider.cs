using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    [ExecuteAlways]
    [AddComponentMenu("RedCorp GPUI/Controls/Slider")]
    public sealed class UiSlider : Slider, IUiStyledElement
    {
        [SerializeField] private UiComponentStyleMode styleMode = UiComponentStyleMode.StyleAsset;
        [SerializeField] private SliderUiStyle authoredStyle;
        [SerializeField] private UiSliderStyleData localStyle = new UiSliderStyleData();
        [SerializeField] private UiRectShape trackShape;
        [SerializeField] private UiRectShape fillShape;
        [SerializeField] private UiRectShape handleShape;
        private UiTheme activeTheme;
        private UiSliderStyleData effectiveStyle;

        public UiSliderStyleData LocalStyle => localStyle ?? (localStyle = new UiSliderStyleData());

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
            SliderUiStyle style = styleMode == UiComponentStyleMode.StyleAsset
                ? UiStyleResolver.ResolveEffectiveStyle(authoredStyle, activeTheme)
                : null;
            effectiveStyle = style != null ? style.Data : LocalStyle;
            ApplySliderStyle(effectiveStyle, activeTheme);
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);
            ApplyHandleState(state, instant);
        }

        private void ApplySliderStyle(UiSliderStyleData style, UiTheme theme)
        {
            if (style == null)
                return;

            if (trackShape != null)
                trackShape.Apply(style.track, theme);
            if (fillShape != null)
                fillShape.Apply(style.fill, theme);
            if (handleShape != null)
                handleShape.Apply(style.handle, theme);
        }

        private void ApplyHandleState(SelectionState state, bool instant)
        {
            if (effectiveStyle == null || handleRect == null)
                return;

            float scale = state == SelectionState.Pressed ? Mathf.Max(0.01f, effectiveStyle.handlePressedScale) : 1f;
            Vector3 targetScale = Vector3.one * scale;
            if (instant || !Application.IsPlaying(gameObject) || effectiveStyle.transitionDuration <= 0f)
            {
                UiTweenRunner.CancelScale(handleRect);
                handleRect.localScale = targetScale;
            }
            else
                UiTweenRunner.PlayScale(handleRect, targetScale, effectiveStyle.transitionDuration, effectiveStyle.transitionCurve);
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
