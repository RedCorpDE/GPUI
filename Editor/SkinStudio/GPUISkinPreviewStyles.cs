using UnityEngine;
using UnityEngine.UIElements;

namespace RedCorp.GPUI.Editor
{
    public static class GPUISkinPreviewStyles
    {
        public const string Root = "gpui-skin-preview";
        public const string Header = "gpui-preview-header";
        public const string Section = "gpui-preview-section";
        public const string Row = "gpui-preview-row";
        public const string Card = "gpui-preview-card";
        public const string Label = "gpui-preview-label";
        public const string Muted = "gpui-preview-muted";
        public const string Swatch = "gpui-preview-swatch";
        public const string Shape = "gpui-preview-shape";

        public static void ApplyRoundedCard(VisualElement element)
        {
            element.AddToClassList(Card);
            element.style.borderTopLeftRadius = 8f;
            element.style.borderTopRightRadius = 8f;
            element.style.borderBottomLeftRadius = 8f;
            element.style.borderBottomRightRadius = 8f;
            element.style.borderTopWidth = 1f;
            element.style.borderRightWidth = 1f;
            element.style.borderBottomWidth = 1f;
            element.style.borderLeftWidth = 1f;
            element.style.borderTopColor = new Color(0.28f, 0.3f, 0.34f, 1f);
            element.style.borderRightColor = new Color(0.28f, 0.3f, 0.34f, 1f);
            element.style.borderBottomColor = new Color(0.28f, 0.3f, 0.34f, 1f);
            element.style.borderLeftColor = new Color(0.28f, 0.3f, 0.34f, 1f);
            element.style.backgroundColor = new Color(0.16f, 0.17f, 0.19f, 1f);
        }

        public static void ApplyShape(VisualElement element, GPUIShapeStyle style, GPUIState state)
        {
            element.AddToClassList(Shape);
            Color fill = style != null ? style.GetFillColor(state) : new Color(0.23f, 0.25f, 0.3f, 1f);
            element.style.backgroundColor = fill;

            if (style != null)
            {
                ApplyRadius(element, style.cornerRadius);
                if (style.border != null)
                    ApplyBorder(element, style.border, state);
            }
        }

        public static void ApplyBorder(VisualElement element, GPUIBorderStyle border, GPUIState state)
        {
            float width = Mathf.Max(0f, border.thickness);
            Color color = border.GetColor(state);
            element.style.borderTopWidth = width;
            element.style.borderRightWidth = width;
            element.style.borderBottomWidth = width;
            element.style.borderLeftWidth = width;
            element.style.borderTopColor = color;
            element.style.borderRightColor = color;
            element.style.borderBottomColor = color;
            element.style.borderLeftColor = color;
        }

        public static void ApplyRadius(VisualElement element, Vector4 radius)
        {
            element.style.borderTopLeftRadius = Mathf.Max(0f, radius.x);
            element.style.borderTopRightRadius = Mathf.Max(0f, radius.y);
            element.style.borderBottomRightRadius = Mathf.Max(0f, radius.z);
            element.style.borderBottomLeftRadius = Mathf.Max(0f, radius.w);
        }

        public static Label HeaderLabel(string text)
        {
            Label label = new Label(text);
            label.AddToClassList(Header);
            return label;
        }

        public static Label MutedLabel(string text)
        {
            Label label = new Label(text);
            label.AddToClassList(Muted);
            return label;
        }
    }
}
