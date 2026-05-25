using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace RedCorp.GPUI.Editor
{
    public sealed class GPUISkinPreviewElement : VisualElement
    {
        private readonly ScrollView scrollView;
        private readonly VisualElement content;
        private Object currentAsset;
        private GPUIState currentState;
        private bool showBackground = true;
        private float scale = 1f;

        public GPUISkinPreviewElement()
        {
            AddToClassList(GPUISkinPreviewStyles.Root);
            scrollView = new ScrollView(ScrollViewMode.Vertical);
            scrollView.style.flexGrow = 1f;
            content = new VisualElement();
            content.style.flexGrow = 1f;
            scrollView.Add(content);
            Add(scrollView);
        }

        public void SetTarget(Object asset, GPUIState state, bool background, float previewScale)
        {
            currentAsset = asset;
            currentState = state;
            showBackground = background;
            scale = Mathf.Clamp(previewScale, 0.5f, 2f);
            Rebuild();
        }

        public void Rebuild()
        {
            content.Clear();
            content.style.backgroundColor = showBackground ? new Color(0.09f, 0.1f, 0.12f, 1f) : Color.clear;
            content.style.scale = new Scale(new Vector3(scale, scale, 1f));
            content.style.transformOrigin = new TransformOrigin(new Length(0f), new Length(0f), 0f);

            if (currentAsset == null)
            {
                content.Add(GPUISkinPreviewStyles.HeaderLabel("Select a GPUI palette or skin"));
                content.Add(GPUISkinPreviewStyles.MutedLabel("The preview is editor-only and data-driven. Use the scene theme board for exact UGUI/TMP rendering."));
                return;
            }

            content.Add(GPUISkinPreviewStyles.HeaderLabel(currentAsset.name));

            if (currentAsset is GPUISkinPalette palette)
                BuildPalette(palette);
            else if (currentAsset is GPUIButtonSkin button)
                BuildButtonSkin(button);
            else if (currentAsset is GPUIInputSkin input)
                BuildInputSkin(input);
            else if (currentAsset is GPUIWindowSkin window)
                BuildWindowSkin(window);
            else if (currentAsset is GPUITextSkin text)
                BuildTextSkin(text);
            else if (currentAsset is GPUIComponentSkin component)
                BuildComponentSkin(component);
            else if (currentAsset is GPUIShapeStyle shape)
                BuildShapeStyle(shape);
            else if (currentAsset is GPUILayoutPreset layout)
                BuildLayoutPreset(layout);
            else if (currentAsset is GPUIColorTokenSet colors)
                BuildColorTokens(colors);
            else if (currentAsset is GPUITypographySet typography)
                BuildTypography(typography);
            else if (currentAsset is GPUIBorderStyle border)
                BuildBorder(border);
            else if (currentAsset is GPUIShadowStyle shadow)
                BuildShadow(shadow);
            else
                content.Add(GPUISkinPreviewStyles.MutedLabel("No preview available for this asset type."));
        }

        private void BuildPalette(GPUISkinPalette palette)
        {
            if (palette.colors != null)
                BuildColorTokens(palette.colors);
            if (palette.typography != null)
                BuildTypography(palette.typography);
            if (palette.defaultButton != null)
                BuildButtonSkin(palette.defaultButton);
            if (palette.defaultInput != null)
                BuildInputSkin(palette.defaultInput);
            if (palette.defaultWindow != null)
                BuildWindowSkin(palette.defaultWindow);
        }

        private void BuildColorTokens(GPUIColorTokenSet colors)
        {
            VisualElement section = Section("Colors");
            VisualElement grid = Row();
            AddSwatch(grid, "Background", colors.background);
            AddSwatch(grid, "Surface", colors.surface);
            AddSwatch(grid, "Primary", colors.primary);
            AddSwatch(grid, "Secondary", colors.secondary);
            AddSwatch(grid, "Text", colors.text);
            AddSwatch(grid, "Muted", colors.mutedText);
            AddSwatch(grid, "Error", colors.error);
            AddSwatch(grid, "Success", colors.success);
            AddSwatch(grid, "Warning", colors.warning);
            section.Add(grid);
            content.Add(section);
        }

        private void BuildTypography(GPUITypographySet typography)
        {
            VisualElement section = Section("Typography");
            section.Add(TextSample("Heading sample", typography.headingSize, typography.headingStyle, Color.white));
            section.Add(TextSample("Body sample text", typography.bodySize, typography.bodyStyle, new Color(0.82f, 0.86f, 0.92f, 1f)));
            section.Add(GPUISkinPreviewStyles.MutedLabel($"Line {typography.lineSpacing:0.#}  Character {typography.characterSpacing:0.#}"));
            content.Add(section);
        }

        private void BuildTextSkin(GPUITextSkin skin)
        {
            VisualElement section = Section("Text Skin");
            section.Add(TextSample("The quick brown fox", skin.size, skin.style, skin.color));
            if (skin.typography != null)
                section.Add(GPUISkinPreviewStyles.MutedLabel("Typography: " + skin.typography.name));
            content.Add(section);
        }

        private void BuildShapeStyle(GPUIShapeStyle style)
        {
            VisualElement section = Section("Shape Style");
            section.Add(ShapeCard(style, currentState, new Vector2(340f, 112f), "Shape"));
            content.Add(section);
        }

        private void BuildComponentSkin(GPUIComponentSkin skin)
        {
            VisualElement section = Section("Component Skin");
            VisualElement card = ShapeCard(skin.ResolveBackgroundShape(), currentState, new Vector2(360f, 116f), "Component");
            Label label = card.Q<Label>();
            if (label != null)
                label.style.color = skin.GetContentColor(currentState);
            section.Add(card);
            AddSwatch(section, "Content", skin.GetContentColor(currentState));
            content.Add(section);
        }

        private void BuildButtonSkin(GPUIButtonSkin skin)
        {
            VisualElement section = Section("Button States");
            VisualElement row = Row();
            AddButton(row, "Normal", skin, GPUIState.Normal);
            AddButton(row, "Hover", skin, GPUIState.Hover);
            AddButton(row, "Pressed", skin, GPUIState.Pressed);
            AddButton(row, "Selected", skin, GPUIState.Selected);
            AddButton(row, "Disabled", skin, GPUIState.Disabled);
            section.Add(row);
            content.Add(section);
        }

        private void BuildInputSkin(GPUIInputSkin skin)
        {
            VisualElement section = Section("Input Skin");
            VisualElement input = ShapeCard(skin.ResolveBackgroundShape(), currentState, new Vector2(390f, 48f), string.Empty);
            input.style.justifyContent = Justify.Center;

            Label placeholder = new Label("Input preview");
            placeholder.style.color = skin.GetPlaceholderColor();
            placeholder.style.unityTextAlign = TextAnchor.MiddleLeft;
            placeholder.style.marginLeft = 14f;
            placeholder.style.marginRight = 14f;
            ApplyTextSkin(placeholder, skin.ResolveTextSkin(), 15f);
            input.Add(placeholder);
            section.Add(input);
            content.Add(section);
        }

        private void BuildWindowSkin(GPUIWindowSkin skin)
        {
            VisualElement section = Section("Window Skin");
            VisualElement window = ShapeCard(skin.ResolveBackgroundShape(), currentState, new Vector2(420f, 190f), string.Empty);
            window.style.alignItems = Align.Stretch;
            window.style.paddingTop = 18f;
            window.style.paddingLeft = 18f;
            window.style.paddingRight = 18f;
            window.style.paddingBottom = 18f;

            Label title = new Label("Window Title");
            ApplyTextSkin(title, skin.ResolveTitleText(), 20f);
            title.style.unityTextAlign = TextAnchor.UpperLeft;
            window.Add(title);
            window.Add(GPUISkinPreviewStyles.MutedLabel("Window content preview"));

            GPUIShapeStyle backdrop = skin.ResolveBackdropShape();
            if (backdrop != null)
                window.Add(ShapeCard(backdrop, currentState, new Vector2(360f, 30f), "Backdrop"));

            section.Add(window);
            content.Add(section);
        }

        private void BuildLayoutPreset(GPUILayoutPreset preset)
        {
            VisualElement section = Section("Layout Preset");
            VisualElement board = new VisualElement();
            GPUISkinPreviewStyles.ApplyRoundedCard(board);
            board.style.width = 420f;
            board.style.minHeight = 150f;
            board.style.paddingTop = 18f;
            board.style.paddingRight = 18f;
            board.style.paddingBottom = 18f;
            board.style.paddingLeft = 18f;
            board.style.flexDirection = preset.direction == GPUIFlexDirection.Column ? FlexDirection.Column : FlexDirection.Row;
            board.style.flexWrap = preset.wrap == GPUIFlexWrap.Wrap ? Wrap.Wrap : Wrap.NoWrap;
            board.style.justifyContent = ToJustify(preset.mainAlignment);
            board.style.alignItems = ToAlign(preset.crossAlignment);

            for (int i = 0; i < 7; i++)
            {
                VisualElement item = new VisualElement();
                item.style.width = 54f + i % 3 * 14f;
                item.style.height = 30f + i % 2 * 10f;
                item.style.marginRight = preset.direction == GPUIFlexDirection.Row ? preset.mainGap : 0f;
                item.style.marginBottom = preset.direction == GPUIFlexDirection.Column ? preset.mainGap : preset.crossGap;
                item.style.backgroundColor = new Color(0.24f + i * 0.04f, 0.42f, 0.78f, 1f);
                item.style.borderTopLeftRadius = 6f;
                item.style.borderTopRightRadius = 6f;
                item.style.borderBottomLeftRadius = 6f;
                item.style.borderBottomRightRadius = 6f;
                board.Add(item);
            }

            section.Add(board);
            section.Add(GPUISkinPreviewStyles.MutedLabel($"{preset.direction}, {preset.wrap}, main gap {preset.mainGap:0.#}, cross gap {preset.crossGap:0.#}"));
            content.Add(section);
        }

        private void BuildBorder(GPUIBorderStyle border)
        {
            VisualElement section = Section("Border Style");
            VisualElement card = ShapeCard(null, currentState, new Vector2(320f, 96f), "Border");
            GPUISkinPreviewStyles.ApplyBorder(card, border, currentState);
            section.Add(card);
            content.Add(section);
        }

        private void BuildShadow(GPUIShadowStyle shadow)
        {
            VisualElement section = Section("Shadow Style");
            VisualElement card = new VisualElement();
            card.style.width = 340f;
            card.style.height = 132f;
            card.style.position = Position.Relative;
            AddShadow(card, shadow);
            VisualElement face = ShapeCard(null, currentState, new Vector2(260f, 72f), "Shadow");
            face.style.position = Position.Absolute;
            face.style.left = 38f;
            face.style.top = 26f;
            card.Add(face);
            section.Add(card);
            content.Add(section);
        }

        private VisualElement ShapeCard(GPUIShapeStyle style, GPUIState state, Vector2 size, string labelText)
        {
            VisualElement card = new VisualElement();
            card.style.width = size.x;
            card.style.height = size.y;
            card.style.position = Position.Relative;
            card.style.alignItems = Align.Center;
            card.style.justifyContent = Justify.Center;

            if (style != null && style.shadow != null)
                AddShadow(card, style.shadow);

            GPUISkinPreviewStyles.ApplyShape(card, style, state);
            if (!string.IsNullOrEmpty(labelText))
            {
                Label label = new Label(labelText);
                label.style.unityTextAlign = TextAnchor.MiddleCenter;
                label.style.color = Color.white;
                label.style.fontSize = 16f;
                card.Add(label);
            }

            return card;
        }

        private void AddButton(VisualElement parent, string label, GPUIButtonSkin skin, GPUIState state)
        {
            VisualElement button = ShapeCard(skin.ResolveBackgroundShape(), state, new Vector2(116f, 42f), label);
            Label text = button.Q<Label>();
            if (text != null)
                text.style.color = skin.GetTextColor(state);
            parent.Add(button);
        }

        private void AddSwatch(VisualElement parent, string name, Color color)
        {
            VisualElement item = new VisualElement();
            item.style.width = 92f;
            item.style.marginRight = 8f;
            item.style.marginBottom = 8f;

            VisualElement swatch = new VisualElement();
            swatch.AddToClassList(GPUISkinPreviewStyles.Swatch);
            swatch.style.backgroundColor = color;
            item.Add(swatch);

            Label label = new Label(name);
            label.AddToClassList(GPUISkinPreviewStyles.Muted);
            item.Add(label);
            parent.Add(item);
        }

        private VisualElement Section(string title)
        {
            VisualElement section = new VisualElement();
            section.AddToClassList(GPUISkinPreviewStyles.Section);
            section.Add(GPUISkinPreviewStyles.HeaderLabel(title));
            return section;
        }

        private static VisualElement Row()
        {
            VisualElement row = new VisualElement();
            row.AddToClassList(GPUISkinPreviewStyles.Row);
            return row;
        }

        private static Label TextSample(string text, float size, FontStyles styles, Color color)
        {
            Label label = new Label(text);
            label.style.fontSize = size;
            label.style.color = color;
            label.style.unityFontStyleAndWeight = (styles & FontStyles.Bold) != 0 ? FontStyle.Bold : FontStyle.Normal;
            label.style.unityTextAlign = TextAnchor.MiddleLeft;
            label.style.marginBottom = 6f;
            return label;
        }

        private static void ApplyTextSkin(Label label, GPUITextSkin skin, float fallbackSize)
        {
            if (skin == null)
            {
                label.style.fontSize = fallbackSize;
                return;
            }

            label.style.color = skin.color;
            label.style.fontSize = skin.size;
            label.style.unityFontStyleAndWeight = (skin.style & FontStyles.Bold) != 0 ? FontStyle.Bold : FontStyle.Normal;
        }

        private static void AddShadow(VisualElement parent, GPUIShadowStyle shadow)
        {
            VisualElement shadowElement = new VisualElement();
            shadowElement.style.position = Position.Absolute;
            shadowElement.style.left = 8f + shadow.offset.x;
            shadowElement.style.top = 8f - shadow.offset.y;
            shadowElement.style.right = 8f - shadow.offset.x;
            shadowElement.style.bottom = 8f + shadow.offset.y;
            shadowElement.style.backgroundColor = shadow.color;
            shadowElement.style.borderTopLeftRadius = shadow.size + shadow.softness;
            shadowElement.style.borderTopRightRadius = shadow.size + shadow.softness;
            shadowElement.style.borderBottomLeftRadius = shadow.size + shadow.softness;
            shadowElement.style.borderBottomRightRadius = shadow.size + shadow.softness;
            parent.Add(shadowElement);
        }

        private static Justify ToJustify(GPUIMainAlignment alignment)
        {
            switch (alignment)
            {
                case GPUIMainAlignment.Center:
                    return Justify.Center;
                case GPUIMainAlignment.End:
                    return Justify.FlexEnd;
                case GPUIMainAlignment.SpaceBetween:
                    return Justify.SpaceBetween;
                case GPUIMainAlignment.SpaceAround:
                    return Justify.SpaceAround;
                case GPUIMainAlignment.SpaceEvenly:
                    return Justify.SpaceEvenly;
                default:
                    return Justify.FlexStart;
            }
        }

        private static Align ToAlign(GPUICrossAlignment alignment)
        {
            switch (alignment)
            {
                case GPUICrossAlignment.Center:
                    return Align.Center;
                case GPUICrossAlignment.End:
                    return Align.FlexEnd;
                case GPUICrossAlignment.Stretch:
                    return Align.Stretch;
                default:
                    return Align.FlexStart;
            }
        }
    }
}
