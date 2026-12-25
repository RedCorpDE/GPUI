using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    [ExecuteAlways]
    [AddComponentMenu("RedCorp GPUI/Controls/Button")]
    public sealed class UiButton : Button, IUiStyledElement
    {
        [SerializeField] private UiComponentStyleMode styleMode = UiComponentStyleMode.StyleAsset;
        [SerializeField] private ButtonUiStyle authoredStyle;
        [SerializeField] private UiButtonStyleData localStyle = new UiButtonStyleData();
        [SerializeField] private UiRectShape background;
        [SerializeField] private UiText label;
        [SerializeField] private UiImage icon;
        private UiTheme activeTheme;
        private UiButtonStyleData effectiveStyle;
        private SelectionState lastSelectionState = SelectionState.Normal;
        private Vector3 authoredScale;
        private bool hasAuthoredScale;

        public UiButtonStyleData LocalStyle => localStyle ?? (localStyle = new UiButtonStyleData());

        protected override void OnEnable()
        {
            if (!hasAuthoredScale && Application.IsPlaying(gameObject) && transform is RectTransform rect)
            {
                authoredScale = rect.localScale;
                hasAuthoredScale = true;
            }

            base.OnEnable();
            RefreshThemeScope();
            RefreshStyle();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (hasAuthoredScale && transform is RectTransform rect)
            {
                UiTweenRunner.CancelScale(rect);
                rect.localScale = authoredScale;
            }

            hasAuthoredScale = false;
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

        internal bool OwnsText(UiText text) => label == text;
        internal bool OwnsImage(UiImage image) => icon == image;

        public void RefreshStyle()
        {
            ButtonUiStyle style = styleMode == UiComponentStyleMode.StyleAsset
                ? UiStyleResolver.ResolveEffectiveStyle(authoredStyle, activeTheme)
                : null;
            effectiveStyle = style != null ? style.Data : LocalStyle;
            ApplyState(lastSelectionState, true);
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);
            lastSelectionState = state;
            ApplyState(state, instant);
        }

        protected override void InstantClearState()
        {
            base.InstantClearState();
            lastSelectionState = SelectionState.Normal;
            ApplyState(lastSelectionState, true);
        }

        private void ApplyState(SelectionState state, bool instant)
        {
            if (effectiveStyle == null)
                return;

            UiButtonStateStyleData stateStyle = GetStateStyle(effectiveStyle, state) ?? effectiveStyle.normal;
            if (stateStyle == null)
                return;

            if (background != null)
                background.Apply(stateStyle.background, activeTheme);
            if (label != null)
                label.ApplyTextStyle(stateStyle.label, activeTheme);
            if (icon != null)
                icon.ApplyImageStyle(stateStyle.icon, activeTheme);

            RectTransform targetTransform = transform as RectTransform;
            if (targetTransform == null || !Application.IsPlaying(gameObject))
                return; // Do not write animated state into authored prefab transforms.

            if (!hasAuthoredScale)
            {
                authoredScale = targetTransform.localScale;
                hasAuthoredScale = true;
            }

            float factor = stateStyle.scale;
            if (factor <= 0f || float.IsNaN(factor) || float.IsInfinity(factor))
                factor = 1f;

            Vector3 targetScale = authoredScale * Mathf.Max(0.01f, factor);
            if (instant || effectiveStyle.transitionDuration <= 0f)
            {
                UiTweenRunner.CancelScale(targetTransform);
                targetTransform.localScale = targetScale;
            }
            else
                UiTweenRunner.PlayScale(targetTransform, targetScale, effectiveStyle.transitionDuration, effectiveStyle.transitionCurve);
        }

        private static UiButtonStateStyleData GetStateStyle(UiButtonStyleData style, SelectionState state)
        {
            switch (state)
            {
                case SelectionState.Highlighted:
                    return style.highlighted;
                case SelectionState.Pressed:
                    return style.pressed;
                case SelectionState.Selected:
                    return style.selected;
                case SelectionState.Disabled:
                    return style.disabled;
                default:
                    return style.normal;
            }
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
