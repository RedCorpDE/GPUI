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
        private SelectionState lastSelectionState = SelectionState.Normal;
        private RectTransform scaledHandle;
        private Vector3 authoredHandleScale;

        public UiSliderStyleData LocalStyle => localStyle ?? (localStyle = new UiSliderStyleData());

        protected override void OnEnable()
        {
            base.OnEnable();
            RefreshThemeScope();
            RefreshStyle();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            RestoreHandleScale();
        }

        private void RestoreHandleScale()
        {
            if (scaledHandle != null)
            {
                UiTweenRunner.CancelScale(scaledHandle);
                scaledHandle.localScale = authoredHandleScale;
            }

            scaledHandle = null;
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
            ApplyHandleState(lastSelectionState, true);
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);
            lastSelectionState = state;
            ApplyHandleState(state, instant);
        }

        protected override void InstantClearState()
        {
            base.InstantClearState();
            lastSelectionState = SelectionState.Normal;
            ApplyHandleState(lastSelectionState, true);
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
            if (!Application.IsPlaying(gameObject))
                return;

            // Native Slider can drop its handle reference while a GPUI
            // press animation is active. Restore the old authored scale
            // even if there is no replacement transform to animate.
            if (effectiveStyle == null || handleRect == null)
            {
                RestoreHandleScale();
                return;
            }

            if (scaledHandle != handleRect)
            {
                RestoreHandleScale();
                scaledHandle = handleRect;
                authoredHandleScale = scaledHandle.localScale;
            }

            float scale = state == SelectionState.Pressed ? effectiveStyle.handlePressedScale : 1f;
            if (scale <= 0f || float.IsNaN(scale) || float.IsInfinity(scale))
                scale = 1f;
            Vector3 targetScale = authoredHandleScale * Mathf.Max(0.01f, scale);
            if (instant || effectiveStyle.transitionDuration <= 0f)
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
