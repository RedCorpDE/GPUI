using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    [RequireComponent(typeof(CanvasRenderer))]
    [AddComponentMenu("GPUI/Shapes/Shape Sector")]
    public sealed class GPUIShapeSector : MaskableGraphic
    {
        [SerializeField] private Color fillColor = Color.white;
        [Range(0f, 360f)]
        [SerializeField] private float startAngle;
        [Range(0f, 360f)]
        [SerializeField] private float arcAngle = 360f;
        [Range(0f, 1f)]
        [SerializeField] private float outerRadius = 1f;
        [Range(0f, 1f)]
        [SerializeField] private float innerRadius;
        [Range(3, 128)]
        [SerializeField] private int segments = 32;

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

        public float Progress
        {
            get => arcAngle / 360f;
            set => ArcAngle = Mathf.Clamp01(value) * 360f;
        }

        public override Texture mainTexture => material != null && material.mainTexture != null ? material.mainTexture : s_WhiteTexture;

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            startAngle = Mathf.Repeat(startAngle, 360f);
            arcAngle = Mathf.Clamp(arcAngle, 0f, 360f);
            outerRadius = Mathf.Clamp01(outerRadius);
            innerRadius = Mathf.Clamp01(innerRadius);
            segments = Mathf.Clamp(segments, 3, 128);
            color = Color.white;
            SetVerticesDirty();
        }
#endif

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            color = Color.white;

            Rect rect = GetPixelAdjustedRect();
            if (rect.width <= 0f || rect.height <= 0f || arcAngle <= 0f || outerRadius <= 0f)
                return;

            Vector2 center = rect.center;
            float outer = Mathf.Min(rect.width, rect.height) * 0.5f * outerRadius;
            float inner = Mathf.Clamp01(innerRadius) * outer;
            AddSector(vh, center, inner, outer, startAngle, arcAngle, fillColor, Mathf.Clamp(segments, 3, 128));
        }

        private static void AddSector(VertexHelper vh, Vector2 center, float inner, float outer, float startDeg, float arcDeg, Color c, int segmentCount)
        {
            float start = startDeg * Mathf.Deg2Rad;
            float end = (startDeg + arcDeg) * Mathf.Deg2Rad;
            float step = (end - start) / segmentCount;
            UIVertex v = UIVertex.simpleVert;
            v.color = c;

            if (inner <= 0f)
            {
                int startIndex = vh.currentVertCount;
                v.position = center;
                vh.AddVert(v);

                for (int i = 0; i <= segmentCount; i++)
                {
                    float a = start + step * i;
                    v.position = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * outer;
                    vh.AddVert(v);
                }

                for (int i = 0; i < segmentCount; i++)
                    vh.AddTriangle(startIndex, startIndex + 1 + i, startIndex + 2 + i);
                return;
            }

            int outerStart = vh.currentVertCount;
            for (int i = 0; i <= segmentCount; i++)
            {
                float a = start + step * i;
                v.position = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * outer;
                vh.AddVert(v);
            }

            int innerStart = vh.currentVertCount;
            for (int i = 0; i <= segmentCount; i++)
            {
                float a = start + step * i;
                v.position = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * inner;
                vh.AddVert(v);
            }

            for (int i = 0; i < segmentCount; i++)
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
}
