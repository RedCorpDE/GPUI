using System;
using System.Collections.Generic;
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
        private static readonly Func<ILayoutElement, float> MinWidth = element => element.minWidth;
        private static readonly Func<ILayoutElement, float> MinHeight = element => element.minHeight;
        private static readonly Func<ILayoutElement, float> PreferredWidth = element => element.preferredWidth;
        private static readonly Func<ILayoutElement, float> PreferredHeight = element => element.preferredHeight;

        private readonly List<LayoutLine> lines = new List<LayoutLine>();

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
            gap = Mathf.Max(0f, data.gap.Resolve(activeTheme));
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

        private bool Horizontal => direction == UiAutoLayoutDirection.Horizontal ||
                                   direction == UiAutoLayoutDirection.HorizontalWrap;
        private bool Wrap => direction == UiAutoLayoutDirection.HorizontalWrap ||
                             direction == UiAutoLayoutDirection.VerticalWrap;
        private int MainAxis => Horizontal ? 0 : 1;

        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();
            CalculateInput(0);
        }

        public override void CalculateLayoutInputVertical()
        {
            CalculateInput(1);
        }

        public override void SetLayoutHorizontal()
        {
            SetLayoutAxis(0);
        }

        public override void SetLayoutVertical()
        {
            SetLayoutAxis(1);
        }

        private void CalculateInput(int axis)
        {
            int main = MainAxis;
            float min = 0f;
            float preferred = 0f;
            float flexible = 0f;
            if (axis == main)
            {
                for (int i = 0; i < rectChildren.Count; i++)
                {
                    float childMin = ChildSize(rectChildren[i], axis, false);
                    float childPreferred = ChildSize(rectChildren[i], axis, true);
                    if (Wrap)
                        min = Mathf.Max(min, childMin);
                    else
                        min += childMin + (i > 0 ? gap : 0f);

                    // Preferred wrap width/height is the unwrapped run; a parent
                    // may constrain it down to the largest child's minimum size.
                    preferred += childPreferred + (i > 0 ? gap : 0f);
                    if (!Wrap)
                        flexible += ChildFlex(rectChildren[i], axis);
                }
            }
            else
            {
                BuildLines(main);
                for (int i = 0; i < lines.Count; i++)
                {
                    LayoutLine line = lines[i];
                    min += line.crossMin + (i > 0 ? gap : 0f);
                    preferred += line.crossPreferred + (i > 0 ? gap : 0f);
                    if (!Wrap)
                        flexible = Mathf.Max(flexible, line.crossFlexible);
                }
            }

            float axisPadding = axis == 0 ? padding.horizontal : padding.vertical;
            SetLayoutInputForAxis(min + axisPadding, Mathf.Max(min, preferred) + axisPadding, flexible, axis);
        }

        private float ChildSize(RectTransform child, int axis, bool preferred)
        {
            float actual = Mathf.Max(0f, child.rect.size[axis]);
            bool control = axis == 0 ? controlChildWidth : controlChildHeight;
            if (!control)
                return actual;

            // Unlike GetPreferredSize (which defaults to zero), preserve an
            // authored zero while distinguishing an absent layout-size provider.
            float min = LayoutUtility.GetLayoutProperty(child, axis == 0 ? MinWidth : MinHeight, -1f);
            float request = LayoutUtility.GetLayoutProperty(child, axis == 0 ? PreferredWidth : PreferredHeight, -1f);

            if (min < 0f && request < 0f)
                return actual;

            // A provider with preferred size but no explicit minimum follows
            // uGUI's zero minimum convention, not the pre-layout Rect size.
            min = Mathf.Max(0f, min);
            return preferred ? Mathf.Max(min, request) : min;
        }

        private float ChildFlex(RectTransform child, int axis)
        {
            bool control = axis == 0 ? controlChildWidth : controlChildHeight;
            return control ? Mathf.Max(0f, LayoutUtility.GetFlexibleSize(child, axis)) : 0f;
        }

        private void BuildLines(int main)
        {
            lines.Clear();
            int cross = 1 - main;
            float available = Mathf.Max(0f, rectTransform.rect.size[main] -
                (main == 0 ? padding.horizontal : padding.vertical));

            LayoutLine line = default;
            for (int i = 0; i < rectChildren.Count; i++)
            {
                RectTransform child = rectChildren[i];
                float size = ChildSize(child, main, true);
                if (Wrap && line.count > 0 && line.mainPreferred + gap + size > available)
                {
                    lines.Add(line);
                    line = default;
                }

                if (line.count == 0)
                    line.start = i;
                else
                {
                    line.mainPreferred += gap;
                    line.mainMin += gap;
                }

                line.count++;
                line.mainPreferred += size;
                line.mainMin += ChildSize(child, main, false);
                line.mainFlexible += ChildFlex(child, main);
                line.crossPreferred = Mathf.Max(line.crossPreferred, ChildSize(child, cross, true));
                line.crossMin = Mathf.Max(line.crossMin, ChildSize(child, cross, false));
                line.crossFlexible = Mathf.Max(line.crossFlexible, ChildFlex(child, cross));
            }

            if (line.count > 0)
                lines.Add(line);
        }

        private void SetLayoutAxis(int axis)
        {
            int main = MainAxis;
            int cross = 1 - main;
            BuildLines(main);

            float availableMain = Mathf.Max(0f, rectTransform.rect.size[main] -
                (main == 0 ? padding.horizontal : padding.vertical));
            float availableCross = Mathf.Max(0f, rectTransform.rect.size[cross] -
                (cross == 0 ? padding.horizontal : padding.vertical));
            float totalCross = 0f;
            for (int i = 0; i < lines.Count; i++)
                totalCross += CrossLineSize(lines[i], availableCross) + (i > 0 ? gap : 0f);

            float crossPosition = GetStartOffset(cross, totalCross);

            foreach (LayoutLine line in lines)
            {
                // In a constrained straight run, shrink controlled elements
                // proportionately between their native minimum and preferred size.
                float sizeFactor = Mathf.InverseLerp(line.mainMin, line.mainPreferred, availableMain);
                if (availableMain >= line.mainPreferred)
                    sizeFactor = 1f;

                float lineMain = Mathf.Lerp(line.mainMin, line.mainPreferred, sizeFactor);
                float flexPerUnit = !Wrap && line.mainFlexible > 0f
                    ? Mathf.Max(0f, availableMain - lineMain) / line.mainFlexible
                    : 0f;
                lineMain += flexPerUnit * line.mainFlexible;
                float mainPosition = GetStartOffset(main, lineMain);
                float lineCross = CrossLineSize(line, availableCross);
                for (int i = line.start; i < line.start + line.count; i++)
                {
                    RectTransform child = rectChildren[i];
                    float mainSize = Mathf.Lerp(ChildSize(child, main, false), ChildSize(child, main, true), sizeFactor)
                        + ChildFlex(child, main) * flexPerUnit;
                    float crossSize = ChildSize(child, cross, true);
                    if (!Wrap)
                    {
                        if (ChildFlex(child, cross) > 0f)
                            crossSize = Mathf.Max(crossSize, availableCross);

                        crossSize = Mathf.Max(ChildSize(child, cross, false), Mathf.Min(crossSize, availableCross));
                    }
                    float position = axis == main
                        ? mainPosition
                        : crossPosition + (lineCross - crossSize) * GetAlignmentOnAxis(cross);

                    bool control = axis == 0 ? controlChildWidth : controlChildHeight;
                    if (control)
                        SetChildAlongAxis(child, axis, position, axis == main ? mainSize : crossSize);
                    else
                        SetChildAlongAxis(child, axis, position);

                    mainPosition += mainSize + gap;
                }

                crossPosition += lineCross + gap;
            }
        }

        private float CrossLineSize(LayoutLine line, float available)
        {
            if (Wrap)
                return line.crossPreferred;

            float preferred = line.crossFlexible > 0f ? Mathf.Max(line.crossPreferred, available) : line.crossPreferred;
            return Mathf.Max(line.crossMin, Mathf.Min(preferred, available));
        }

        private struct LayoutLine
        {
            public int start;
            public int count;
            public float mainMin;
            public float mainPreferred;
            public float mainFlexible;
            public float crossMin;
            public float crossPreferred;
            public float crossFlexible;
        }
    }
}
