using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace GPUI
{
    /// <summary>
    /// Lightweight vector 2D line shape for UGUI.
    /// - Thick polyline (open or closed)
    /// - Optional rounded corners at joints (visual only, does not move the points)
    /// - Optional rounded end-caps (open lines only)
    /// - Optional outline (by drawing a wider line behind the fill), with Inside/Center/Outside placement
    /// - Optional soft shadow (offset + size + softness)
    ///
    /// Drop this onto a GameObject in place of an Image, and
    /// edit the points list in local RectTransform space.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public class UiShapeLine : MaskableGraphic
    {
        public enum OutlinePosition
        {
            Inside,
            Center,
            Outside
        }

        [Header("Line")]
        [TabGroup("Settings", "Shape", SdfIconType.Activity)]
        [Tooltip("Local-space points of the line (in RectTransform space).")]
        [SerializeField]
        [ListDrawerSettings(DraggableItems = true, Expanded = true)]
        private List<Vector2> points = new()
        {
            new Vector2(-50f, 0f),
            new Vector2( 50f, 0f)
        };

        [TabGroup("Settings", "Shape", SdfIconType.Activity)]
        [Tooltip("Thickness of the line in pixels.")]
        [Min(0.1f)]
        [SerializeField]
        private float thickness = 4f;

        [TabGroup("Settings", "Shape", SdfIconType.Activity)]
        [Tooltip("If true, connects last point back to first.")]
        [SerializeField]
        private bool closed = false;

        [TabGroup("Settings", "Shape", SdfIconType.BoundingBoxCircles)]
        [Tooltip("Round the line corners at joints (visual only, does not move the points).")]
        [SerializeField]
        private bool useRoundedCorners = true;

        [TabGroup("Settings", "Shape", SdfIconType.BoundingBoxCircles)]
        [Tooltip("Round the line start/end caps (open lines only).")]
        [SerializeField]
        private bool useRoundedCaps = true;

        [TabGroup("Settings", "Shape", SdfIconType.BoundingBoxCircles)]
        [Tooltip("Segments used to approximate each rounded corner/cap.")]
        [Range(2, 24)]
        [SerializeField]
        private int cornerSegments = 8;

        [TabGroup("Settings", "Outline", SdfIconType.BorderOuter)]
        [SerializeField]
        private bool useOutline = false;

        [TabGroup("Settings", "Outline", SdfIconType.BorderOuter)]
        [Tooltip("Outline thickness in pixels.")]
        [Min(0f)]
        [SerializeField]
        private float outlineThickness = 2f;

        [TabGroup("Settings", "Outline", SdfIconType.BorderOuter)]
        [Tooltip("Where the outline is placed relative to the line thickness.")]
        [SerializeField]
        private OutlinePosition outlinePosition = OutlinePosition.Outside;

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
        [Tooltip("Base expansion added to the line thickness for the shadow (like a big solid drop shadow).")]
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

        // Reusable buffers to avoid allocations
        private Vector2[] _tangents;
        private Vector2[] _normals;

        #region Public API

        public List<Vector2> Points
        {
            get => points;
            set { points = value; SetVerticesDirty(); }
        }

        public float Thickness
        {
            get => thickness;
            set { thickness = Mathf.Max(0.1f, value); SetVerticesDirty(); }
        }

        public bool Closed
        {
            get => closed;
            set { closed = value; SetVerticesDirty(); }
        }

        public bool UseRoundedCorners
        {
            get => useRoundedCorners;
            set { useRoundedCorners = value; SetVerticesDirty(); }
        }

        public bool UseRoundedCaps
        {
            get => useRoundedCaps;
            set { useRoundedCaps = value; SetVerticesDirty(); }
        }

        public int CornerSegments
        {
            get => cornerSegments;
            set { cornerSegments = Mathf.Clamp(value, 2, 24); SetVerticesDirty(); }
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
            thickness = Mathf.Max(0.1f, thickness);
            outlineThickness = Mathf.Max(0f, outlineThickness);
            cornerSegments = Mathf.Clamp(cornerSegments, 2, 24);
            shadowSize = Mathf.Max(0f, shadowSize);
            shadowSoftness = Mathf.Max(0f, shadowSoftness);
            shadowSteps = Mathf.Clamp(shadowSteps, 1, 8);
            SetVerticesDirty();
        }
#endif

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();

            if (points == null || points.Count < 2 || thickness <= 0f)
                return;

            EnsureBuffers(points.Count);

            bool roundedCorners = useRoundedCorners && cornerSegments >= 2;
            bool roundedCaps = useRoundedCaps && cornerSegments >= 2;

            // Compute visual width for shadow (include outline expansion when outline is Center/Outside)
            float visualWidth = thickness;
            if (useOutline && outlineThickness > 0f && outlineColor.a > 0f)
            {
                switch (outlinePosition)
                {
                    case OutlinePosition.Center:
                        visualWidth = thickness + outlineThickness;
                        break;
                    case OutlinePosition.Outside:
                        visualWidth = thickness + 2f * outlineThickness;
                        break;
                    case OutlinePosition.Inside:
                    default:
                        visualWidth = thickness;
                        break;
                }
            }

            // SHADOW FIRST
            if (useShadow && shadowColor.a > 0f)
            {
                int steps = Mathf.Max(1, shadowSteps);

                for (int i = 0; i < steps; i++)
                {
                    float t = (steps == 1) ? 0f : (float)i / (steps - 1);
                    float extra = shadowSize + t * shadowSoftness;

                    float alphaFactor = 1f - t;
                    Color col = new Color(shadowColor.r, shadowColor.g, shadowColor.b, shadowColor.a * alphaFactor);

                    float width = visualWidth + extra * 2f;

                    AddPolyline(
                        vh,
                        points,
                        width,
                        col,
                        shadowOffset,
                        closed,
                        roundedCorners,
                        roundedCaps,
                        cornerSegments,
                        _tangents,
                        _normals);
                }
            }

            // OUTLINE (behind fill)
            float fillWidth = thickness;
            if (useOutline && outlineThickness > 0f && outlineColor.a > 0f)
            {
                float outlineWidth;
                switch (outlinePosition)
                {
                    case OutlinePosition.Inside:
                        outlineWidth = thickness;
                        fillWidth = thickness - 2f * outlineThickness;
                        break;

                    case OutlinePosition.Center:
                        outlineWidth = thickness + outlineThickness;
                        fillWidth = thickness;
                        break;

                    case OutlinePosition.Outside:
                    default:
                        outlineWidth = thickness + 2f * outlineThickness;
                        fillWidth = thickness;
                        break;
                }

                if (outlineWidth > 0.0001f)
                {
                    AddPolyline(
                        vh,
                        points,
                        outlineWidth,
                        outlineColor,
                        Vector2.zero,
                        closed,
                        roundedCorners,
                        roundedCaps,
                        cornerSegments,
                        _tangents,
                        _normals);
                }
            }

            // FILL (on top)
            if (fillWidth > 0.0001f && color.a > 0f)
            {
                AddPolyline(
                    vh,
                    points,
                    fillWidth,
                    color,
                    Vector2.zero,
                    closed,
                    roundedCorners,
                    roundedCaps,
                    cornerSegments,
                    _tangents,
                    _normals);
            }
        }

        #endregion

        #region Geometry Helpers

        private void EnsureBuffers(int count)
        {
            if (_tangents == null || _tangents.Length != count)
                _tangents = new Vector2[count];

            if (_normals == null || _normals.Length != count)
                _normals = new Vector2[count];
        }

        private static void AddPolyline(
            VertexHelper vh,
            List<Vector2> pts,
            float width,
            Color col,
            Vector2 offset,
            bool closed,
            bool roundedCorners,
            bool roundedCaps,
            int cornerSegments,
            Vector2[] tangents,
            Vector2[] normals)
        {
            int count = pts.Count;
            if (count < 2 || width <= 0f)
                return;

            Color32 c32 = col;
            float halfWidth = width * 0.5f;

            int segmentCount = closed ? count : (count - 1);

            // Compute per-point tangents/normals
            for (int i = 0; i < count; i++)
            {
                int prev = i - 1;
                int next = i + 1;

                if (closed)
                {
                    if (prev < 0) prev = count - 1;
                    if (next >= count) next = 0;
                }
                else
                {
                    prev = Mathf.Clamp(prev, 0, count - 1);
                    next = Mathf.Clamp(next, 0, count - 1);
                }

                Vector2 pPrev = pts[prev];
                Vector2 pNext = pts[next];

                Vector2 dir = pNext - pPrev;
                if (dir.sqrMagnitude < 1e-8f)
                {
                    Vector2 d0 = (i + 1 < count) ? (pts[i + 1] - pts[i]) : Vector2.right;
                    Vector2 d1 = (i - 1 >= 0) ? (pts[i] - pts[i - 1]) : Vector2.right;
                    dir = (d0.sqrMagnitude > d1.sqrMagnitude) ? d0 : d1;
                    if (dir.sqrMagnitude < 1e-8f)
                        dir = Vector2.right;
                }

                dir.Normalize();
                tangents[i] = dir;
                normals[i] = new Vector2(-dir.y, dir.x);
            }

            // Base ribbon: two verts per point
            int vertStart = vh.currentVertCount;

            UIVertex v = UIVertex.simpleVert;
            v.color = c32;

            for (int i = 0; i < count; i++)
            {
                Vector2 p = pts[i] + offset;
                Vector2 n = normals[i] * halfWidth;

                v.position = p - n; vh.AddVert(v); // left
                v.position = p + n; vh.AddVert(v); // right
            }

            // Stitch quads
            for (int i = 0; i < segmentCount; i++)
            {
                int i0 = i;
                int i1 = (i + 1) % count;

                int v0 = vertStart + i0 * 2;
                int v1 = vertStart + i0 * 2 + 1;
                int v2 = vertStart + i1 * 2;
                int v3 = vertStart + i1 * 2 + 1;

                vh.AddTriangle(v0, v2, v1);
                vh.AddTriangle(v2, v3, v1);
            }

            // Rounded joins (outer corner fan)
            if (roundedCorners)
            {
                int start = closed ? 0 : 1;
                int end = closed ? count : (count - 1);

                for (int i = start; i < end; i++)
                {
                    int prev = i - 1;
                    int next = i + 1;

                    if (closed)
                    {
                        if (prev < 0) prev = count - 1;
                        if (next >= count) next = 0;
                    }

                    Vector2 p0 = pts[prev];
                    Vector2 p1 = pts[i];
                    Vector2 p2 = pts[next];

                    Vector2 inDir = p1 - p0;
                    Vector2 outDir = p2 - p1;

                    float inLen = inDir.magnitude;
                    float outLen = outDir.magnitude;
                    if (inLen < 1e-4f || outLen < 1e-4f)
                        continue;

                    inDir /= inLen;
                    outDir /= outLen;

                    float dot = Vector2.Dot(inDir, outDir);
                    if (dot > 0.9995f)
                        continue;

                    float cross = inDir.x * outDir.y - inDir.y * outDir.x;
                    if (Mathf.Abs(cross) < 1e-5f)
                        continue;

                    bool leftTurn = cross > 0f;

                    // left normals
                    Vector2 nIn = new Vector2(-inDir.y, inDir.x);
                    Vector2 nOut = new Vector2(-outDir.y, outDir.x);

                    // FIX: pick the OUTSIDE (convex) side normals
                    // - left turn => outside is RIGHT => -leftNormal
                    // - right turn => outside is LEFT  => +leftNormal
                    Vector2 outerN0 = leftTurn ? -nIn : nIn;
                    Vector2 outerN1 = leftTurn ? -nOut : nOut;

                    float a0 = Mathf.Atan2(outerN0.y, outerN0.x);
                    float a1 = Mathf.Atan2(outerN1.y, outerN1.x);

                    if (leftTurn)
                    {
                        // sweep CCW
                        if (a1 < a0) a1 += Mathf.PI * 2f;
                    }
                    else
                    {
                        // sweep CW
                        if (a1 > a0) a1 -= Mathf.PI * 2f;
                    }

                    float step = (a1 - a0) / cornerSegments;

                    Vector2 center = p1 + offset;

                    int centerIndex = vh.currentVertCount;
                    v.position = center;
                    vh.AddVert(v);

                    int arcStart = vh.currentVertCount;
                    for (int s = 0; s <= cornerSegments; s++)
                    {
                        float a = a0 + step * s;
                        Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                        v.position = center + dir * halfWidth;
                        vh.AddVert(v);
                    }

                    for (int s = 0; s < cornerSegments; s++)
                    {
                        vh.AddTriangle(centerIndex, arcStart + s, arcStart + s + 1);
                    }
                }
            }

            // Rounded caps (open only)
            if (roundedCaps && !closed)
            {
                AddRoundCap(vh, pts, 0, +1, halfWidth, c32, offset, cornerSegments, isStart: true);
                AddRoundCap(vh, pts, count - 1, -1, halfWidth, c32, offset, cornerSegments, isStart: false);
            }
        }

        private static void AddRoundCap(
            VertexHelper vh,
            List<Vector2> pts,
            int index,
            int neighborStep,
            float radius,
            Color32 col,
            Vector2 offset,
            int segments,
            bool isStart)
        {
            int nIndex = index + neighborStep;
            if (nIndex < 0 || nIndex >= pts.Count)
                return;

            Vector2 p = pts[index] + offset;
            Vector2 dir = (pts[nIndex] - pts[index]);
            if (dir.sqrMagnitude < 1e-8f)
                dir = Vector2.right;
            dir.Normalize();

            Vector2 capDir = isStart ? -dir : dir;
            float baseAngle = Mathf.Atan2(capDir.y, capDir.x);

            float a0 = baseAngle - Mathf.PI * 0.5f;
            float a1 = baseAngle + Mathf.PI * 0.5f;
            float step = (a1 - a0) / segments;

            UIVertex v = UIVertex.simpleVert;
            v.color = col;

            int centerIndex = vh.currentVertCount;
            v.position = p;
            vh.AddVert(v);

            int arcStart = vh.currentVertCount;
            for (int s = 0; s <= segments; s++)
            {
                float a = a0 + step * s;
                Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                v.position = p + d * radius;
                vh.AddVert(v);
            }

            for (int s = 0; s < segments; s++)
            {
                vh.AddTriangle(centerIndex, arcStart + s, arcStart + s + 1);
            }
        }

        #endregion
    }
}