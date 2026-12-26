using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    [ExecuteAlways]
    [AddComponentMenu("Red Corp/Modular General Purpose UI Framework/Graphics/Rect Shape")]
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class UiRectShape : MaskableGraphic
    {
        [SerializeField] private UiFillMode fillMode = UiFillMode.Solid;
        [SerializeField] private UiGradientDefinition gradient = UiGradientDefinition.Solid(Color.white);
        [SerializeField] private Vector4 cornerRadius;
        [SerializeField] private UiBorderDefinition border = UiBorderDefinition.None;
        [SerializeField, Range(1, 48)] private int segments = 8;
        [SerializeField] private UiShadow shadow;
        private readonly List<Vector2> fillBuffer = new List<Vector2>();
        private readonly List<Vector2> outerBuffer = new List<Vector2>();
        private readonly List<Vector2> innerBuffer = new List<Vector2>();

        public Vector4 CornerRadius
        {
            get => cornerRadius;
            set
            {
                cornerRadius = value;
                SetVerticesDirty();
            }
        }

        public UiBorderDefinition Border
        {
            get => border;
            set
            {
                border = value;
                SetVerticesDirty();
            }
        }

        public UiGradientDefinition Gradient => gradient;
        public UiShadow Shadow => shadow;
        public int SegmentCount => Mathf.Clamp(segments, 1, 48);

        public bool ContainsLocalPoint(Vector2 localPoint)
        {
            Rect rect = GetPixelAdjustedRect();
            return RoundedRectContains(localPoint, rect, UiCornerRadii.FromVector(cornerRadius).ScaledToFit(rect));
        }

        public List<Vector2> BuildPreviewOutlinePoints()
        {
            Rect rect = GetPixelAdjustedRect();
            return BuildRoundedRectPoints(rect, UiCornerRadii.FromVector(cornerRadius), SegmentCount);
        }

        public List<Vector2> BuildPreviewBorderOuterPoints()
        {
            if (SafeWidth(border.width) <= 0f)
                return new List<Vector2>();

            GetBorderRects(GetPixelAdjustedRect(), border.width, border.placement, out _, out Rect outerRect, out _, out float outerRadiusOffset);
            return BuildRoundedRectRingPoints(outerRect, UiCornerRadii.FromVector(cornerRadius).Offset(outerRadiusOffset), SegmentCount);
        }

        public List<Vector2> BuildPreviewBorderInnerPoints()
        {
            if (SafeWidth(border.width) <= 0f)
                return new List<Vector2>();

            GetBorderRects(GetPixelAdjustedRect(), border.width, border.placement, out Rect innerRect, out _, out float innerRadiusOffset, out _);
            return BuildRoundedRectRingPoints(innerRect, UiCornerRadii.FromVector(cornerRadius).Offset(innerRadiusOffset), SegmentCount);
        }

        public void Apply(UiPanelStyleData style, UiTheme theme)
        {
            if (style == null)
                return;

            fillMode = style.fillMode;
            color = style.fillColor.Resolve(theme);
            gradient = style.ResolveGradient(theme);
            cornerRadius = style.ResolveCornerRadius(theme);
            border = style.ResolveBorder(theme);
            UiShadowDefinition resolvedShadow = style.ResolveShadow(theme);

            if (theme != null)
                segments = theme.ShapeSegmentCount;

            if (resolvedShadow.color.a > 0f)
                EnsureShadow().Apply(resolvedShadow, cornerRadius, segments);
            else if (shadow != null)
                shadow.gameObject.SetActive(false);

            SetVerticesDirty();
        }

        public UiShadow EnsureShadow()
        {
            if (shadow != null)
            {
                shadow.EnsureDecorativeLayout();
                shadow.gameObject.SetActive(true);
                return shadow;
            }

            GameObject shadowObject = new GameObject("UiShadow", typeof(RectTransform), typeof(LayoutElement), typeof(UiShadow));
            shadowObject.transform.SetParent(transform, false);
            shadowObject.transform.SetAsFirstSibling();
            RectTransform shadowRect = (RectTransform)shadowObject.transform;
            shadowRect.anchorMin = Vector2.zero;
            shadowRect.anchorMax = Vector2.one;
            shadowRect.offsetMin = Vector2.zero;
            shadowRect.offsetMax = Vector2.zero;
            UiShadow nextShadow = shadowObject.GetComponent<UiShadow>();
            nextShadow.EnsureDecorativeLayout();
#if UNITY_EDITOR
            if (!Application.IsPlaying(gameObject))
            {
                UnityEditor.Undo.RegisterCreatedObjectUndo(shadowObject, "Create GPUI Shadow");
                UnityEditor.Undo.RecordObject(this, "Assign GPUI Shadow");
            }
#endif
            shadow = nextShadow;
#if UNITY_EDITOR
            if (!Application.IsPlaying(gameObject))
                UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(this);
#endif
            return shadow;
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            UiEditorRefreshQueue.Enqueue(this, SetVerticesDirty);
        }
#endif

        public override bool Raycast(Vector2 sp, Camera eventCamera)
        {
            if (!base.Raycast(sp, eventCamera))
                return false;

            return RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, sp, eventCamera, out Vector2 local) &&
                   ContainsLocalPoint(local);
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect rect = GetPixelAdjustedRect();
            if (rect.width <= 0f || rect.height <= 0f)
                return;

            List<Vector2> points = BuildRoundedRectPoints(rect, UiCornerRadii.FromVector(cornerRadius), SegmentCount, fillBuffer);
            Color centerColor = fillMode == UiFillMode.Solid ? color : gradient.Evaluate(new Vector2(0.5f, 0.5f)) * color;
            vh.AddVert(rect.center, centerColor, Vector2.one * 0.5f);

            for (int i = 0; i < points.Count; i++)
            {
                Vector2 point = points[i];
                Vector2 uv = new Vector2(Mathf.InverseLerp(rect.xMin, rect.xMax, point.x), Mathf.InverseLerp(rect.yMin, rect.yMax, point.y));
                Color vertexColor = fillMode == UiFillMode.Solid ? color : gradient.Evaluate(uv) * color;
                vh.AddVert(point, vertexColor, uv);
            }

            for (int i = 0; i < points.Count; i++)
            {
                int next = i == points.Count - 1 ? 1 : i + 2;
                vh.AddTriangle(0, i + 1, next);
            }

            if (SafeWidth(border.width) > 0f && border.color.a > 0f)
                AddOutline(vh, rect);
        }

        private void AddOutline(VertexHelper vh, Rect rect)
        {
            float width = border.width;
            GetBorderRects(rect, width, border.placement, out Rect innerRect, out Rect outerRect, out float innerRadiusOffset, out float outerRadiusOffset);
            UiCornerRadii baseRadii = UiCornerRadii.FromVector(cornerRadius);
            List<Vector2> outer = BuildRoundedRectRingPoints(outerRect, baseRadii.Offset(outerRadiusOffset), SegmentCount, outerBuffer);
            List<Vector2> inner = BuildRoundedRectRingPoints(innerRect, baseRadii.Offset(innerRadiusOffset), SegmentCount, innerBuffer);
            int start = vh.currentVertCount;
            for (int i = 0; i < outer.Count; i++)
                vh.AddVert(outer[i], border.color, Vector2.zero);

            int innerStart = vh.currentVertCount;
            for (int i = 0; i < inner.Count; i++)
                vh.AddVert(inner[i], border.color, Vector2.zero);

            for (int i = 0; i < outer.Count; i++)
            {
                int next = i == outer.Count - 1 ? 0 : i + 1;
                vh.AddTriangle(start + i, start + next, innerStart + i);
                vh.AddTriangle(start + next, innerStart + next, innerStart + i);
            }
        }

        private static bool RoundedRectContains(Vector2 point, Rect rect, UiCornerRadii radii)
        {
            if (!rect.Contains(point))
                return false;

            if (radii.topLeft > 0f && point.x < rect.xMin + radii.topLeft && point.y > rect.yMax - radii.topLeft)
                return (point - new Vector2(rect.xMin + radii.topLeft, rect.yMax - radii.topLeft)).sqrMagnitude <= radii.topLeft * radii.topLeft;
            if (radii.topRight > 0f && point.x > rect.xMax - radii.topRight && point.y > rect.yMax - radii.topRight)
                return (point - new Vector2(rect.xMax - radii.topRight, rect.yMax - radii.topRight)).sqrMagnitude <= radii.topRight * radii.topRight;
            if (radii.bottomRight > 0f && point.x > rect.xMax - radii.bottomRight && point.y < rect.yMin + radii.bottomRight)
                return (point - new Vector2(rect.xMax - radii.bottomRight, rect.yMin + radii.bottomRight)).sqrMagnitude <= radii.bottomRight * radii.bottomRight;
            if (radii.bottomLeft > 0f && point.x < rect.xMin + radii.bottomLeft && point.y < rect.yMin + radii.bottomLeft)
                return (point - new Vector2(rect.xMin + radii.bottomLeft, rect.yMin + radii.bottomLeft)).sqrMagnitude <= radii.bottomLeft * radii.bottomLeft;

            return true;
        }

        private static Rect Expand(Rect rect, float amount)
        {
            rect.xMin -= amount;
            rect.yMin -= amount;
            rect.xMax += amount;
            rect.yMax += amount;
            return rect;
        }

        private static float SafeWidth(float width) =>
            float.IsNaN(width) || float.IsInfinity(width) ? 0f : Mathf.Max(0f, width);

        private static void GetBorderRects(Rect rect, float width, UiShapeOutlinePlacement placement, out Rect innerRect, out Rect outerRect, out float innerRadiusOffset, out float outerRadiusOffset)
        {
            width = SafeWidth(width);
            switch (placement)
            {
                case UiShapeOutlinePlacement.Center:
                    innerRect = ClampRect(Expand(rect, -width * 0.5f));
                    outerRect = Expand(rect, width * 0.5f);
                    innerRadiusOffset = -width * 0.5f;
                    outerRadiusOffset = width * 0.5f;
                    break;
                case UiShapeOutlinePlacement.Outside:
                    innerRect = rect;
                    outerRect = Expand(rect, width);
                    innerRadiusOffset = 0f;
                    outerRadiusOffset = width;
                    break;
                default:
                    innerRect = ClampRect(Expand(rect, -width));
                    outerRect = rect;
                    innerRadiusOffset = -width;
                    outerRadiusOffset = 0f;
                    break;
            }
        }

        private static Rect ClampRect(Rect rect)
        {
            if (rect.width < 0f)
            {
                float center = rect.center.x;
                rect.xMin = center;
                rect.xMax = center;
            }

            if (rect.height < 0f)
            {
                float center = rect.center.y;
                rect.yMin = center;
                rect.yMax = center;
            }

            return rect;
        }

        private static List<Vector2> BuildRoundedRectPoints(Rect rect, UiCornerRadii radii, int segmentCount, List<Vector2> points = null)
        {
            points = points ?? new List<Vector2>(segmentCount * 4 + 4);
            points.Clear();
            radii = radii.ScaledToFit(rect);
            AddCorner(points, new Vector2(rect.xMin + radii.bottomLeft, rect.yMin + radii.bottomLeft), radii.bottomLeft, 270f, 180f, segmentCount, new Vector2(rect.xMin, rect.yMin));
            AddCorner(points, new Vector2(rect.xMin + radii.topLeft, rect.yMax - radii.topLeft), radii.topLeft, 180f, 90f, segmentCount, new Vector2(rect.xMin, rect.yMax));
            AddCorner(points, new Vector2(rect.xMax - radii.topRight, rect.yMax - radii.topRight), radii.topRight, 90f, 0f, segmentCount, new Vector2(rect.xMax, rect.yMax));
            AddCorner(points, new Vector2(rect.xMax - radii.bottomRight, rect.yMin + radii.bottomRight), radii.bottomRight, 0f, -90f, segmentCount, new Vector2(rect.xMax, rect.yMin));
            return points;
        }

        private static List<Vector2> BuildRoundedRectRingPoints(Rect rect, UiCornerRadii radii, int segmentCount, List<Vector2> points = null)
        {
            points = points ?? new List<Vector2>((segmentCount + 1) * 4);
            points.Clear();
            radii = radii.ScaledToFit(rect);
            AddRingCorner(points, new Vector2(rect.xMin + radii.bottomLeft, rect.yMin + radii.bottomLeft), radii.bottomLeft, 270f, 180f, segmentCount, new Vector2(rect.xMin, rect.yMin));
            AddRingCorner(points, new Vector2(rect.xMin + radii.topLeft, rect.yMax - radii.topLeft), radii.topLeft, 180f, 90f, segmentCount, new Vector2(rect.xMin, rect.yMax));
            AddRingCorner(points, new Vector2(rect.xMax - radii.topRight, rect.yMax - radii.topRight), radii.topRight, 90f, 0f, segmentCount, new Vector2(rect.xMax, rect.yMax));
            AddRingCorner(points, new Vector2(rect.xMax - radii.bottomRight, rect.yMin + radii.bottomRight), radii.bottomRight, 0f, -90f, segmentCount, new Vector2(rect.xMax, rect.yMin));
            return points;
        }

        private static void AddCorner(List<Vector2> points, Vector2 center, float radius, float start, float end, int segmentCount, Vector2 squareCorner)
        {
            if (radius <= 0f)
            {
                AddPoint(points, squareCorner);
                return;
            }

            for (int i = 0; i <= segmentCount; i++)
            {
                float t = Mathf.Lerp(start, end, i / (float)segmentCount) * Mathf.Deg2Rad;
                AddPoint(points, center + new Vector2(Mathf.Cos(t), Mathf.Sin(t)) * radius);
            }
        }

        private static void AddRingCorner(List<Vector2> points, Vector2 center, float radius, float start, float end, int segmentCount, Vector2 squareCorner)
        {
            if (radius <= 0f)
            {
                for (int i = 0; i <= segmentCount; i++)
                    points.Add(squareCorner);
                return;
            }

            for (int i = 0; i <= segmentCount; i++)
            {
                float t = Mathf.Lerp(start, end, i / (float)segmentCount) * Mathf.Deg2Rad;
                points.Add(center + new Vector2(Mathf.Cos(t), Mathf.Sin(t)) * radius);
            }
        }

        private static void AddPoint(List<Vector2> points, Vector2 point)
        {
            if (points.Count == 0 || (points[points.Count - 1] - point).sqrMagnitude > 0.0001f)
                points.Add(point);
        }
    }

}
