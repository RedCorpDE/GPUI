using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    [RequireComponent(typeof(CanvasRenderer))]
    [AddComponentMenu("GPUI/Graphics/Shape Rect")]
    public sealed class GPUIShapeRect : MaskableGraphic
    {
        [SerializeField] private Color fillColor = Color.white;
        [SerializeField] private Vector4 cornerRadius;
        [Range(1, 24)]
        [SerializeField] private int cornerSegments = 8;
        [SerializeField] private bool outlineEnabled;
        [Min(0f)]
        [SerializeField] private float outlineThickness = 1f;
        [SerializeField] private GPUIShapeOutlinePlacement outlinePlacement = GPUIShapeOutlinePlacement.Center;
        [SerializeField] private Color outlineColor = Color.black;
        [SerializeField] private bool shadowEnabled;
        [SerializeField] private Vector2 shadowOffset = new Vector2(2f, -2f);
        [Min(0f)]
        [SerializeField] private float shadowSize = 4f;
        [Min(0f)]
        [SerializeField] private float shadowSoftness = 8f;
        [Range(1, 8)]
        [SerializeField] private int shadowSteps = 4;
        [SerializeField] private Color shadowColor = new Color(0f, 0f, 0f, 0.35f);

        private readonly List<Vector2> outerBorder = new List<Vector2>(128);
        private readonly List<Vector2> innerBorder = new List<Vector2>(128);

        public Color FillColor
        {
            get => fillColor;
            set
            {
                fillColor = value;
                SetVerticesDirty();
            }
        }

        public Vector4 CornerRadius
        {
            get => cornerRadius;
            set
            {
                cornerRadius = value;
                SetVerticesDirty();
            }
        }

        public int CornerSegments
        {
            get => cornerSegments;
            set
            {
                cornerSegments = Mathf.Clamp(value, 1, 24);
                SetVerticesDirty();
            }
        }

        public bool OutlineEnabled
        {
            get => outlineEnabled;
            set
            {
                outlineEnabled = value;
                SetVerticesDirty();
            }
        }

        public float OutlineThickness
        {
            get => outlineThickness;
            set
            {
                outlineThickness = Mathf.Max(0f, value);
                SetVerticesDirty();
            }
        }

        public Color OutlineColor
        {
            get => outlineColor;
            set
            {
                outlineColor = value;
                SetVerticesDirty();
            }
        }
        public bool ShadowEnabled => shadowEnabled;
        public Vector2 ShadowOffset => shadowOffset;
        public Color ShadowColor => shadowColor;

        public override Texture mainTexture => material != null && material.mainTexture != null ? material.mainTexture : s_WhiteTexture;

        public void ApplyAppearance(GPUIVisualAppearanceData appearance, GPUIPalette palette)
        {
            fillColor = appearance.Background.Fill.Resolve(palette);

            float radius = Mathf.Max(0f, appearance.Shape.Radius.Resolve(palette));
            cornerRadius = new Vector4(radius, radius, radius, radius);
            cornerSegments = Mathf.Clamp(Mathf.RoundToInt(appearance.Shape.CornerSegments.Resolve(palette)), 1, 24);

            outlineEnabled = appearance.Outline.Enabled;
            if (outlineEnabled)
            {
                outlineThickness = Mathf.Max(0f, appearance.Outline.Thickness.Resolve(palette));
                outlineColor = appearance.Outline.Color.Resolve(palette);
                outlinePlacement = ConvertOutlinePlacement(appearance.Outline.Placement);
            }

            shadowEnabled = appearance.Shadow.Enabled;
            if (shadowEnabled)
            {
                GPUIShadowDefinition shadow = ResolveShadow(appearance.Shadow, palette);
                shadowEnabled = shadow.Enabled;
                shadowColor = shadow.Color;
                shadowOffset = shadow.Offset;
                shadowSize = Mathf.Max(0f, shadow.Size);
                shadowSoftness = Mathf.Max(0f, shadow.Softness);
            }

            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            color = Color.white;

            Rect rect = GetPixelAdjustedRect();
            if (rect.width <= 0f || rect.height <= 0f)
                return;

            Vector4 radius = ClampRadius(rect, cornerRadius);
            int segments = Mathf.Clamp(cornerSegments, 1, 24);

            AddShadow(vh, rect, radius, segments);
            AddFilledRoundedRect(vh, rect, radius, fillColor, segments);

            if (outlineEnabled && outlineThickness > 0f && outlineColor.a > 0f)
                AddRoundedOutline(vh, rect, radius, outlineThickness, outlinePlacement, outlineColor, segments);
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
            SetVerticesDirty();
        }
#endif

        private void AddShadow(VertexHelper vh, Rect rect, Vector4 radius, int segments)
        {
            if (!shadowEnabled || shadowColor.a <= 0f)
                return;

            int steps = Mathf.Max(1, shadowSteps);
            for (int i = 0; i < steps; i++)
            {
                float t = steps == 1 ? 0f : (float)i / (steps - 1);
                float size = shadowSize + t * shadowSoftness;
                Color stepColor = shadowColor;
                stepColor.a *= 1f - t;

                Rect shadowRect = Inflate(rect, size);
                shadowRect.position += shadowOffset;
                AddFilledRoundedRect(vh, shadowRect, ClampRadius(shadowRect, OffsetRadius(radius, size)), stepColor, segments);
            }
        }

        private void AddFilledRoundedRect(VertexHelper vh, Rect rect, Vector4 radius, Color colorValue, int segments)
        {
            GenerateRoundedBorder(rect, radius, segments, outerBorder);
            if (outerBorder.Count < 3)
                return;

            int start = vh.currentVertCount;
            UIVertex vertex = UIVertex.simpleVert;
            vertex.color = colorValue;
            vertex.position = rect.center;
            vh.AddVert(vertex);

            for (int i = 0; i < outerBorder.Count; i++)
            {
                vertex.position = outerBorder[i];
                vh.AddVert(vertex);
            }

            for (int i = 0; i < outerBorder.Count; i++)
                vh.AddTriangle(start, start + 1 + i, start + 1 + ((i + 1) % outerBorder.Count));
        }

        private void AddRoundedOutline(VertexHelper vh, Rect rect, Vector4 radius, float thickness, GPUIShapeOutlinePlacement placement, Color colorValue, int segments)
        {
            float outerOffset = placement == GPUIShapeOutlinePlacement.Outside ? thickness : placement == GPUIShapeOutlinePlacement.Center ? thickness * 0.5f : 0f;
            float innerOffset = placement == GPUIShapeOutlinePlacement.Inside ? thickness : placement == GPUIShapeOutlinePlacement.Center ? thickness * 0.5f : 0f;

            Rect outer = Inflate(rect, outerOffset);
            Rect inner = Inflate(rect, -innerOffset);
            if (outer.width <= 0f || outer.height <= 0f)
                return;

            if (inner.width <= 0f || inner.height <= 0f)
            {
                AddFilledRoundedRect(vh, outer, ClampRadius(outer, OffsetRadius(radius, outerOffset)), colorValue, segments);
                return;
            }

            GenerateRoundedBorder(outer, ClampRadius(outer, OffsetRadius(radius, outerOffset)), segments, outerBorder);
            GenerateRoundedBorder(inner, ClampRadius(inner, OffsetRadius(radius, -innerOffset)), segments, innerBorder);

            int count = Mathf.Min(outerBorder.Count, innerBorder.Count);
            if (count < 3)
                return;

            int start = vh.currentVertCount;
            UIVertex vertex = UIVertex.simpleVert;
            vertex.color = colorValue;

            for (int i = 0; i < count; i++)
            {
                vertex.position = outerBorder[i];
                vh.AddVert(vertex);
            }

            for (int i = 0; i < count; i++)
            {
                vertex.position = innerBorder[i];
                vh.AddVert(vertex);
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
            if (radius <= 0f)
            {
                output.Add(center);
                return;
            }

            float step = (endDeg - startDeg) / Mathf.Max(1, segments);
            for (int i = 0; i <= segments; i++)
            {
                float angle = (startDeg + step * i) * Mathf.Deg2Rad;
                output.Add(center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius);
            }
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

        private static Rect Inflate(Rect rect, float amount)
        {
            rect.xMin -= amount;
            rect.xMax += amount;
            rect.yMin -= amount;
            rect.yMax += amount;
            return rect;
        }

        private static GPUIShapeOutlinePlacement ConvertOutlinePlacement(GPUIOutlinePlacement placement)
        {
            switch (placement)
            {
                case GPUIOutlinePlacement.Inside:
                    return GPUIShapeOutlinePlacement.Inside;
                case GPUIOutlinePlacement.Outside:
                    return GPUIShapeOutlinePlacement.Outside;
                default:
                    return GPUIShapeOutlinePlacement.Center;
            }
        }

        private static GPUIShadowDefinition ResolveShadow(GPUIShadowAppearance appearance, GPUIPalette palette)
        {
            if (GPUIPaletteResolver.TryResolveShadow(palette, appearance.Token, out GPUIShadowDefinition resolved))
                return resolved;

            return appearance.Literal;
        }
    }
}
