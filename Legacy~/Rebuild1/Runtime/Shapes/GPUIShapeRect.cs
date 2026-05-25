using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    [RequireComponent(typeof(CanvasRenderer))]
    [AddComponentMenu("GPUI/Shapes/Shape Rect")]
    public sealed class GPUIShapeRect : MaskableGraphic
    {
        [SerializeField] private GPUIShapeStyle style;
        [SerializeField] private GPUIState state = GPUIState.Normal;
        [SerializeField] private Color fillColor = Color.white;
        [SerializeField] private Vector4 cornerRadius;
        [Range(1, 24)]
        [SerializeField] private int cornerSegments = 8;
        [SerializeField] private bool useOutline;
        [Min(0f)]
        [SerializeField] private float outlineThickness = 2f;
        [SerializeField] private GPUIBorderPlacement outlinePlacement = GPUIBorderPlacement.Center;
        [SerializeField] private Color outlineColor = Color.black;
        [SerializeField] private bool useShadow;
        [SerializeField] private Vector2 shadowOffset = new Vector2(2f, -2f);
        [Min(0f)]
        [SerializeField] private float shadowSize = 4f;
        [Min(0f)]
        [SerializeField] private float shadowSoftness = 8f;
        [Range(1, 8)]
        [SerializeField] private int shadowSteps = 4;
        [SerializeField] private Color shadowColor = new Color(0f, 0f, 0f, 0.5f);

        private readonly List<Vector2> borderA = new List<Vector2>(128);
        private readonly List<Vector2> borderB = new List<Vector2>(128);

        public GPUIShapeStyle Style
        {
            get => style;
            set
            {
                style = value;
                ApplyStyle();
            }
        }

        public GPUIState State
        {
            get => state;
            set
            {
                state = value;
                ApplyStyle();
            }
        }

        public Color FillColor
        {
            get => fillColor;
            set { fillColor = value; SetVerticesDirty(); }
        }

        public override Texture mainTexture => material != null && material.mainTexture != null ? material.mainTexture : s_WhiteTexture;

        public void ApplyStyle(GPUIShapeStyle shapeStyle, GPUIState visualState = GPUIState.Normal)
        {
            style = shapeStyle;
            state = visualState;
            ApplyStyle();
        }

        public void ApplyStyle()
        {
            if (style == null)
            {
                SetVerticesDirty();
                return;
            }

            fillColor = style.GetFillColor(state);
            cornerRadius = style.cornerRadius;
            cornerSegments = Mathf.Clamp(style.cornerSegments, 1, 24);

            useOutline = style.border != null && style.border.thickness > 0f;
            if (style.border != null)
            {
                outlineThickness = style.border.thickness;
                outlinePlacement = style.border.placement;
                outlineColor = style.border.GetColor(state);
            }

            useShadow = style.shadow != null && style.shadow.color.a > 0f;
            if (style.shadow != null)
            {
                shadowOffset = style.shadow.offset;
                shadowSize = style.shadow.size;
                shadowSoftness = style.shadow.softness;
                shadowSteps = style.shadow.steps;
                shadowColor = style.shadow.color;
            }

            color = Color.white;
            SetVerticesDirty();
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            cornerSegments = Mathf.Clamp(cornerSegments, 1, 24);
            outlineThickness = Mathf.Max(0f, outlineThickness);
            shadowSize = Mathf.Max(0f, shadowSize);
            shadowSoftness = Mathf.Max(0f, shadowSoftness);
            shadowSteps = Mathf.Clamp(shadowSteps, 1, 8);
            color = Color.white;
            if (style != null)
                ApplyStyle();
            else
                SetVerticesDirty();
        }
#endif

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            color = Color.white;

            Rect rect = GetPixelAdjustedRect();
            if (rect.width <= 0f || rect.height <= 0f)
                return;

            Vector4 radius = ClampRadius(rect, cornerRadius);
            int segments = Mathf.Clamp(cornerSegments, 1, 24);

            if (useShadow && shadowColor.a > 0f)
            {
                int steps = Mathf.Max(1, shadowSteps);
                for (int i = 0; i < steps; i++)
                {
                    float t = steps == 1 ? 0f : (float)i / (steps - 1);
                    float size = shadowSize + t * shadowSoftness;
                    Color c = shadowColor;
                    c.a *= 1f - t;

                    Rect shadowRect = Inflate(rect, size);
                    shadowRect.position += shadowOffset;
                    AddFilledRoundedRect(vh, shadowRect, ClampRadius(shadowRect, OffsetRadius(radius, size)), c, segments);
                }
            }

            AddFilledRoundedRect(vh, rect, radius, fillColor, segments);

            if (useOutline && outlineThickness > 0f && outlineColor.a > 0f)
                AddRoundedOutline(vh, rect, radius, outlineThickness, outlinePlacement, outlineColor, segments);
        }

        private static Vector4 ClampRadius(Rect rect, Vector4 radius)
        {
            float max = Mathf.Max(0f, Mathf.Min(rect.width, rect.height) * 0.5f);
            radius.x = Mathf.Clamp(radius.x, 0f, max);
            radius.y = Mathf.Clamp(radius.y, 0f, max);
            radius.z = Mathf.Clamp(radius.z, 0f, max);
            radius.w = Mathf.Clamp(radius.w, 0f, max);
            return radius;
        }

        private static Vector4 OffsetRadius(Vector4 radius, float amount)
        {
            return new Vector4(
                radius.x <= 0f ? 0f : Mathf.Max(0f, radius.x + amount),
                radius.y <= 0f ? 0f : Mathf.Max(0f, radius.y + amount),
                radius.z <= 0f ? 0f : Mathf.Max(0f, radius.z + amount),
                radius.w <= 0f ? 0f : Mathf.Max(0f, radius.w + amount));
        }

        private void AddFilledRoundedRect(VertexHelper vh, Rect rect, Vector4 radius, Color c, int segments)
        {
            GenerateRoundedBorder(rect, radius, segments, borderA);
            if (borderA.Count < 3)
                return;

            int start = vh.currentVertCount;
            UIVertex v = UIVertex.simpleVert;
            v.color = c;
            v.position = rect.center;
            vh.AddVert(v);

            for (int i = 0; i < borderA.Count; i++)
            {
                v.position = borderA[i];
                vh.AddVert(v);
            }

            for (int i = 0; i < borderA.Count; i++)
                vh.AddTriangle(start, start + 1 + i, start + 1 + ((i + 1) % borderA.Count));
        }

        private void AddRoundedOutline(VertexHelper vh, Rect rect, Vector4 radius, float thickness, GPUIBorderPlacement placement, Color c, int segments)
        {
            float outerOffset = placement == GPUIBorderPlacement.Outside ? thickness : placement == GPUIBorderPlacement.Center ? thickness * 0.5f : 0f;
            float innerOffset = placement == GPUIBorderPlacement.Inside ? thickness : placement == GPUIBorderPlacement.Center ? thickness * 0.5f : 0f;

            Rect outer = Inflate(rect, outerOffset);
            Rect inner = Inflate(rect, -innerOffset);
            if (outer.width <= 0f || outer.height <= 0f)
                return;

            if (inner.width <= 0f || inner.height <= 0f)
            {
                AddFilledRoundedRect(vh, outer, ClampRadius(outer, OffsetRadius(radius, outerOffset)), c, segments);
                return;
            }

            GenerateRoundedBorder(outer, ClampRadius(outer, OffsetRadius(radius, outerOffset)), segments, borderA);
            GenerateRoundedBorder(inner, ClampRadius(inner, OffsetRadius(radius, -innerOffset)), segments, borderB);

            int count = Mathf.Min(borderA.Count, borderB.Count);
            if (count < 3)
                return;

            int start = vh.currentVertCount;
            UIVertex v = UIVertex.simpleVert;
            v.color = c;

            for (int i = 0; i < count; i++)
            {
                v.position = borderA[i];
                vh.AddVert(v);
            }

            for (int i = 0; i < count; i++)
            {
                v.position = borderB[i];
                vh.AddVert(v);
            }

            for (int i = 0; i < count; i++)
            {
                int next = (i + 1) % count;
                int outer0 = start + i;
                int outer1 = start + next;
                int inner0 = start + count + i;
                int inner1 = start + count + next;
                vh.AddTriangle(outer0, outer1, inner0);
                vh.AddTriangle(outer1, inner1, inner0);
            }
        }

        private static void GenerateRoundedBorder(Rect rect, Vector4 radius, int segments, List<Vector2> output)
        {
            output.Clear();
            if (rect.width <= 0f || rect.height <= 0f)
                return;

            float left = rect.xMin;
            float right = rect.xMax;
            float bottom = rect.yMin;
            float top = rect.yMax;

            AddArc(output, new Vector2(left + radius.x, top - radius.x), radius.x, 180f, 90f, segments);
            AddArc(output, new Vector2(right - radius.y, top - radius.y), radius.y, 90f, 0f, segments);
            AddArc(output, new Vector2(right - radius.z, bottom + radius.z), radius.z, 0f, -90f, segments);
            AddArc(output, new Vector2(left + radius.w, bottom + radius.w), radius.w, -90f, -180f, segments);
        }

        private static void AddArc(List<Vector2> output, Vector2 center, float radius, float startDeg, float endDeg, int segments)
        {
            float step = (endDeg - startDeg) / Mathf.Max(1, segments);
            for (int i = 0; i <= segments; i++)
            {
                float angle = (startDeg + step * i) * Mathf.Deg2Rad;
                output.Add(center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius);
            }
        }

        private static Rect Inflate(Rect rect, float amount)
        {
            rect.xMin -= amount;
            rect.xMax += amount;
            rect.yMin -= amount;
            rect.yMax += amount;
            return rect;
        }
    }
}
