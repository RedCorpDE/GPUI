using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    [AddComponentMenu("GPUI/Layout/Layout Group")]
    public sealed class GPUILayoutGroup : LayoutGroup
    {
        [SerializeField] private GPUILayoutMode mode = GPUILayoutMode.Vertical;
        [SerializeField] private GPUILayoutAlignment crossAlignment = GPUILayoutAlignment.Stretch;
        [SerializeField] private Vector2 spacing = new Vector2(8f, 8f);
        [SerializeField] private Vector2 cellSize = new Vector2(100f, 40f);
        [SerializeField] private GPUILayoutPreset preset;
        [SerializeField] private GPUIPalette palette;

        private readonly List<RectTransform> activeChildren = new List<RectTransform>(64);

        public GPUILayoutMode Mode
        {
            get => mode;
            set
            {
                mode = value;
                SetDirty();
            }
        }

        public GPUILayoutAlignment CrossAlignment
        {
            get => crossAlignment;
            set
            {
                crossAlignment = value;
                SetDirty();
            }
        }

        public Vector2 Spacing
        {
            get => spacing;
            set
            {
                spacing = value;
                SetDirty();
            }
        }

        public Vector2 CellSize
        {
            get => cellSize;
            set
            {
                cellSize = value;
                SetDirty();
            }
        }

        public GPUILayoutPreset Preset
        {
            get => preset;
            set => preset = value;
        }

        public GPUIPalette Palette
        {
            get => palette;
            set => palette = value;
        }

        public void ApplyPreset()
        {
            ApplyPreset(preset, palette);
        }

        public void ApplyPreset(GPUILayoutPreset layoutPreset, GPUIPalette paletteOverride = null)
        {
            preset = layoutPreset;
            if (paletteOverride != null)
                palette = paletteOverride;

            if (layoutPreset == null)
                return;

            layoutPreset.ApplyTo(this, paletteOverride != null ? paletteOverride : palette);
            SetDirty();
        }

        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();
            CacheChildren();
            float width = padding.horizontal;
            if (mode == GPUILayoutMode.Horizontal)
                width += SumPreferred(0) + Mathf.Max(0, activeChildren.Count - 1) * spacing.x;
            else if (mode == GPUILayoutMode.Grid)
                width += cellSize.x;
            else
                width += MaxPreferred(0);

            SetLayoutInputForAxis(width, width, -1f, 0);
        }

        public override void CalculateLayoutInputVertical()
        {
            CacheChildren();
            float height = padding.vertical;
            if (mode == GPUILayoutMode.Vertical)
                height += SumPreferred(1) + Mathf.Max(0, activeChildren.Count - 1) * spacing.y;
            else if (mode == GPUILayoutMode.Grid)
                height += cellSize.y;
            else
                height += MaxPreferred(1);

            SetLayoutInputForAxis(height, height, -1f, 1);
        }

        public override void SetLayoutHorizontal()
        {
            LayoutChildren();
        }

        public override void SetLayoutVertical()
        {
            LayoutChildren();
        }

        private void LayoutChildren()
        {
            CacheChildren();
            switch (mode)
            {
                case GPUILayoutMode.Horizontal:
                    LayoutLinear(true);
                    break;
                case GPUILayoutMode.Grid:
                    LayoutGrid();
                    break;
                case GPUILayoutMode.HorizontalWrap:
                    LayoutWrap(true);
                    break;
                case GPUILayoutMode.VerticalWrap:
                    LayoutWrap(false);
                    break;
                default:
                    LayoutLinear(false);
                    break;
            }
        }

        private void LayoutLinear(bool horizontal)
        {
            float cursor = horizontal ? padding.left : padding.top;
            float crossStart = horizontal ? padding.top : padding.left;
            float crossAvailable = horizontal ? rectTransform.rect.height - padding.vertical : rectTransform.rect.width - padding.horizontal;

            for (int i = 0; i < activeChildren.Count; i++)
            {
                RectTransform child = activeChildren[i];
                Vector2 size = PreferredSize(child);
                float main = horizontal ? size.x : size.y;
                float cross = CrossSize(size, crossAvailable, horizontal);
                float crossPosition = CrossPosition(crossStart, crossAvailable, cross);

                if (horizontal)
                    SetChild(child, cursor, crossPosition, main, cross);
                else
                    SetChild(child, crossPosition, cursor, cross, main);

                cursor += main + (horizontal ? spacing.x : spacing.y);
            }
        }

        private void LayoutGrid()
        {
            float width = rectTransform.rect.width - padding.horizontal;
            int columns = Mathf.Max(1, Mathf.FloorToInt((width + spacing.x) / Mathf.Max(1f, cellSize.x + spacing.x)));

            for (int i = 0; i < activeChildren.Count; i++)
            {
                int row = i / columns;
                int column = i % columns;
                float x = padding.left + column * (cellSize.x + spacing.x);
                float y = padding.top + row * (cellSize.y + spacing.y);
                SetChild(activeChildren[i], x, y, cellSize.x, cellSize.y);
            }
        }

        private void LayoutWrap(bool horizontal)
        {
            float mainLimit = horizontal ? rectTransform.rect.width - padding.horizontal : rectTransform.rect.height - padding.vertical;
            float mainCursor = horizontal ? padding.left : padding.top;
            float crossCursor = horizontal ? padding.top : padding.left;
            float lineCross = 0f;

            for (int i = 0; i < activeChildren.Count; i++)
            {
                RectTransform child = activeChildren[i];
                Vector2 size = PreferredSize(child);
                float main = horizontal ? size.x : size.y;
                float cross = horizontal ? size.y : size.x;

                float localMain = mainCursor - (horizontal ? padding.left : padding.top);
                if (localMain > 0f && localMain + main > mainLimit)
                {
                    mainCursor = horizontal ? padding.left : padding.top;
                    crossCursor += lineCross + (horizontal ? spacing.y : spacing.x);
                    lineCross = 0f;
                }

                if (horizontal)
                    SetChild(child, mainCursor, crossCursor, main, cross);
                else
                    SetChild(child, crossCursor, mainCursor, cross, main);

                mainCursor += main + (horizontal ? spacing.x : spacing.y);
                lineCross = Mathf.Max(lineCross, cross);
            }
        }

        private void CacheChildren()
        {
            activeChildren.Clear();
            for (int i = 0; i < rectChildren.Count; i++)
            {
                RectTransform child = rectChildren[i];
                GPUILayoutItem item = child.GetComponent<GPUILayoutItem>();
                if (item != null && item.IgnoreLayout)
                    continue;

                activeChildren.Add(child);
            }
        }

        private void SetChild(RectTransform child, float x, float y, float width, float height)
        {
            SetChildAlongAxis(child, 0, x, width);
            SetChildAlongAxis(child, 1, y, height);
        }

        private static Vector2 PreferredSize(RectTransform child)
        {
            GPUILayoutItem item = child.GetComponent<GPUILayoutItem>();
            if (item != null)
                return Vector2.Max(item.MinimumSize, item.PreferredSize);

            return new Vector2(
                Mathf.Max(0f, LayoutUtility.GetPreferredWidth(child)),
                Mathf.Max(0f, LayoutUtility.GetPreferredHeight(child)));
        }

        private float SumPreferred(int axis)
        {
            float total = 0f;
            for (int i = 0; i < activeChildren.Count; i++)
                total += axis == 0 ? PreferredSize(activeChildren[i]).x : PreferredSize(activeChildren[i]).y;
            return total;
        }

        private float MaxPreferred(int axis)
        {
            float max = 0f;
            for (int i = 0; i < activeChildren.Count; i++)
                max = Mathf.Max(max, axis == 0 ? PreferredSize(activeChildren[i]).x : PreferredSize(activeChildren[i]).y);
            return max;
        }

        private float CrossSize(Vector2 preferred, float available, bool horizontal)
        {
            if (crossAlignment == GPUILayoutAlignment.Stretch)
                return Mathf.Max(0f, available);

            return horizontal ? preferred.y : preferred.x;
        }

        private float CrossPosition(float start, float available, float size)
        {
            switch (crossAlignment)
            {
                case GPUILayoutAlignment.Center:
                    return start + (available - size) * 0.5f;
                case GPUILayoutAlignment.End:
                    return start + available - size;
                default:
                    return start;
            }
        }
    }
}
