using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    [ExecuteAlways]
    [AddComponentMenu("RedCorp GPUI/Layout/Auto Layout")]
    public sealed class UiAutoLayout : LayoutGroup, IUiStyledElement
    {
        [SerializeField] private UiComponentStyleMode styleMode = UiComponentStyleMode.StyleAsset;
        [SerializeField] private AutoLayoutUiStyle authoredStyle;
        [SerializeField] private UiAutoLayoutStyleData localStyle = new UiAutoLayoutStyleData();
        [SerializeField] private UiAutoLayoutDirection direction = UiAutoLayoutDirection.Horizontal;
        [SerializeField] private float gap = 8f;
        [SerializeField] private bool controlChildWidth = true;
        [SerializeField] private bool controlChildHeight = true;
        private UiTheme activeTheme;

        public UiAutoLayoutStyleData LocalStyle => localStyle ?? (localStyle = new UiAutoLayoutStyleData());
        public float Gap => gap;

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
            AutoLayoutUiStyle style = styleMode == UiComponentStyleMode.StyleAsset
                ? UiStyleResolver.ResolveEffectiveStyle(authoredStyle, activeTheme)
                : null;
            UiAutoLayoutStyleData data = style != null ? style.Data : LocalStyle;

            direction = data.direction;
            gap = data.gap.Resolve(activeTheme);
            childAlignment = data.childAlignment;
            SetDirty();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            RefreshThemeScope();
            RefreshStyle();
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

        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();
            SetLayoutInputForAxis(0f, 0f, -1f, 0);
        }

        public override void CalculateLayoutInputVertical()
        {
            SetLayoutInputForAxis(0f, 0f, -1f, 1);
        }

        public override void SetLayoutHorizontal()
        {
            Layout();
        }

        public override void SetLayoutVertical()
        {
            Layout();
        }

        private void Layout()
        {
            Rect rect = rectTransform.rect;
            float x = padding.left;
            float y = padding.top;
            float rowHeight = 0f;
            float columnWidth = 0f;
            float maxWidth = rect.width - padding.horizontal;
            float maxHeight = rect.height - padding.vertical;

            for (int i = 0; i < rectChildren.Count; i++)
            {
                RectTransform child = rectChildren[i];
                float width = LayoutUtility.GetPreferredWidth(child);
                float height = LayoutUtility.GetPreferredHeight(child);
                if (width <= 0f) width = child.rect.width;
                if (height <= 0f) height = child.rect.height;

                if (direction == UiAutoLayoutDirection.HorizontalWrap && x > padding.left && x + width > maxWidth)
                {
                    x = padding.left;
                    y += rowHeight + gap;
                    rowHeight = 0f;
                }
                else if (direction == UiAutoLayoutDirection.VerticalWrap && y > padding.top && y + height > maxHeight)
                {
                    y = padding.top;
                    x += columnWidth + gap;
                    columnWidth = 0f;
                }

                SetChildAlongAxis(child, 0, x, controlChildWidth ? width : child.rect.width);
                SetChildAlongAxis(child, 1, y, controlChildHeight ? height : child.rect.height);

                if (direction == UiAutoLayoutDirection.Vertical || direction == UiAutoLayoutDirection.VerticalWrap)
                {
                    y += height + gap;
                    columnWidth = Mathf.Max(columnWidth, width);
                }
                else
                {
                    x += width + gap;
                    rowHeight = Mathf.Max(rowHeight, height);
                }
            }
        }
    }
}
