using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [ExecuteAlways]
    [AddComponentMenu("Red Corp/Modular General Purpose UI Framework/Controls/Progress Bar")]
    public sealed class UiProgressBar : MonoBehaviour, IUiStyledElement
    {
        [SerializeField] private UiComponentStyleMode styleMode = UiComponentStyleMode.StyleAsset;
        [SerializeField] private ProgressBarUiStyle authoredStyle;
        [SerializeField] private UiProgressBarStyleData localStyle = new UiProgressBarStyleData();
        [SerializeField, Range(0f, 1f)] private float value = 0.5f;
        [SerializeField] private UiRectShape background;
        [SerializeField] private UiRectShape fill;
        [SerializeField] private RectTransform fillRect;
        [SerializeField] private UiText label;
        private UiTheme activeTheme;

        public float Value => value;
        public UiProgressBarStyleData LocalStyle => localStyle ?? (localStyle = new UiProgressBarStyleData());
        public RectTransform FillRect => fillRect;

        public void SetFillRect(RectTransform nextFillRect)
        {
            fillRect = nextFillRect;
            ApplyValue();
        }

        private void OnEnable()
        {
            value = Normalize(value, 0f);
            RefreshThemeScope();
            RefreshStyle();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            value = Normalize(value, 0f);
            UiEditorRefreshQueue.Enqueue(this, RefreshEditorStyle);
        }

        private void RefreshEditorStyle()
        {
            if (Application.IsPlaying(gameObject))
            {
                ApplyValue();
                return;
            }

            RefreshThemeScope();
            RefreshStyle();
        }
#endif

        public void SetValue(float nextValue)
        {
            value = Normalize(nextValue, value);
            ApplyValue();
        }

        private void OnTransformParentChanged()
        {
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

        public void RefreshStyle()
        {
            ProgressBarUiStyle style = styleMode == UiComponentStyleMode.StyleAsset
                ? UiStyleResolver.ResolveEffectiveStyle(authoredStyle, activeTheme)
                : null;
            ApplyProgressStyle(style != null ? style.Data : LocalStyle, activeTheme);
        }

        private void ApplyProgressStyle(UiProgressBarStyleData style, UiTheme theme)
        {
            if (style == null)
                return;

            if (background != null)
                background.Apply(style.background, theme);
            if (fill != null)
                fill.Apply(style.fill, theme);
            if (label != null)
            {
                label.gameObject.SetActive(style.showLabel);
                label.ApplyTextStyle(style.label, theme);
            }

            ApplyValue();
        }

        private void ApplyValue()
        {
            if (label != null)
                label.text = $"{Mathf.RoundToInt(value * 100f)}%";

            if (fillRect == null && fill != null)
                fillRect = fill.transform as RectTransform;
            if (fillRect == null)
                return;

            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(value, 1f);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
        }

        private static float Normalize(float next, float previous) =>
            float.IsNaN(next) ? (float.IsNaN(previous) ? 0f : Mathf.Clamp01(previous)) : Mathf.Clamp01(next);
    }
}
