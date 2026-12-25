using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    internal struct UiCornerRadii
    {
        public float topLeft;
        public float topRight;
        public float bottomRight;
        public float bottomLeft;

        public static UiCornerRadii FromVector(Vector4 value)
        {
            return new UiCornerRadii
            {
                topLeft = FiniteRadius(value.x),
                topRight = FiniteRadius(value.y),
                bottomRight = FiniteRadius(value.z),
                bottomLeft = FiniteRadius(value.w)
            };
        }

        public UiCornerRadii Offset(float amount)
        {
            return new UiCornerRadii
            {
                topLeft = FiniteRadius(topLeft + amount),
                topRight = FiniteRadius(topRight + amount),
                bottomRight = FiniteRadius(bottomRight + amount),
                bottomLeft = FiniteRadius(bottomLeft + amount)
            };
        }

        public UiCornerRadii ScaledToFit(Rect rect)
        {
            UiCornerRadii result = this;
            float width = Mathf.Max(0f, rect.width);
            float height = Mathf.Max(0f, rect.height);
            float scale = 1f;
            scale = MinScale(scale, result.topLeft + result.topRight, width);
            scale = MinScale(scale, result.bottomLeft + result.bottomRight, width);
            scale = MinScale(scale, result.topLeft + result.bottomLeft, height);
            scale = MinScale(scale, result.topRight + result.bottomRight, height);

            if (scale < 1f)
            {
                result.topLeft *= scale;
                result.topRight *= scale;
                result.bottomRight *= scale;
                result.bottomLeft *= scale;
            }

            return result;
        }

        private static float FiniteRadius(float value) =>
            float.IsNaN(value) || float.IsInfinity(value) ? 0f : Mathf.Max(0f, value);

        private static float MinScale(float current, float totalRadius, float available)
        {
            if (totalRadius <= 0f || totalRadius <= available)
                return current;

            return Mathf.Min(current, available / totalRadius);
        }
    }
}
