using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    [ExecuteAlways]
    [AddComponentMenu("RedCorp GPUI/Controls/Toggle")]
    public sealed class UiToggle : Toggle, IUiStyledElement
    {
        [SerializeField] private UiComponentStyleMode styleMode = UiComponentStyleMode.StyleAsset;
        [SerializeField] private ToggleUiStyle authoredStyle;
        [SerializeField] private UiToggleStyleData localStyle = new UiToggleStyleData();
        [SerializeField] private UiRectShape background;
        [SerializeField] private UiImage checkmark;
        [SerializeField] private UiText label;
        private UiTheme activeTheme;
        private UiToggleStyleData effectiveStyle;
        private SelectionState lastSelectionState = SelectionState.Normal;

        public UiToggleStyleData LocalStyle => localStyle ?? (localStyle = new UiToggleStyleData());

        protected override void OnEnable()
        {
            base.OnEnable();
            onValueChanged.AddListener(HandleToggleChanged);
            RefreshThemeScope();
            RefreshStyle();
        }

        protected override void OnDisable()
        {
            onValueChanged.RemoveListener(HandleToggleChanged);
            base.OnDisable();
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
        internal bool OwnsImage(UiImage image) => checkmark == image;

        public void RefreshStyle()
        {
            ToggleUiStyle style = styleMode == UiComponentStyleMode.StyleAsset
                ? UiStyleResolver.ResolveEffectiveStyle(authoredStyle, activeTheme)
                : null;
            effectiveStyle = style != null ? style.Data : LocalStyle;
            ApplyStyle(true);
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);
            lastSelectionState = state;
            ApplyStyle(instant);
        }

        private void HandleToggleChanged(bool value)
        {
            ApplyStyle(false);
        }

        private void ApplyStyle(bool instant)
        {
            if (effectiveStyle == null)
                return;

            if (background != null)
                background.Apply(effectiveStyle.background, activeTheme);
            if (checkmark != null)
                checkmark.ApplyImageStyle(effectiveStyle.checkmark, activeTheme);
            if (label != null)
                label.ApplyTextStyle(effectiveStyle.label, activeTheme);

            Graphic checkmarkGraphic = checkmark != null ? checkmark : graphic;
            if (checkmarkGraphic == null)
                return;

            float alpha = isOn ? effectiveStyle.onAlpha : effectiveStyle.offAlpha;
            CanvasGroup group = checkmarkGraphic.GetComponent<CanvasGroup>();
            if (group == null)
            {
#if UNITY_EDITOR
                if (!Application.IsPlaying(gameObject))
                    group = UnityEditor.Undo.AddComponent<CanvasGroup>(checkmarkGraphic.gameObject);
                else
#endif
                    group = checkmarkGraphic.gameObject.AddComponent<CanvasGroup>();
            }

            if (instant || !Application.IsPlaying(gameObject) || effectiveStyle.transitionDuration <= 0f || lastSelectionState == SelectionState.Disabled)
            {
                UiTweenRunner.CancelAlpha(group);
                group.alpha = alpha;
            }
            else
                UiTweenRunner.PlayAlpha(group, alpha, effectiveStyle.transitionDuration, effectiveStyle.transitionCurve);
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
