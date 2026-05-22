using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace GPUI
{
    /// <summary>
    /// Circular sector / donut-slice shape for UGUI.
    /// - Sector defined by start angle + arc angle (0-360)
    /// - Inner radius 0 => full pie slice, >0 => donut
    /// - Optional outline stroke (outer arc + optional inner arc + radial edges)
    /// - Optional soft shadow
    ///
    /// Drop this onto a GameObject in place of an Image.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public class UiShapeSector : MaskableGraphic
    {
        public enum OutlinePosition
        {
            Inside,
            Center,
            Outside
        }

        [Header("Sector")]
        [TabGroup("Settings", "Shape", SdfIconType.PieChart)]
        [Tooltip("Fill color of the sector (independent from outline and shadow).")]
        [SerializeField]
        private Color fillColor = Color.white;

        [TabGroup("Settings", "Shape", SdfIconType.PieChart)]
        [Tooltip("Start angle of the sector in degrees (0 = +X axis, CCW).")]
        [SerializeField]
        [PropertyRange(0f, 360f)]
        private float startAngle = 0f;

        [TabGroup("Settings", "Shape", SdfIconType.PieChart)]
        [Tooltip("Arc angle in degrees (0-360). Useful for timers/value displays.")]
        [SerializeField]
        [PropertyRange(0f, 360f)]
        private float arcAngle = 360f;

        [TabGroup("Settings", "Shape", SdfIconType.PieChart)]
        [Tooltip("Outer radius as a fraction of half the shortest rect side (0-1).")]
        [SerializeField]
        [Range(0f, 1f)]
        private float outerRadius = 1f;

        [TabGroup("Settings", "Shape", SdfIconType.PieChart)]
        [Tooltip("Inner radius as a fraction of the outer radius (0 = full pie, 0.8 = ring).")]
        [SerializeField]
        [Range(0f, 1f)]
        private float innerRadius = 0f;

        [TabGroup("Settings", "Shape", SdfIconType.PieChart)]
        [Tooltip("Segments used to approximate the arc.")]
        [SerializeField]
        [Range(3, 128)]
        private int segments = 32;

        [TabGroup("Settings", "Outline", SdfIconType.BorderOuter)]
        [SerializeField]
        private bool useOutline = false;

        [TabGroup("Settings", "Outline", SdfIconType.BorderOuter)]
        [Tooltip("Outline thickness in pixels around the sector.")]
        [Min(0f)]
        [SerializeField]
        private float outlineThickness = 2f;

        [TabGroup("Settings", "Outline", SdfIconType.BorderOuter)]
        [Tooltip("Where the outline is placed relative to the sector boundary.")]
        [SerializeField]
        private OutlinePosition outlinePosition = OutlinePosition.Center;

        [TabGroup("Settings", "Outline", SdfIconType.BorderOuter)]
        [SerializeField]
        private Color outlineColor = Color.black;

        [TabGroup("Settings", "Shadow", SdfIconType.Subtract)]
        [SerializeField]
        private bool useShadow = false;

        [TabGroup("Settings", "Shadow")]
        [Tooltip("Base shadow offset in local pixels.")]
        [SerializeField]
        private Vector2 shadowOffset = new Vector2(2f, -2f);

        [TabGroup("Settings", "Shadow")]
        [Tooltip("Base expansion of the shadow in pixels (like a big solid drop shadow).")]
        [Min(0f)]
        [SerializeField]
        private float shadowSize = 4f;

        [TabGroup("Settings", "Shadow")]
        [Tooltip("Extra soft fade distance in pixels. 0 = hard edge, higher = softer shadow.")]
        [Min(0f)]
        [SerializeField]
        private float shadowSoftness = 8f;

        [TabGroup("Settings", "Shadow")]
        [Tooltip("How many soft steps to draw. More = smoother but more vertices.")]
        [Range(1, 8)]
        [SerializeField]
        private int shadowSteps = 4;

        [TabGroup("Settings", "Shadow")]
        [SerializeField]
        private Color shadowColor = new Color(0f, 0f, 0f, 0.5f);

        #region Public API

        public Color FillColor
        {
            get => fillColor;
            set { fillColor = value; SetVerticesDirty(); }
        }

        public float StartAngle
        {
            get => startAngle;
            set { startAngle = Mathf.Repeat(value, 360f); SetVerticesDirty(); }
        }

        public float ArcAngle
        {
            get => arcAngle;
            set { arcAngle = Mathf.Clamp(value, 0f, 360f); SetVerticesDirty(); }
        }

        public float OuterRadius
        {
            get => outerRadius;
            set { outerRadius = Mathf.Clamp01(value); SetVerticesDirty(); }
        }

        public float InnerRadius
        {
            get => innerRadius;
            set { innerRadius = Mathf.Clamp01(value); SetVerticesDirty(); }
        }

        public int Segments
        {
            get => segments;
            set { segments = Mathf.Clamp(value, 3, 128); SetVerticesDirty(); }
        }

        public bool UseOutline
        {
            get => useOutline;
            set { useOutline = value; SetVerticesDirty(); }
        }

        public float OutlineThickness
        {
            get => outlineThickness;
            set { outlineThickness = Mathf.Max(0f, value); SetVerticesDirty(); }
        }

        public OutlinePosition OutlinePlacement
        {
            get => outlinePosition;
            set { outlinePosition = value; SetVerticesDirty(); }
        }

        public Color OutlineColor
        {
            get => outlineColor;
            set { outlineColor = value; SetVerticesDirty(); }
        }

        public bool UseShadow
        {
            get => useShadow;
            set { useShadow = value; SetVerticesDirty(); }
        }

        public Vector2 ShadowOffset
        {
            get => shadowOffset;
            set { shadowOffset = value; SetVerticesDirty(); }
        }

        public float ShadowSize
        {
            get => shadowSize;
            set { shadowSize = Mathf.Max(0f, value); SetVerticesDirty(); }
        }

        public float ShadowSoftness
        {
            get => shadowSoftness;
            set { shadowSoftness = Mathf.Max(0f, value); SetVerticesDirty(); }
        }

        public int ShadowSteps
        {
            get => shadowSteps;
            set { shadowSteps = Mathf.Clamp(value, 1, 8); SetVerticesDirty(); }
        }

        public Color ShadowCol
        {
            get => shadowColor;
            set { shadowColor = value; SetVerticesDirty(); }
        }

        #endregion

        #region Unity Overrides

        public override Texture mainTexture
        {
            get
            {
                if (material != null && material.mainTexture != null)
                    return material.mainTexture;

                return s_WhiteTexture;
            }
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            segments = Mathf.Clamp(segments, 3, 128);
            outlineThickness = Mathf.Max(0f, outlineThickness);
            shadowSize = Mathf.Max(0f, shadowSize);
            shadowSoftness = Mathf.Max(0f, shadowSoftness);
            shadowSteps = Mathf.Clamp(shadowSteps, 1, 8);
            outerRadius = Mathf.Clamp01(outerRadius);
            innerRadius = Mathf.Clamp01(innerRadius);
            arcAngle = Mathf.Clamp(arcAngle, 0f, 360f);
            startAngle = Mathf.Repeat(startAngle, 360f);

            if (color != Color.white)
                color = Color.white;

            SetVerticesDirty();
        }
#endif

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();

            if (arcAngle <= 0f || outerRadius <= 0f || segments < 3)
                return;

            if (color != Color.white)
                color = Color.white;

            Rect rect = GetPixelAdjustedRect();
            if (rect.width <= 0f || rect.height <= 0f)
                return;

            Vector2 center = rect.center;
            float halfMin = Mathf.Min(rect.width, rect.height) * 0.5f;

            float outerR = halfMin * outerRadius;
            float innerR = Mathf.Clamp01(innerRadius) * outerR;

            int segCount = Mathf.Clamp(segments, 3, 128);

            // SHADOW (behind)
            if (useShadow && shadowColor.a > 0f)
            {
                int steps = Mathf.Max(1, shadowSteps);

                for (int i = 0; i < steps; i++)
                {
                    float t = (steps == 1) ? 0f : (float)i / (steps - 1);
                    float extra = shadowSize + t * shadowSoftness;

                    float alphaFactor = 1f - t;
                    Color col = new Color(shadowColor.r, shadowColor.g, shadowColor.b, shadowColor.a * alphaFactor);

                    float outerShadowR = outerR + extra;
                    float innerShadowR = Mathf.Max(0f, innerR - extra * 0.5f);

                    Vector2 shadowCenter = center + shadowOffset;

                    AddFilledSector(vh, shadowCenter, innerShadowR, outerShadowR, startAngle, arcAngle, col, segCount);
                }
            }

            // FILL
            AddFilledSector(vh, center, innerR, outerR, startAngle, arcAngle, fillColor, segCount);

            // OUTLINE (stroke around the boundary, not a “fat sector”)
            if (useOutline && outlineThickness > 0f && outlineColor.a > 0f)
            {
                AddSectorStrokeOutline(vh, center, innerR, outerR, startAngle, arcAngle, outlineThickness, outlinePosition, outlineColor, segCount);
            }
        }

        #endregion

        #region Geometry Helpers

        private static void AddFilledSector(
            VertexHelper vh,
            Vector2 center,
            float innerR,
            float outerR,
            float startDeg,
            float arcDeg,
            Color col,
            int segments)
        {
            if (arcDeg <= 0f || outerR <= 0f)
                return;

            Color32 c32 = col;

            float endDeg = startDeg + arcDeg;
            float startRad = startDeg * Mathf.Deg2Rad;
            float endRad = endDeg * Mathf.Deg2Rad;

            int segCount = Mathf.Max(1, segments);
            float step = (endRad - startRad) / segCount;

            UIVertex v = UIVertex.simpleVert;
            v.color = c32;

            bool hasInner = innerR > 0f;

            if (!hasInner)
            {
                int startIndex = vh.currentVertCount;

                // Fan from center
                v.position = center;
                vh.AddVert(v);

                for (int i = 0; i <= segCount; i++)
                {
                    float ang = startRad + step * i;
                    Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                    v.position = center + dir * outerR;
                    vh.AddVert(v);
                }

                for (int i = 0; i < segCount; i++)
                {
                    int i0 = startIndex;          // center
                    int i1 = startIndex + 1 + i;
                    int i2 = startIndex + 1 + i + 1;
                    vh.AddTriangle(i0, i1, i2);
                }
            }
            else
            {
                // Donut sector band between inner and outer radius
                int outerStart = vh.currentVertCount;

                for (int i = 0; i <= segCount; i++)
                {
                    float ang = startRad + step * i;
                    Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                    v.position = center + dir * outerR;
                    vh.AddVert(v);
                }

                int innerStart = vh.currentVertCount;

                for (int i = 0; i <= segCount; i++)
                {
                    float ang = startRad + step * i;
                    Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                    v.position = center + dir * innerR;
                    vh.AddVert(v);
                }

                for (int i = 0; i < segCount; i++)
                {
                    int o0 = outerStart + i;
                    int o1 = outerStart + i + 1;
                    int i0 = innerStart + i;
                    int i1 = innerStart + i + 1;

                    vh.AddTriangle(o0, o1, i0);
                    vh.AddTriangle(o1, i1, i0);
                }
            }
        }

        private static void AddSectorStrokeOutline(
            VertexHelper vh,
            Vector2 center,
            float innerR,
            float outerR,
            float startDeg,
            float arcDeg,
            float thickness,
            OutlinePosition position,
            Color col,
            int segments)
        {
            if (arcDeg <= 0f || outerR <= 0f || thickness <= 0f)
                return;

            Color32 c32 = col;

            bool isFullCircle = arcDeg >= 359.999f;

            float startRad = startDeg * Mathf.Deg2Rad;
            float endRad = isFullCircle
                ? (startRad + Mathf.PI * 2f)
                : ((startDeg + arcDeg) * Mathf.Deg2Rad);

            int segCount = Mathf.Max(1, segments);

            // --- Outer boundary stroke (always exists) ---
            ComputeOuterBoundaryStrokeRadii(outerR, thickness, position, out float outerStrokeInner, out float outerStrokeOuter);
            AddArcBand(vh, center, outerStrokeInner, outerStrokeOuter, startRad, endRad, c32, segCount, isFullCircle);

            // --- Inner boundary stroke (only if donut) ---
            if (innerR > 0f)
            {
                ComputeInnerBoundaryStrokeRadii(innerR, thickness, position, out float innerStrokeInner, out float innerStrokeOuter);

                // If the stroke reaches/passes the center, it just becomes a filled inner-ish band; still valid.
                AddArcBand(vh, center, innerStrokeInner, innerStrokeOuter, startRad, endRad, c32, segCount, isFullCircle);
            }

            // --- Radial edges (only if not full circle, and arc is not tiny) ---
            if (!isFullCircle && arcDeg > 0.0001f)
            {
                float endEdgeRad = endRad;

                // Start edge: inside is to the LEFT of the ray (CCW side)
                AddRadialStroke(vh, center, innerR, outerR, startRad, thickness, position, insideIsLeft: true, c32);

                // End edge: inside is to the RIGHT of the ray (CW side)
                AddRadialStroke(vh, center, innerR, outerR, endEdgeRad, thickness, position, insideIsLeft: false, c32);
            }
        }

        private static void ComputeOuterBoundaryStrokeRadii(float outerR, float thickness, OutlinePosition pos, out float rInner, out float rOuter)
        {
            float t = Mathf.Max(0f, thickness);

            switch (pos)
            {
                case OutlinePosition.Inside:
                    rOuter = outerR;
                    rInner = Mathf.Max(0f, outerR - t);
                    break;

                case OutlinePosition.Outside:
                    rInner = outerR;
                    rOuter = outerR + t;
                    break;

                default: // Center
                    rInner = Mathf.Max(0f, outerR - t * 0.5f);
                    rOuter = outerR + t * 0.5f;
                    break;
            }

            if (rOuter < rInner) (rInner, rOuter) = (rOuter, rInner);
        }

        private static void ComputeInnerBoundaryStrokeRadii(float innerR, float thickness, OutlinePosition pos, out float rInner, out float rOuter)
        {
            // Inner boundary normal points towards the CENTER (into the hole).
            // For "Inside" we want the stroke on the fill side (away from center): [innerR, innerR + t]
            // For "Outside" we want it into the hole: [innerR - t, innerR]
            float t = Mathf.Max(0f, thickness);

            switch (pos)
            {
                case OutlinePosition.Inside:
                    rInner = innerR;
                    rOuter = innerR + t;
                    break;

                case OutlinePosition.Outside:
                    rInner = Mathf.Max(0f, innerR - t);
                    rOuter = innerR;
                    break;

                default: // Center
                    rInner = Mathf.Max(0f, innerR - t * 0.5f);
                    rOuter = innerR + t * 0.5f;
                    break;
            }

            if (rOuter < rInner) (rInner, rOuter) = (rOuter, rInner);
        }

        /// <summary>
        /// Draws a band between radii rInner..rOuter along an arc.
        /// This is used for the outer/inner arc strokes.
        /// </summary>
        private static void AddArcBand(
            VertexHelper vh,
            Vector2 center,
            float rInner,
            float rOuter,
            float startRad,
            float endRad,
            Color32 col,
            int segments,
            bool wrapFullCircle)
        {
            rInner = Mathf.Max(0f, rInner);
            rOuter = Mathf.Max(0f, rOuter);

            if (rOuter <= 0f || rOuter <= rInner)
                return;

            int segCount = Mathf.Max(1, segments);

            float total = endRad - startRad;
            if (wrapFullCircle)
                total = Mathf.PI * 2f;

            float step = total / segCount;

            UIVertex v = UIVertex.simpleVert;
            v.color = col;

            int outerStart = vh.currentVertCount;

            // Outer arc
            for (int i = 0; i <= segCount; i++)
            {
                float ang = startRad + step * i;
                Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                v.position = center + dir * rOuter;
                vh.AddVert(v);
            }

            int innerStart = vh.currentVertCount;

            // Inner arc
            for (int i = 0; i <= segCount; i++)
            {
                float ang = startRad + step * i;
                Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                v.position = center + dir * rInner;
                vh.AddVert(v);
            }

            for (int i = 0; i < segCount; i++)
            {
                int o0 = outerStart + i;
                int o1 = outerStart + i + 1;
                int i0 = innerStart + i;
                int i1 = innerStart + i + 1;

                vh.AddTriangle(o0, o1, i0);
                vh.AddTriangle(o1, i1, i0);
            }
        }

        /// <summary>
        /// Draws a stroke along a radial edge of the sector (a rectangle oriented along the ray).
        /// insideIsLeft:
        /// - true for start edge (sector interior is CCW/left of the ray)
        /// - false for end edge   (sector interior is CW/right of the ray)
        /// </summary>
        private static void AddRadialStroke(
            VertexHelper vh,
            Vector2 center,
            float innerR,
            float outerR,
            float angleRad,
            float thickness,
            OutlinePosition position,
            bool insideIsLeft,
            Color32 col)
        {
            float t = Mathf.Max(0f, thickness);
            if (t <= 0f)
                return;

            float r0 = Mathf.Max(0f, innerR);
            float r1 = Mathf.Max(r0, outerR);

            Vector2 d = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad)); // along ray (unit)
            Vector2 perpL = new Vector2(-d.y, d.x); // left of ray (unit)

            Vector2 insideDir = insideIsLeft ? perpL : -perpL;

            float half = t * 0.5f;
            float centerShift =
                position == OutlinePosition.Inside ? +half :
                position == OutlinePosition.Outside ? -half :
                0f;

            Vector2 offset = insideDir * centerShift;

            Vector2 p0 = center + d * r0;
            Vector2 p1 = center + d * r1;

            // Build quad around the shifted center line
            Vector2 n = insideDir; // unit
            Vector2 a = p0 + offset + n * half;
            Vector2 b = p1 + offset + n * half;
            Vector2 c = p1 + offset - n * half;
            Vector2 d0 = p0 + offset - n * half;

            int start = vh.currentVertCount;
            UIVertex v = UIVertex.simpleVert;
            v.color = col;

            v.position = a; vh.AddVert(v);
            v.position = b; vh.AddVert(v);
            v.position = c; vh.AddVert(v);
            v.position = d0; vh.AddVert(v);

            vh.AddTriangle(start + 0, start + 1, start + 2);
            vh.AddTriangle(start + 2, start + 3, start + 0);
        }

        #endregion
    }
}