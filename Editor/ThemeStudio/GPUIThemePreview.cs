using RedCorp.GPUI.Runtime;
using UnityEngine;
using UnityEngine.UIElements;

namespace RedCorp.GPUI.Editor
{
    /// <summary>
    /// Lightweight color/type preview. The generated uGUI gallery is the
    /// authoritative preview for geometry, native interaction and rendering.
    /// </summary>
    public static class GPUIThemePreview
    {
        public static VisualElement Build(UiTheme theme, UiBaseStyle selectedStyle, UiPreviewState state)
        {
            var container = new VisualElement { name = "style-preview-card" };
            container.style.width = Length.Percent(94f);
            container.style.marginTop = 8f;
            container.style.marginBottom = 8f;
            container.style.alignItems = Align.Center;

            UiBaseStyle selected = selectedStyle;
            if (selected == null)
            {
                foreach (UiBaseStyle style in theme.Styles)
                {
                    if (style is ButtonUiStyle)
                    {
                        selected = style;
                        break;
                    }
                    if (selected == null && style != null)
                        selected = style;
                }
            }

            container.Add(new Label("Approximate style preview"));
            if (selected == null)
            {
                container.Add(new Label("Create a style or starter kit to preview it."));
                return container;
            }

            UiPanelStyleData background = null;
            UiTextStyleData text = null;
            Color? tint = null;
            string sample = selected.DisplayName;
            float scale = 1f;
            switch (selected)
            {
                case ButtonUiStyle button:
                    UiButtonStateStyleData buttonState = GetButtonState(button.Data, state) ?? new UiButtonStateStyleData();
                    background = buttonState.background;
                    text = buttonState.label;
                    scale = buttonState.scale;
                    sample = "Primary action";
                    break;
                case PanelUiStyle panel:
                    background = panel.Data;
                    sample = "Panel surface";
                    break;
                case TextUiStyle typography:
                    text = typography.Data;
                    sample = "The quick brown fox";
                    break;
                case ImageUiStyle image:
                    tint = image.Data.tint.Resolve(theme);
                    sample = "Image tint";
                    break;
                case ToggleUiStyle toggle:
                    background = toggle.Data.background;
                    text = toggle.Data.label;
                    sample = "☑ Toggle";
                    break;
                case InputFieldUiStyle input:
                    background = input.Data.background;
                    text = input.Data.placeholder;
                    sample = "Enter text...";
                    break;
                case DropdownUiStyle dropdown:
                    background = dropdown.Data.background;
                    text = dropdown.Data.caption;
                    sample = "Dropdown ▾";
                    break;
                case SliderUiStyle slider:
                    background = slider.Data.track;
                    tint = slider.Data.handle.fillColor.Resolve(theme);
                    sample = "Slider track / handle";
                    break;
                case ProgressBarUiStyle progress:
                    background = progress.Data.background;
                    text = progress.Data.label;
                    tint = progress.Data.fill.fillColor.Resolve(theme);
                    sample = "Progress fill";
                    break;
                case AutoLayoutUiStyle layout:
                    UiAutoLayoutStyleData data = layout.Data;
                    string spacing = data.useSeparateGaps
                        ? $"X {data.horizontalGap.Resolve(theme):0.##} / Y {data.verticalGap.Resolve(theme):0.##}"
                        : $"gap {data.gap.Resolve(theme):0.##}";
                    sample = data.direction == UiAutoLayoutDirection.Grid
                        ? $"Grid, {data.gridConstraint}, {data.gridCellSize.x:0.##} × {data.gridCellSize.y:0.##}, {spacing}"
                        : $"{data.direction}, {spacing}";
                    break;
            }

            Label title = new Label(selected.DisplayName);
            title.style.unityFontStyleAndWeight = FontStyle.Bold;
            title.style.marginTop = 4f;
            container.Add(title);

            Label visual = new Label(sample) { name = "style-preview-swatch" };
            visual.style.minHeight = 42f;
            visual.style.width = Length.Percent(90f);
            visual.style.unityTextAlign = TextAnchor.MiddleCenter;
            visual.style.whiteSpace = WhiteSpace.Normal;
            visual.style.paddingLeft = 8f;
            visual.style.paddingRight = 8f;
            visual.style.marginTop = 8f;
            visual.style.marginBottom = 8f;
            Color backgroundColor = background != null ? background.fillColor.Resolve(theme) : new Color(0.18f, 0.2f, 0.24f);
            if (background != null && background.fillMode == UiFillMode.LinearGradient)
                backgroundColor *= background.ResolveGradient(theme).Evaluate(new Vector2(0.5f, 0.5f));
            Color foregroundColor = text != null ? text.color.Resolve(theme) : ReadableText(backgroundColor);
            visual.style.backgroundColor = backgroundColor;
            visual.style.color = foregroundColor;
            if (text != null)
                visual.style.fontSize = Mathf.Clamp(text.fontSize, 10f, 28f);
            if (background != null)
            {
                Vector4 radius = background.ResolveCornerRadius(theme);
                UiBorderDefinition border = background.ResolveBorder(theme);
                visual.style.borderTopLeftRadius = Mathf.Max(0f, radius.x);
                visual.style.borderTopRightRadius = Mathf.Max(0f, radius.y);
                visual.style.borderBottomRightRadius = Mathf.Max(0f, radius.z);
                visual.style.borderBottomLeftRadius = Mathf.Max(0f, radius.w);
                float borderWidth = Mathf.Max(0f, border.width);
                visual.style.borderTopWidth = visual.style.borderRightWidth = visual.style.borderBottomWidth = visual.style.borderLeftWidth = borderWidth;
                visual.style.borderTopColor = visual.style.borderRightColor = visual.style.borderBottomColor = visual.style.borderLeftColor = border.color;
            }

            container.Add(visual);
            if (tint.HasValue)
            {
                VisualElement swatch = new VisualElement();
                swatch.style.width = 32f;
                swatch.style.height = 24f;
                swatch.style.backgroundColor = tint.Value;
                swatch.tooltip = "#" + ColorUtility.ToHtmlStringRGBA(tint.Value);
                container.Add(swatch);
            }

            if (selected is ButtonUiStyle)
                container.Add(new Label($"Scale ×{scale:0.##}"));

            if (background != null && text != null && background.fillMode == UiFillMode.Solid &&
                backgroundColor.a >= 1f && foregroundColor.a >= 1f)
            {
                float contrast = Contrast(backgroundColor, foregroundColor);
                Label ratio = new Label($"Solid-color contrast: {contrast:0.0}:1");
                ratio.tooltip = contrast < 4.5f ? "Below a 4.5:1 text contrast design target. Review in the actual game UI." :
                    "A design estimate, not accessibility certification.";
                ratio.style.whiteSpace = WhiteSpace.Normal;
                container.Add(ratio);
            }
            if (background != null && background.fillMode != UiFillMode.Solid)
                container.Add(new Label("Gradient midpoint; verify native geometry and gradient in the scene."));
            if (background != null && background.ResolveShadow(theme).color.a > 0f)
                container.Add(new Label("Shadow configured; verify the native shadow in the scene."));

            return container;
        }

        public static UiButtonStateStyleData GetButtonState(UiButtonStyleData data, UiPreviewState state)
        {
            switch (state)
            {
                case UiPreviewState.Highlighted: return data.highlighted;
                case UiPreviewState.Pressed: return data.pressed;
                case UiPreviewState.Selected: return data.selected;
                case UiPreviewState.Disabled: return data.disabled;
                default: return data.normal;
            }
        }

        public static float Contrast(Color first, Color second)
        {
            float a = Luminance(first);
            float b = Luminance(second);
            return (Mathf.Max(a, b) + 0.05f) / (Mathf.Min(a, b) + 0.05f);
        }

        private static Color ReadableText(Color background) =>
            Contrast(background, Color.white) > Contrast(background, Color.black) ? Color.white : Color.black;

        private static float Luminance(Color color) =>
            0.2126f * Linear(color.r) + 0.7152f * Linear(color.g) + 0.0722f * Linear(color.b);

        private static float Linear(float channel)
        {
            channel = Mathf.Clamp01(channel);
            return channel <= 0.04045f ? channel / 12.92f : Mathf.Pow((channel + 0.055f) / 1.055f, 2.4f);
        }
    }
}
