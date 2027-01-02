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
        // Opt-in settings; defaults preserve the original line and wrap behavior.
        [SerializeField] private bool childForceExpandWidth;
        [SerializeField] private bool childForceExpandHeight;
        [SerializeField] private bool childScaleWidth;
        [SerializeField] private bool childScaleHeight;
        [SerializeField] private bool reverseArrangement;

        private UiTheme activeTheme;
        private Vector2 resolvedSpacing = new Vector2(8f, 8f);
        private Vector2 gridCellSize = new Vector2(100f, 100f);
        private GridLayoutGroup.Constraint gridConstraint;
        private int gridConstraintCount = 2;
        private GridLayoutGroup.Corner gridStartCorner;
        private GridLayoutGroup.Axis gridStartAxis;
        private bool gridFitWidth;
        private bool gridFitHeight;
        private GridPartition gridHorizontalPass;
        private bool gridHorizontalPassValid;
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
        public UiAutoLayoutDirection Direction => direction;
        public Vector2 Spacing => resolvedSpacing;
        public Vector2 GridCellSize => gridCellSize;
        public GridLayoutGroup.Constraint GridConstraint => gridConstraint;
        public int GridConstraintCount => gridConstraintCount;
        public GridLayoutGroup.Axis GridStartAxis => gridStartAxis;
        public GridLayoutGroup.Corner GridStartCorner => gridStartCorner;
        public bool GridFitWidth => gridFitWidth;
        public bool GridFitHeight => gridFitHeight;
        public int GridColumns => Grid ? CurrentGridPartition().columns : 0;
        public int GridRows => Grid ? CurrentGridPartition().rows : 0;
        public bool ControlChildWidth { get => controlChildWidth; set => SetProperty(ref controlChildWidth, value); }
        public bool ControlChildHeight { get => controlChildHeight; set => SetProperty(ref controlChildHeight, value); }
        public bool ChildForceExpandWidth { get => childForceExpandWidth; set => SetProperty(ref childForceExpandWidth, value); }
        public bool ChildForceExpandHeight { get => childForceExpandHeight; set => SetProperty(ref childForceExpandHeight, value); }
        public bool ChildScaleWidth { get => childScaleWidth; set => SetProperty(ref childScaleWidth, value); }
        public bool ChildScaleHeight { get => childScaleHeight; set => SetProperty(ref childScaleHeight, value); }
        public bool ReverseArrangement { get => reverseArrangement; set => SetProperty(ref reverseArrangement, value); }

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
            direction = Enum.IsDefined(typeof(UiAutoLayoutDirection), data.direction)
                ? data.direction : UiAutoLayoutDirection.Horizontal;
            gap = FiniteRectSize(data.gap.Resolve(activeTheme));
            resolvedSpacing = data.useSeparateGaps
                ? new Vector2(FiniteRectSize(data.horizontalGap.Resolve(activeTheme)), FiniteRectSize(data.verticalGap.Resolve(activeTheme)))
                : new Vector2(gap, gap);
            gridCellSize = new Vector2(Mathf.Max(1f, FiniteRectSize(data.gridCellSize.x)),
                Mathf.Max(1f, FiniteRectSize(data.gridCellSize.y)));
            gridConstraint = Enum.IsDefined(typeof(GridLayoutGroup.Constraint), data.gridConstraint)
                ? data.gridConstraint : GridLayoutGroup.Constraint.Flexible;
            gridConstraintCount = Mathf.Max(1, data.gridConstraintCount);
            gridStartAxis = Enum.IsDefined(typeof(GridLayoutGroup.Axis), data.gridStartAxis)
                ? data.gridStartAxis : GridLayoutGroup.Axis.Horizontal;
            gridStartCorner = Enum.IsDefined(typeof(GridLayoutGroup.Corner), data.gridStartCorner)
                ? data.gridStartCorner : GridLayoutGroup.Corner.UpperLeft;
            gridFitWidth = data.gridFitWidth;
            gridFitHeight = data.gridFitHeight;
            gridHorizontalPassValid = false;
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
        private bool Grid => direction == UiAutoLayoutDirection.Grid;
        private float GapOnAxis(int axis) => resolvedSpacing[axis];
        private bool ControlsAxis(int axis) => axis == 0 ? controlChildWidth : controlChildHeight;
        private bool ForceExpand(int axis) => axis == 0 ? childForceExpandWidth : childForceExpandHeight;
        private bool UsesScale(int axis) => axis == 0 ? childScaleWidth : childScaleHeight;
        private float SignedScale(RectTransform child, int axis)
        {
            if (!UsesScale(axis))
                return 1f;
            float value = child.localScale[axis];
            return float.IsNaN(value) || float.IsInfinity(value) ? 1f : value;
        }
        private float MetricScale(RectTransform child, int axis) => Mathf.Abs(SignedScale(child, axis));

        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();
            if (reverseArrangement)
                rectChildren.Reverse();
            gridHorizontalPassValid = false;
            if (Grid)
                CalculateGridInput(0);
            else
                CalculateInput(0);
        }

        public override void CalculateLayoutInputVertical()
        {
            if (Grid)
                CalculateGridInput(1);
            else
                CalculateInput(1);
        }

        public override void SetLayoutHorizontal()
        {
            if (Grid)
                SetGridAxis(0);
            else
                SetLayoutAxis(0);
        }

        public override void SetLayoutVertical()
        {
            if (Grid)
                SetGridAxis(1);
            else
                SetLayoutAxis(1);
        }

        private void CalculateInput(int axis)
        {
            int main = MainAxis;
            float axisGap = GapOnAxis(axis);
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
                        min += childMin + (i > 0 ? axisGap : 0f);

                    // Preferred wrap width/height is the unwrapped run; a parent
                    // may constrain it down to the largest child's minimum size.
                    preferred += childPreferred + (i > 0 ? axisGap : 0f);
                    if (!Wrap)
                    {
                        flexible += ChildFlex(rectChildren[i], axis);
#if UNITY_6000_6_OR_NEWER
                        max += ChildMax(rectChildren[i], axis) + (i > 0 ? axisGap : 0f);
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
                    min += line.crossMin + (i > 0 ? axisGap : 0f);
                    preferred += line.crossPreferred + (i > 0 ? axisGap : 0f);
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

        private float ChildSize(RectTransform child, int axis, bool preferred) =>
            ScaleFiniteMetric(ChildSizeUnscaled(child, axis, preferred), MetricScale(child, axis));

        private float ChildSizeUnscaled(RectTransform child, int axis, bool preferred)
        {
            bool control = ControlsAxis(axis);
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

            float max = ChildMaxUnscaled(child, axis);
            if (min < 0f && request < 0f)
            {
                // A flex-only provider is not an absent size provider. In a
                // straight run use native zero minimum/preferred; otherwise
                // a previously driven flexible size becomes a permanent new
                // minimum, preventing the layout from shrinking on reflow.
                if ((!Wrap || ForceExpand(axis)) && ChildFlex(child, axis) > 0f)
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
            float scale = MetricScale(child, axis);
            if (!ControlsAxis(axis))
                return float.PositiveInfinity;
            // An invisible scaled child consumes no space and must not cap
            // the maximum extent of an otherwise flexible group.
            if (scale == 0f)
                return float.PositiveInfinity;
            float maximum = ChildMaxUnscaled(child, axis);
            return float.IsPositiveInfinity(maximum) ? maximum : ScaleFiniteMetric(maximum, scale);
        }

        private float ChildMaxUnscaled(RectTransform child, int axis)
        {
            bool control = ControlsAxis(axis);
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
            float flexible = ControlsAxis(axis)
                ? Mathf.Max(0f, LayoutUtility.GetLayoutProperty(child,
                    axis == 0 ? FlexibleWidth : FlexibleHeight, 0f))
                : 0f;
            if (ForceExpand(axis))
                flexible = Mathf.Max(1f, flexible);
            return ScaleFiniteMetric(flexible, MetricScale(child, axis));
        }

        // Reject malformed size providers before native priority resolution,
        // so an invalid high-priority value cannot mask a valid lower one.
        private static float FiniteProviderSize(float value) =>
            float.IsNaN(value) || float.IsInfinity(value) || value < 0f ? -1f : value;

        private static float FiniteRectSize(float value) => Mathf.Max(0f, FiniteProviderSize(value));

        private static float ScaleFiniteMetric(float value, float scale) =>
            (float)Math.Min(float.MaxValue, (double)value * scale);

        private void BuildLines(int main, List<int> forcedColumns = null)
        {
            lines.Clear();
            int cross = 1 - main;
            float mainGap = GapOnAxis(main);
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
                    : line.mainPreferred + mainGap + size > available;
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
                    line.mainPreferred += mainGap;
                    line.mainMin += mainGap;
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
            float mainGap = GapOnAxis(main);
            float crossGap = GapOnAxis(cross);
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
                totalCross += CrossLineSize(lines[i], availableCross) + (i > 0 ? crossGap : 0f);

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
                    else if (ForceExpand(cross) && ControlsAxis(cross))
                    {
                        // Wrap keeps natural line heights/widths, but opt-in
                        // cross expansion fills an individual line's slot.
                        crossSize = Mathf.Clamp(lineCross, ChildSize(child, cross, false),
                            Mathf.Max(ChildSize(child, cross, false), ChildMax(child, cross)));
                    }

                    float slotSize = axis == main ? mainSize : lineCross;
                    float childSize = axis == main ? mainSize : crossSize;
                    if (!ControlsAxis(axis))
                        childSize = ChildSize(child, axis, true);
                    float position = (axis == main ? mainPosition : crossPosition)
                        + (slotSize - childSize) * GetAlignmentOnAxis(axis);
                    PlaceChild(child, axis, position, childSize);

                    mainPosition += mainSize + mainGap;
                }

                crossPosition += lineCross + crossGap;
            }
        }

        private void PlaceChild(RectTransform child, int axis, float position, float visualSize)
        {
            if (!UsesScale(axis))
            {
                if (ControlsAxis(axis))
                    SetChildAlongAxis(child, axis, position, visualSize);
                else
                    SetChildAlongAxis(child, axis, position);
                return;
            }

            float signed = SignedScale(child, axis);
            float scale = Mathf.Abs(signed);
            // Keep the visual leading edge correct for a mirrored child.
            if (signed < 0f)
                position += visualSize;
            if (ControlsAxis(axis) && scale > 0f)
                SetChildAlongAxisWithScale(child, axis, position,
                    (float)Math.Min(float.MaxValue, (double)visualSize / scale), signed);
            else
                SetChildAlongAxisWithScale(child, axis, position, signed);
        }

        private bool GridFitsAxis(int axis) => axis == 0 ? gridFitWidth : gridFitHeight;
        private float InnerSize(int axis) => FiniteRectSize(rectTransform.rect.size[axis]
            - (axis == 0 ? padding.horizontal : padding.vertical));

        private static int DivideRoundUp(int count, int divisor) =>
            count <= 0 ? 0 : 1 + (count - 1) / Mathf.Max(1, divisor);

        private int FitTrackCount(int axis, int childCount)
        {
            float cell = gridCellSize[axis], spacing = GapOnAxis(axis);
            // Only choose as many flexible tracks as there are actual children.
            double possible = Math.Floor(((double)InnerSize(axis) + spacing + 0.0001d)
                / ((double)cell + spacing));
            return (int)Math.Max(1d, Math.Min(childCount, possible));
        }

        private GridPartition ResolveGridPartition()
        {
            int count = rectChildren.Count;
            if (count == 0)
                return default;
            if (gridConstraint == GridLayoutGroup.Constraint.FixedColumnCount)
                return new GridPartition(gridConstraintCount, DivideRoundUp(count, gridConstraintCount), count);
            if (gridConstraint == GridLayoutGroup.Constraint.FixedRowCount)
                return new GridPartition(DivideRoundUp(count, gridConstraintCount), gridConstraintCount, count);
            // Flexible horizontal-first wraps with current width; vertical-first
            // wraps with current height, using the same two-pass reflow rule as
            // the existing vertical wrap mode.
            if (gridStartAxis == GridLayoutGroup.Axis.Horizontal)
            {
                int columns = FitTrackCount(0, count);
                return new GridPartition(columns, DivideRoundUp(count, columns), count);
            }
            int rows = FitTrackCount(1, count);
            return new GridPartition(DivideRoundUp(count, rows), rows, count);
        }

        private GridPartition CurrentGridPartition() =>
            gridHorizontalPassValid && gridHorizontalPass.count == rectChildren.Count
                ? gridHorizontalPass : ResolveGridPartition();

        private float GridExtent(int tracks, int axis, float cell) =>
            tracks == 0 ? 0f : (float)Math.Min(float.MaxValue,
                tracks * (double)cell + (tracks - 1) * (double)GapOnAxis(axis));

        private float GridCellOnAxis(int tracks, int axis)
        {
            if (tracks == 0 || !GridFitsAxis(axis))
                return gridCellSize[axis];
            return (float)Math.Max(0d, ((double)InnerSize(axis) - (tracks - 1d) * GapOnAxis(axis)) / tracks);
        }

        private void CalculateGridInput(int axis)
        {
            GridPartition partition = axis == 1 ? CurrentGridPartition() : ResolveGridPartition();
            int tracks = axis == 0 ? partition.columns : partition.rows;
            int minimumTracks = tracks;
            if (axis == 0 && gridConstraint == GridLayoutGroup.Constraint.Flexible && partition.count > 0
                && gridStartAxis == GridLayoutGroup.Axis.Horizontal)
            {
                minimumTracks = 1;
                // Horizontal-first measurement happens before a parent assigns
                // its width. Use a stable preferred width, like native Grid.
                // Vertical-first instead reports the columns actually needed at
                // the current height, just as the existing vertical wrap does.
                tracks = Mathf.CeilToInt(Mathf.Sqrt(partition.count));
            }
            float min = GridExtent(minimumTracks, axis, GridFitsAxis(axis) ? 0f : gridCellSize[axis]);
            float preferred = Mathf.Max(min, GridExtent(tracks, axis, gridCellSize[axis]));
            float axisPadding = axis == 0 ? padding.horizontal : padding.vertical;
            float flexible = GridFitsAxis(axis) && tracks > 0 ? 1f : 0f;
#if UNITY_6000_6_OR_NEWER
            SetLayoutInputForAxis(min + axisPadding, float.PositiveInfinity, preferred + axisPadding, flexible, axis);
#else
            SetLayoutInputForAxis(min + axisPadding, preferred + axisPadding, flexible, axis);
#endif
        }

        private void SetGridAxis(int axis)
        {
            GridPartition partition = ResolveGridPartition();
            if (axis == 0)
            {
                gridHorizontalPass = partition;
                gridHorizontalPassValid = true;
            }
            else if (gridHorizontalPassValid && gridHorizontalPass.count == partition.count
                && (gridHorizontalPass.columns != partition.columns || gridHorizontalPass.rows != partition.rows))
            {
                // A vertical parent can change the height between passes.
                // Match columns/rows used in the horizontal pass, then let
                // the native layout pipeline rebuild with the new dimensions.
                partition = gridHorizontalPass;
                SetDirty();
            }
            if (partition.count == 0)
                return;

            int tracks = axis == 0 ? partition.columns : partition.rows;
            float cell = GridCellOnAxis(tracks, axis);
            float spacing = GapOnAxis(axis);
            float start = GetStartOffset(axis, GridExtent(tracks, axis, cell));
            bool columnFirst = gridStartAxis == GridLayoutGroup.Axis.Vertical;
            int corner = (int)gridStartCorner;
            bool reverseAxis = axis == 0 ? corner % 2 == 1 : corner / 2 == 1;
            for (int i = 0; i < rectChildren.Count; i++)
            {
                int column = columnFirst ? i / partition.rows : i % partition.columns;
                int row = columnFirst ? i % partition.rows : i / partition.columns;
                int track = axis == 0 ? column : row;
                if (reverseAxis)
                    track = tracks - 1 - track;
                RectTransform child = rectChildren[i];
                float size = ControlsAxis(axis) ? cell : ChildSize(child, axis, true);
                float position = start + track * (cell + spacing) + (cell - size) * GetAlignmentOnAxis(axis);
                PlaceChild(child, axis, position, size);
            }
        }

        private readonly struct GridPartition
        {
            public readonly int columns;
            public readonly int rows;
            public readonly int count;

            public GridPartition(int columns, int rows, int count)
            {
                this.columns = columns;
                this.rows = rows;
                this.count = count;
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
            float axisGap = GapOnAxis(axis);
            double baseTotal = Math.Max(0, line.count - 1) * (double)axisGap;
            for (int i = line.start; i < line.start + line.count; i++)
            {
                RectTransform child = rectChildren[i];
                float size = Mathf.Lerp(ChildSize(child, axis, false), ChildSize(child, axis, true), sizeFactor);
                float maximum = Mathf.Max(size, ChildMax(child, axis));
                float flex = Wrap ? (ForceExpand(axis) ? Mathf.Max(MetricScale(child, axis), ChildFlex(child, axis)) : 0f) : ChildFlex(child, axis);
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

            float total = Mathf.Max(0, line.count - 1) * axisGap;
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
