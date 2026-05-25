using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    [ExecuteAlways]
    [AddComponentMenu("GPUI/Layout/Flex Layout Group")]
    public sealed class GPUIFlexLayoutGroup : LayoutGroup
    {
        [SerializeField] private GPUILayoutPreset preset;
        [SerializeField] private GPUIFlexDirection direction = GPUIFlexDirection.Row;
        [SerializeField] private GPUIFlexWrap wrap = GPUIFlexWrap.NoWrap;
        [SerializeField] private float mainGap = 8f;
        [SerializeField] private float crossGap = 8f;
        [SerializeField] private GPUIMainAlignment mainAlignment = GPUIMainAlignment.Start;
        [SerializeField] private GPUICrossAlignment crossAlignment = GPUICrossAlignment.Center;
        [SerializeField] private GPUICrossAlignment lineAlignment = GPUICrossAlignment.Start;
        [SerializeField] private GPUIChildSizeMode childWidthMode = GPUIChildSizeMode.Control;
        [SerializeField] private GPUIChildSizeMode childHeightMode = GPUIChildSizeMode.Control;
        [SerializeField] private bool reverseOrder;
        [SerializeField] private bool ignoreInactiveChildren = true;
        [SerializeField] private bool debugLayoutBounds;

        private readonly List<LayoutItem> items = new List<LayoutItem>(32);
        private readonly List<FlexLine> lines = new List<FlexLine>(8);
        private readonly float[] totalMin = new float[2];
        private readonly float[] totalPreferred = new float[2];
        private readonly float[] totalFlexible = new float[2];

        public GPUILayoutPreset Preset
        {
            get => preset;
            set
            {
                preset = value;
                ApplyPreset();
            }
        }

        public GPUIFlexDirection Direction { get => direction; set { direction = value; SetDirty(); } }
        public GPUIFlexWrap Wrap { get => wrap; set { wrap = value; SetDirty(); } }
        public float MainGap { get => mainGap; set { mainGap = Mathf.Max(0f, value); SetDirty(); } }
        public float CrossGap { get => crossGap; set { crossGap = Mathf.Max(0f, value); SetDirty(); } }
        public GPUIMainAlignment MainAlignment { get => mainAlignment; set { mainAlignment = value; SetDirty(); } }
        public GPUICrossAlignment CrossAlignment { get => crossAlignment; set { crossAlignment = value; SetDirty(); } }
        public GPUICrossAlignment LineAlignment { get => lineAlignment; set { lineAlignment = value; SetDirty(); } }
        public bool ReverseOrder { get => reverseOrder; set { reverseOrder = value; SetDirty(); } }
        public bool DebugLayoutBounds { get => debugLayoutBounds; set => debugLayoutBounds = value; }

        public void RebuildNow()
        {
            SetDirty();
            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
        }

        public void ApplyPreset()
        {
            if (preset == null)
                return;

            direction = preset.direction;
            wrap = preset.wrap;
            mainGap = preset.mainGap;
            crossGap = preset.crossGap;
            mainAlignment = preset.mainAlignment;
            crossAlignment = preset.crossAlignment;
            lineAlignment = preset.lineAlignment;
            childWidthMode = preset.childWidthMode;
            childHeightMode = preset.childHeightMode;
            reverseOrder = preset.reverseOrder;

            if (preset.padding != null)
                padding = new RectOffset(preset.padding.left, preset.padding.right, preset.padding.top, preset.padding.bottom);

            SetDirty();
        }

        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();
            CalculateLayoutInput();
            SetLayoutInputForAxis(totalMin[0], totalPreferred[0], totalFlexible[0], 0);
        }

        public override void CalculateLayoutInputVertical()
        {
            SetLayoutInputForAxis(totalMin[1], totalPreferred[1], totalFlexible[1], 1);
        }

        public override void SetLayoutHorizontal()
        {
            LayoutAxis(0);
        }

        public override void SetLayoutVertical()
        {
            LayoutAxis(1);
        }

        private void CalculateLayoutInput()
        {
            BuildItems();
            BuildLines(GetInnerSize(MainAxis));

            float main = 0f;
            float cross = 0f;
            for (int i = 0; i < lines.Count; i++)
            {
                main = Mathf.Max(main, lines[i].mainSize);
                cross += lines[i].crossSize;
                if (i > 0)
                    cross += crossGap;
            }

            totalMin[MainAxis] = main + PaddingForAxis(MainAxis);
            totalPreferred[MainAxis] = totalMin[MainAxis];
            totalFlexible[MainAxis] = 0f;
            totalMin[CrossAxis] = cross + PaddingForAxis(CrossAxis);
            totalPreferred[CrossAxis] = totalMin[CrossAxis];
            totalFlexible[CrossAxis] = 0f;
        }

        private void LayoutAxis(int axis)
        {
            BuildItems();
            BuildLines(GetInnerSize(MainAxis));

            float availableMain = GetInnerSize(MainAxis);
            float availableCross = GetInnerSize(CrossAxis);
            float usedCross = GetUsedCross();
            ComputeCrossStartAndGap(availableCross, usedCross, out float crossPosition, out float resolvedCrossGap);

            for (int lineIndex = 0; lineIndex < lines.Count; lineIndex++)
            {
                FlexLine line = lines[lineIndex];
                float remainingMain = Mathf.Max(0f, availableMain - line.mainSize);
                bool stretchMain = IsMainStretchMode() && remainingMain > 0f && line.items.Count > 0;
                float usedMainForAlignment = stretchMain ? availableMain : line.mainSize;
                ComputeMainStartAndGap(availableMain, usedMainForAlignment, line.items.Count, out float mainPosition, out float resolvedMainGap);
                float totalFlex = stretchMain ? GetLineFlexibleSize(line, MainAxis) : 0f;
                float evenStretch = stretchMain && totalFlex <= 0f ? remainingMain / line.items.Count : 0f;

                for (int itemIndex = 0; itemIndex < line.items.Count; itemIndex++)
                {
                    LayoutItem item = line.items[itemIndex];
                    float childMain = item.GetSize(MainAxis);
                    float childCross = item.GetSize(CrossAxis);
                    GPUICrossAlignment resolvedCross = item.alignSelf == GPUICrossAlignment.Auto ? crossAlignment : item.alignSelf;

                    if (stretchMain)
                        childMain += totalFlex > 0f ? remainingMain * (item.GetFlexibleSize(MainAxis) / totalFlex) : evenStretch;

                    if (resolvedCross == GPUICrossAlignment.Stretch)
                        childCross = line.crossSize;

                    float itemCrossPosition = crossPosition + GetCrossOffset(line.crossSize, childCross, resolvedCross);

                    if (axis == MainAxis)
                        SetChildAlongAxis(item.rect, axis, mainPosition, childMain);
                    else
                        SetChildAlongAxis(item.rect, axis, itemCrossPosition, childCross);

                    mainPosition += childMain + resolvedMainGap;
                }

                crossPosition += line.crossSize + resolvedCrossGap;
            }
        }

        private void BuildItems()
        {
            items.Clear();

            for (int i = 0; i < rectChildren.Count; i++)
            {
                RectTransform child = rectChildren[i];
                if (ignoreInactiveChildren && !child.gameObject.activeInHierarchy)
                    continue;

                GPUILayoutElement element = child.GetComponent<GPUILayoutElement>();
                if (element != null && element.ignoreLayout)
                    continue;

                float width = GetChildSize(child, 0, childWidthMode);
                float height = GetChildSize(child, 1, childHeightMode);
                items.Add(new LayoutItem(child, element, width, height));
            }

            items.Sort(CompareItems);
            if (reverseOrder)
                items.Reverse();
        }

        private int CompareItems(LayoutItem a, LayoutItem b)
        {
            int orderA = a.element != null ? a.element.Order : 0;
            int orderB = b.element != null ? b.element.Order : 0;
            return orderA.CompareTo(orderB);
        }

        private void BuildLines(float availableMain)
        {
            lines.Clear();
            FlexLine current = null;
            bool canWrap = wrap == GPUIFlexWrap.Wrap && availableMain > 0f;

            for (int i = 0; i < items.Count; i++)
            {
                LayoutItem item = items[i];
                float itemMain = item.GetSize(MainAxis);
                float itemCross = item.GetSize(CrossAxis);

                if (current == null)
                {
                    current = GetLine();
                    lines.Add(current);
                }

                float nextMain = current.items.Count == 0 ? itemMain : current.mainSize + mainGap + itemMain;
                if (canWrap && current.items.Count > 0 && nextMain > availableMain)
                {
                    current = GetLine();
                    lines.Add(current);
                }

                current.items.Add(item);
                current.mainSize = current.items.Count == 1 ? itemMain : current.mainSize + mainGap + itemMain;
                current.crossSize = Mathf.Max(current.crossSize, itemCross);
            }
        }

        private FlexLine GetLine()
        {
            return new FlexLine();
        }

        private float GetChildSize(RectTransform child, int axis, GPUIChildSizeMode mode)
        {
            switch (mode)
            {
                case GPUIChildSizeMode.Keep:
                    return child.rect.size[axis];
                case GPUIChildSizeMode.Stretch:
                    return Mathf.Max(LayoutUtility.GetMinSize(child, axis), LayoutUtility.GetPreferredSize(child, axis));
                default:
                    float preferred = LayoutUtility.GetPreferredSize(child, axis);
                    if (preferred <= 0f)
                        preferred = child.rect.size[axis];
                    return Mathf.Max(LayoutUtility.GetMinSize(child, axis), preferred);
            }
        }

        private void ComputeMainStartAndGap(float available, float used, int count, out float start, out float gap)
        {
            float extra = Mathf.Max(0f, available - used);
            gap = mainGap;

            switch (mainAlignment)
            {
                case GPUIMainAlignment.Center:
                    start = GetPaddingStart(MainAxis) + extra * 0.5f;
                    break;
                case GPUIMainAlignment.End:
                    start = GetPaddingStart(MainAxis) + extra;
                    break;
                case GPUIMainAlignment.SpaceBetween:
                    start = GetPaddingStart(MainAxis);
                    if (count > 1)
                        gap = mainGap + extra / (count - 1);
                    break;
                case GPUIMainAlignment.SpaceAround:
                    gap = mainGap + (count > 0 ? extra / count : 0f);
                    start = GetPaddingStart(MainAxis) + gap * 0.5f;
                    break;
                case GPUIMainAlignment.SpaceEvenly:
                    gap = mainGap + (count >= 0 ? extra / (count + 1) : 0f);
                    start = GetPaddingStart(MainAxis) + gap;
                    break;
                default:
                    start = GetPaddingStart(MainAxis);
                    break;
            }
        }

        private void ComputeCrossStartAndGap(float available, float used, out float start, out float gap)
        {
            float extra = Mathf.Max(0f, available - used);
            gap = crossGap;

            switch (lineAlignment)
            {
                case GPUICrossAlignment.Center:
                    start = GetPaddingStart(CrossAxis) + extra * 0.5f;
                    break;
                case GPUICrossAlignment.End:
                    start = GetPaddingStart(CrossAxis) + extra;
                    break;
                case GPUICrossAlignment.Stretch:
                    start = GetPaddingStart(CrossAxis);
                    if (lines.Count > 0)
                    {
                        float add = extra / lines.Count;
                        for (int i = 0; i < lines.Count; i++)
                            lines[i].crossSize += add;
                    }
                    break;
                default:
                    start = GetPaddingStart(CrossAxis);
                    break;
            }
        }

        private float GetCrossOffset(float lineSize, float childSize, GPUICrossAlignment alignment)
        {
            float extra = Mathf.Max(0f, lineSize - childSize);
            switch (alignment)
            {
                case GPUICrossAlignment.Center:
                    return extra * 0.5f;
                case GPUICrossAlignment.End:
                    return extra;
                default:
                    return 0f;
            }
        }

        private float GetUsedCross()
        {
            float result = 0f;
            for (int i = 0; i < lines.Count; i++)
            {
                result += lines[i].crossSize;
                if (i > 0)
                    result += crossGap;
            }
            return result;
        }

        private bool IsMainStretchMode()
        {
            return MainAxis == 0 ? childWidthMode == GPUIChildSizeMode.Stretch : childHeightMode == GPUIChildSizeMode.Stretch;
        }

        private static float GetLineFlexibleSize(FlexLine line, int axis)
        {
            float result = 0f;
            for (int i = 0; i < line.items.Count; i++)
                result += line.items[i].GetFlexibleSize(axis);
            return result;
        }

        private int MainAxis => direction == GPUIFlexDirection.Row ? 0 : 1;
        private int CrossAxis => 1 - MainAxis;
        private float GetInnerSize(int axis) => Mathf.Max(0f, rectTransform.rect.size[axis] - PaddingForAxis(axis));
        private int PaddingForAxis(int axis) => axis == 0 ? padding.horizontal : padding.vertical;
        private int GetPaddingStart(int axis) => axis == 0 ? padding.left : padding.top;

        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();
            SetDirty();
        }

        private void OnDrawGizmosSelected()
        {
            if (!debugLayoutBounds)
                return;

            RectTransform rect = transform as RectTransform;
            if (rect == null)
                return;

            Vector3[] corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            Gizmos.color = new Color(0.2f, 0.75f, 1f, 0.8f);
            for (int i = 0; i < corners.Length; i++)
                Gizmos.DrawLine(corners[i], corners[(i + 1) % corners.Length]);
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            mainGap = Mathf.Max(0f, mainGap);
            crossGap = Mathf.Max(0f, crossGap);
            SetDirty();
        }
#endif

        private struct LayoutItem
        {
            public readonly RectTransform rect;
            public readonly GPUILayoutElement element;
            public readonly float width;
            public readonly float height;
            public readonly GPUICrossAlignment alignSelf;

            public LayoutItem(RectTransform rect, GPUILayoutElement element, float width, float height)
            {
                this.rect = rect;
                this.element = element;
                this.width = width;
                this.height = height;
                alignSelf = element != null ? element.AlignSelf : GPUICrossAlignment.Auto;
            }

            public float GetSize(int axis)
            {
                return axis == 0 ? width : height;
            }

            public float GetFlexibleSize(int axis)
            {
                if (element == null)
                    return 0f;
                return Mathf.Max(0f, axis == 0 ? element.flexibleWidth : element.flexibleHeight);
            }
        }

        private sealed class FlexLine
        {
            public readonly List<LayoutItem> items = new List<LayoutItem>(8);
            public float mainSize;
            public float crossSize;
        }
    }
}
