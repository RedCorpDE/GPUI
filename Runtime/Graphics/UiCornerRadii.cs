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
                topLeft = Mathf.Max(0f, value.x),
                topRight = Mathf.Max(0f, value.y),
                bottomRight = Mathf.Max(0f, value.z),
                bottomLeft = Mathf.Max(0f, value.w)
            };
        }

        public UiCornerRadii Offset(float amount)
        {
            return new UiCornerRadii
            {
                topLeft = Mathf.Max(0f, topLeft + amount),
                topRight = Mathf.Max(0f, topRight + amount),
                bottomRight = Mathf.Max(0f, bottomRight + amount),
                bottomLeft = Mathf.Max(0f, bottomLeft + amount)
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

        private static float MinScale(float current, float totalRadius, float available)
        {
            if (totalRadius <= 0f || totalRadius <= available)
                return current;

            return Mathf.Min(current, available / totalRadius);
        }
    }
}
