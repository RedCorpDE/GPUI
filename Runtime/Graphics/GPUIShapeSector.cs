using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    [RequireComponent(typeof(CanvasRenderer))]
    [AddComponentMenu("GPUI/Graphics/Shape Sector")]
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
            set
            {
                fillColor = value;
                SetVerticesDirty();
            }
        }

        public float StartAngle
        {
            get => startAngle;
            set
            {
                startAngle = Mathf.Repeat(value, 360f);
                SetVerticesDirty();
            }
        }

        public float ArcAngle
        {
            get => arcAngle;
            set
            {
                arcAngle = Mathf.Clamp(value, 0f, 360f);
                SetVerticesDirty();
            }
        }

        public float Progress
        {
            get => arcAngle / 360f;
            set => ArcAngle = Mathf.Clamp01(value) * 360f;
        }

        public float InnerRadius
        {
            get => innerRadius;
            set
            {
                innerRadius = Mathf.Clamp01(value);
                SetVerticesDirty();
            }
        }

        public float OuterRadius
        {
            get => outerRadius;
            set
            {
                outerRadius = Mathf.Clamp01(value);
                SetVerticesDirty();
            }
        }

        public override Texture mainTexture => material != null && material.mainTexture != null ? material.mainTexture : s_WhiteTexture;

        public void ApplyAppearance(GPUIVisualAppearanceData appearance, GPUIPalette palette)
        {
            fillColor = appearance.Background.Fill.Resolve(palette);
            SetVerticesDirty();
        }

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

        private static void AddSector(VertexHelper vh, Vector2 center, float inner, float outer, float startDeg, float arcDeg, Color colorValue, int segmentCount)
        {
            float start = startDeg * Mathf.Deg2Rad;
            float end = (startDeg + arcDeg) * Mathf.Deg2Rad;
            float step = (end - start) / segmentCount;
            UIVertex vertex = UIVertex.simpleVert;
            vertex.color = colorValue;

            if (inner <= 0f)
            {
                int centerIndex = vh.currentVertCount;
                vertex.position = center;
                vh.AddVert(vertex);

                for (int i = 0; i <= segmentCount; i++)
                {
                    float angle = start + step * i;
                    vertex.position = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * outer;
                    vh.AddVert(vertex);
                }

                for (int i = 0; i < segmentCount; i++)
                    vh.AddTriangle(centerIndex, centerIndex + 1 + i, centerIndex + 2 + i);

                return;
            }

            int outerStart = vh.currentVertCount;
            for (int i = 0; i <= segmentCount; i++)
            {
                float angle = start + step * i;
                vertex.position = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * outer;
                vh.AddVert(vertex);
            }

            int innerStart = vh.currentVertCount;
            for (int i = 0; i <= segmentCount; i++)
            {
                float angle = start + step * i;
                vertex.position = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * inner;
                vh.AddVert(vertex);
            }

            for (int i = 0; i < segmentCount; i++)
            {
                int outer0 = outerStart + i;
                int outer1 = outerStart + i + 1;
                int inner0 = innerStart + i;
                int inner1 = innerStart + i + 1;
                vh.AddTriangle(outer0, outer1, inner0);
                vh.AddTriangle(outer1, inner1, inner0);
            }
        }
    }
}
