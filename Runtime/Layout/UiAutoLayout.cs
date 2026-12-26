using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Unity.Scripting.LifecycleManagement;

namespace RedCorp.GPUI.Runtime
{
    // All static fields are capture-free immutable metric selectors; instance
    // layout state is not static and must not be reset via generated callbacks.
    [NoAutoStaticsCleanup]
    [ExecuteAlways]
    [AddComponentMenu("Red Corp/Modular General Purpose UI Framework/Layout/Auto Layout")]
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
        private static readonly Func<ILayoutElement, float> MinWidth = element => FiniteProviderSize(element.minWidth);
        private static readonly Func<ILayoutElement, float> MinHeight = element => FiniteProviderSize(element.minHeight);
        private static readonly Func<ILayoutElement, float> PreferredWidth = element => FiniteProviderSize(element.preferredWidth);
        private static readonly Func<ILayoutElement, float> PreferredHeight = element => FiniteProviderSize(element.preferredHeight);
        private static readonly Func<ILayoutElement, float> FlexibleWidth = element => FiniteProviderSize(element.flexibleWidth);
        private static readonly Func<ILayoutElement, float> FlexibleHeight = element => FiniteProviderSize(element.flexibleHeight);

        private readonly List<LayoutLine> lines = new List<LayoutLine>();
        private readonly List<MainAllocation> allocations = new List<MainAllocation>();
        private readonly List<int> horizontalPassColumns = new List<int>();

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

