using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    [ExecuteAlways]
    public sealed class UiShadow : MaskableGraphic
    {
        [SerializeField] private UiShadowDefinition definition = UiShadowDefinition.None;
        [SerializeField] private Vector4 cornerRadius;
        [SerializeField, Range(1, 48)] private int segments = 8;

        public void Apply(UiShadowDefinition shadowDefinition, Vector4 radius, int segmentCount)
        {
            definition = shadowDefinition;
            cornerRadius = radius;
            segments = Mathf.Max(1, segmentCount);
            color = shadowDefinition.color;
            rectTransform.anchoredPosition = shadowDefinition.offset;
            SetVerticesDirty();
            gameObject.SetActive(shadowDefinition.color.a > 0f);
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            UiEditorRefreshQueue.Enqueue(this, SetVerticesDirty);
        }
#endif

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect rect = GetPixelAdjustedRect();
            float spread = definition.spread + definition.softness;
            rect.xMin -= spread;
            rect.yMin -= spread;
            rect.xMax += spread;
            rect.yMax += spread;
            Color centerColor = definition.color;
            Color edgeColor = definition.color;
            edgeColor.a = 0f;

            vh.AddVert(rect.center, centerColor, Vector2.one * 0.5f);
            List<Vector2> points = BuildShadowPoints(rect, UiCornerRadii.FromVector(cornerRadius).Offset(spread), segments);

            for (int i = 0; i < points.Count; i++)
                vh.AddVert(points[i], edgeColor, Vector2.zero);

            for (int i = 0; i < points.Count; i++)
            {
                int next = i == points.Count - 1 ? 1 : i + 2;
                vh.AddTriangle(0, i + 1, next);
            }
        }

        private static List<Vector2> BuildShadowPoints(Rect rect, UiCornerRadii radii, int segmentCount)
        {
            List<Vector2> points = new List<Vector2>(segmentCount * 4 + 4);
            radii = radii.ScaledToFit(rect);
            AddShadowCorner(points, new Vector2(rect.xMin + radii.bottomLeft, rect.yMin + radii.bottomLeft), radii.bottomLeft, 270f, 180f, segmentCount, new Vector2(rect.xMin, rect.yMin));
            AddShadowCorner(points, new Vector2(rect.xMin + radii.topLeft, rect.yMax - radii.topLeft), radii.topLeft, 180f, 90f, segmentCount, new Vector2(rect.xMin, rect.yMax));
            AddShadowCorner(points, new Vector2(rect.xMax - radii.topRight, rect.yMax - radii.topRight), radii.topRight, 90f, 0f, segmentCount, new Vector2(rect.xMax, rect.yMax));
            AddShadowCorner(points, new Vector2(rect.xMax - radii.bottomRight, rect.yMin + radii.bottomRight), radii.bottomRight, 0f, -90f, segmentCount, new Vector2(rect.xMax, rect.yMin));
            return points;
        }

        private static void AddShadowCorner(List<Vector2> points, Vector2 center, float radius, float start, float end, int segmentCount, Vector2 squareCorner)
        {
            if (radius <= 0f)
            {
                AddShadowPoint(points, squareCorner);
                return;
            }

            for (int i = 0; i <= segmentCount; i++)
            {
                float t = Mathf.Lerp(start, end, i / (float)segmentCount) * Mathf.Deg2Rad;
                AddShadowPoint(points, center + new Vector2(Mathf.Cos(t), Mathf.Sin(t)) * radius);
            }
        }

        private static void AddShadowPoint(List<Vector2> points, Vector2 point)
        {
            if (points.Count == 0 || (points[points.Count - 1] - point).sqrMagnitude > 0.0001f)
                points.Add(point);
        }
    }
}