            if (direction != data.direction)
                horizontalPassColumns.Clear();
            direction = data.direction;
            float resolvedGap = data.gap.Resolve(activeTheme);
            gap = float.IsNaN(resolvedGap) || float.IsInfinity(resolvedGap) ? 0f : Mathf.Max(0f, resolvedGap);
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
#if UNITY_6000_6_OR_NEWER
            float max = axis == main && !Wrap && rectChildren.Count > 0 ? 0f : float.PositiveInfinity;
#endif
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
                    {
                        flexible += ChildFlex(rectChildren[i], axis);
#if UNITY_6000_6_OR_NEWER
                        max += ChildMax(rectChildren[i], axis) + (i > 0 ? gap : 0f);
#endif
                    }
                }
            }
            else
            {
                BuildLines(main);
#if UNITY_6000_6_OR_NEWER
                if (!Wrap)
                {
                    for (int i = 0; i < rectChildren.Count; i++)
                        max = Mathf.Min(max, ChildMax(rectChildren[i], axis));
                }
#endif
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
#if UNITY_6000_6_OR_NEWER
            // uGUI 2.6+ replaced the old overload and added maximum dimensions.
            // A conflicting child minimum must not be reduced below its minimum.
            max = Mathf.Max(min, max);
            SetLayoutInputForAxis(min + axisPadding, max + axisPadding,
                Mathf.Clamp(preferred, min, max) + axisPadding, flexible, axis);
#else
            SetLayoutInputForAxis(min + axisPadding, Mathf.Max(min, preferred) + axisPadding, flexible, axis);
#endif
        }

        private float ChildSize(RectTransform child, int axis, bool preferred)
        {
            bool control = axis == 0 ? controlChildWidth : controlChildHeight;
            // Native LayoutGroup drives anchors to the top-left even for a
            // non-controlled dimension. Its sizeDelta is the retained size,
            // not the previous stretched rect measured before that change.
            if (!control)
                return FiniteRectSize(child.sizeDelta[axis]);

            float actual = FiniteRectSize(child.rect.size[axis]);

            // Unlike GetPreferredSize (which defaults to zero), preserve an
            // authored zero while distinguishing an absent layout-size provider.
            float min = LayoutUtility.GetLayoutProperty(child, axis == 0 ? MinWidth : MinHeight, -1f);
            float request = LayoutUtility.GetLayoutProperty(child, axis == 0 ? PreferredWidth : PreferredHeight, -1f);

            float max = ChildMax(child, axis);
            if (min < 0f && request < 0f)
            {
                // A flex-only provider is not an absent size provider. In a
                // straight run use native zero minimum/preferred; otherwise
                // a previously driven flexible size becomes a permanent new
                // minimum, preventing the layout from shrinking on reflow.
                if (!Wrap && ChildFlex(child, axis) > 0f)
                    return 0f;
                return Mathf.Min(actual, max);
            }

            // A provider with preferred size but no explicit minimum follows
            // uGUI's zero minimum convention, not the pre-layout Rect size.
            min = Mathf.Max(0f, min);
            return preferred ? Mathf.Clamp(request, min, Mathf.Max(min, max)) : min;
        }

        private float ChildMax(RectTransform child, int axis)
        {
            bool control = axis == 0 ? controlChildWidth : controlChildHeight;
            if (!control)
                return float.PositiveInfinity; // Native uncontrolled child does not cap its group.

#if UNITY_6000_6_OR_NEWER
            float min = Mathf.Max(0f, LayoutUtility.GetLayoutProperty(child, axis == 0 ? MinWidth : MinHeight, -1f));
            return Mathf.Max(min, LayoutUtility.GetMaxSize(child, axis));
#else
            return float.PositiveInfinity;
#endif
        }

        private float ChildFlex(RectTransform child, int axis)
        {
            bool control = axis == 0 ? controlChildWidth : controlChildHeight;
            if (!control)
                return 0f;

            return Mathf.Max(0f, LayoutUtility.GetLayoutProperty(child,
                axis == 0 ? FlexibleWidth : FlexibleHeight, 0f));
        }

        // Reject malformed size providers before native priority resolution,
        // so an invalid high-priority value cannot mask a valid lower one.
        private static float FiniteProviderSize(float value) =>
            float.IsNaN(value) || float.IsInfinity(value) || value < 0f ? -1f : value;

        private static float FiniteRectSize(float value) => Mathf.Max(0f, FiniteProviderSize(value));

        private void BuildLines(int main, List<int> forcedColumns = null)
        {
            lines.Clear();
            int cross = 1 - main;
            float available = Mathf.Max(0f, rectTransform.rect.size[main] -
                (main == 0 ? padding.horizontal : padding.vertical));

            LayoutLine line = default;
            int column = 0;
            for (int i = 0; i < rectChildren.Count; i++)
            {
                RectTransform child = rectChildren[i];
                float size = ChildSize(child, main, true);
                bool newLine = forcedColumns != null
                    ? line.count >= forcedColumns[column]
                    : line.mainPreferred + gap + size > available;
                if (Wrap && line.count > 0 && newLine)
                {
                    lines.Add(line);
                    line = default;
                    column++;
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
            if (Wrap && main == 1)
            {
                if (axis == 0)
                {
                    horizontalPassColumns.Clear();
                    for (int i = 0; i < lines.Count; i++)
                        horizontalPassColumns.Add(lines[i].count);
                }
                else if (HasHorizontalPartition() && !MatchesHorizontalPartition())
                {
                    // A parent may drive the height during Unity's vertical
                    // pass, after we already placed the horizontal columns.
                    // Keep the same partition for both axes this pass (no
                    // overlap), then request native reflow. Do not write X in
                    // SetLayoutVertical or size children on the wrong axis.
                    BuildLines(main, horizontalPassColumns);
                    SetDirty();
                }
            }
            else
                horizontalPassColumns.Clear();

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

                float lineMain = AllocateMainSizes(line, main, sizeFactor, availableMain);
                float mainPosition = GetStartOffset(main, lineMain);
                float lineCross = CrossLineSize(line, availableCross);
                for (int i = line.start; i < line.start + line.count; i++)
                {
                    RectTransform child = rectChildren[i];
                    float mainSize = allocations[i - line.start].size;
                    float crossSize = ChildSize(child, cross, true);
                    if (!Wrap)
                    {
                        if (ChildFlex(child, cross) > 0f)
                            crossSize = Mathf.Max(crossSize, availableCross);

                        crossSize = Mathf.Max(ChildSize(child, cross, false),
                            Mathf.Min(crossSize, Mathf.Min(availableCross, ChildMax(child, cross))));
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

        private bool HasHorizontalPartition()
        {
            if (horizontalPassColumns.Count == 0)
                return false;
            int count = 0;
            for (int i = 0; i < horizontalPassColumns.Count; i++)
                count += horizontalPassColumns[i];
            return count == rectChildren.Count;
        }

        private bool MatchesHorizontalPartition()
        {
            if (lines.Count != horizontalPassColumns.Count)
                return false;
            for (int i = 0; i < lines.Count; i++)
                if (lines[i].count != horizontalPassColumns[i])
                    return false;
            return true;
        }

        private float AllocateMainSizes(LayoutLine line, int axis, float sizeFactor, float available)
        {
            allocations.Clear();
            double baseTotal = Math.Max(0, line.count - 1) * (double)gap;
            for (int i = line.start; i < line.start + line.count; i++)
            {
                RectTransform child = rectChildren[i];
                float size = Mathf.Lerp(ChildSize(child, axis, false), ChildSize(child, axis, true), sizeFactor);
                float maximum = Mathf.Max(size, ChildMax(child, axis));
                float flex = Wrap ? 0f : ChildFlex(child, axis);
                allocations.Add(new MainAllocation { size = size, maximum = maximum, flex = flex });
                baseTotal += size;
            }

            // Water-fill only genuinely flexible children. Once a child reaches
            // its native maximum, its unused share is redistributed to the rest.
            // The reusable allocation list avoids extra per-layout child arrays.
            double surplus = Math.Max(0d, available - baseTotal);
            while (surplus > 0d)
            {
                // Recompute after each cap rather than subtracting a huge
                // weight from its rounded sum and losing a small survivor.
                double totalFlex = 0d;
                for (int i = 0; i < allocations.Count; i++)
                    totalFlex += allocations[i].flex;
                if (totalFlex <= 0d)
                    break;
                double unit = surplus / totalFlex;
                bool capped = false;
                for (int i = 0; i < allocations.Count; i++)
                {
                    MainAllocation entry = allocations[i];
                    if (entry.flex <= 0f)
                        continue;

                    float room = Mathf.Max(0f, entry.maximum - entry.size);
                    if (room >= entry.flex * unit)
                        continue;

                    entry.size += room;
                    surplus = Math.Max(0d, surplus - room);
                    entry.flex = 0f;
                    allocations[i] = entry;
                    capped = true;
                }

                if (capped)
                    continue;

                for (int i = 0; i < allocations.Count; i++)
                {
                    MainAllocation entry = allocations[i];
                    if (entry.flex > 0f)
                        entry.size = (float)Math.Min(entry.maximum, entry.size + entry.flex * unit);
                    allocations[i] = entry;
                }

                break;
            }

            float total = Mathf.Max(0, line.count - 1) * gap;
            for (int i = 0; i < allocations.Count; i++)
                total += allocations[i].size;

            return total;
        }

        private float CrossLineSize(LayoutLine line, float available)
        {
            if (Wrap)
                return line.crossPreferred;

            float preferred = line.crossFlexible > 0f ? Mathf.Max(line.crossPreferred, available) : line.crossPreferred;
            return Mathf.Max(line.crossMin, Mathf.Min(preferred, available));
        }

        private struct MainAllocation
        {
            public float size;
            public float maximum;
            public float flex;
        }

        private struct LayoutLine
        {
            public int start;
            public int count;
            public float mainMin;
            public float mainPreferred;
            public float crossMin;
            public float crossPreferred;
            public float crossFlexible;
        }
    }
}
