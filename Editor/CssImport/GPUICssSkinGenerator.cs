using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    public sealed class GPUICssSkinGenerator
    {
        public GPUISkinPalette Generate(string css, string outputFolder)
        {
            EnsureFolder(outputFolder);

            GPUICssParser parser = new GPUICssParser();
            IReadOnlyList<GPUICssRule> rules = parser.Parse(css);
            Dictionary<string, string> variables = CollectVariables(rules);

            GPUIColorTokenSet colors = ScriptableObject.CreateInstance<GPUIColorTokenSet>();
            ApplyColorVariables(colors, variables);
            CreateAsset(colors, outputFolder, "CssColors.asset");

            GPUITypographySet typography = ScriptableObject.CreateInstance<GPUITypographySet>();
            ApplyTypographyVariables(typography, variables);
            CreateAsset(typography, outputFolder, "CssTypography.asset");

            GPUIShapeStyle defaultShape = CreateShapeFromVariables(variables);
            CreateAsset(defaultShape, outputFolder, "CssShape.asset");

            GPUITextSkin textSkin = ScriptableObject.CreateInstance<GPUITextSkin>();
            textSkin.typography = typography;
            textSkin.color = colors.text;
            textSkin.size = typography.bodySize;
            CreateAsset(textSkin, outputFolder, "CssText.asset");

            GPUIButtonSkin buttonSkin = ScriptableObject.CreateInstance<GPUIButtonSkin>();
            buttonSkin.backgroundShape = defaultShape;
            buttonSkin.textColors = StateColors(colors.text, colors.mutedText);
            buttonSkin.contentColors = buttonSkin.textColors;
            CreateAsset(buttonSkin, outputFolder, "CssButton.asset");

            GPUIInputSkin inputSkin = ScriptableObject.CreateInstance<GPUIInputSkin>();
            inputSkin.backgroundShape = defaultShape;
            inputSkin.text = textSkin;
            inputSkin.placeholderColor = new Color(colors.text.r, colors.text.g, colors.text.b, 0.45f);
            CreateAsset(inputSkin, outputFolder, "CssInput.asset");

            GPUIWindowSkin windowSkin = ScriptableObject.CreateInstance<GPUIWindowSkin>();
            windowSkin.backgroundShape = defaultShape;
            windowSkin.titleText = textSkin;
            CreateAsset(windowSkin, outputFolder, "CssWindow.asset");

            GPUISkinPalette palette = ScriptableObject.CreateInstance<GPUISkinPalette>();
            palette.colors = colors;
            palette.typography = typography;
            palette.defaultShape = defaultShape;
            palette.defaultText = textSkin;
            palette.defaultButton = buttonSkin;
            palette.defaultInput = inputSkin;
            palette.defaultWindow = windowSkin;
            CreateAsset(palette, outputFolder, "CssPalette.asset");

            GenerateClassSkins(rules, variables, outputFolder, typography, textSkin, buttonSkin, defaultShape);
            GenerateLayoutPresets(rules, variables, outputFolder);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return palette;
        }

        private static Dictionary<string, string> CollectVariables(IReadOnlyList<GPUICssRule> rules)
        {
            Dictionary<string, string> variables = new Dictionary<string, string>();
            for (int i = 0; i < rules.Count; i++)
            {
                if (rules[i].Selector != ":root")
                    continue;

                foreach (KeyValuePair<string, string> property in rules[i].Properties)
                {
                    if (property.Key.StartsWith("--"))
                        variables[property.Key] = property.Value;
                }
            }
            return variables;
        }

        private static void ApplyColorVariables(GPUIColorTokenSet colors, Dictionary<string, string> variables)
        {
            colors.primary = ReadColor(variables, "--color-primary", colors.primary);
            colors.secondary = ReadColor(variables, "--color-secondary", colors.secondary);
            colors.background = ReadColor(variables, "--color-background", colors.background);
            colors.surface = ReadColor(variables, "--color-surface", colors.surface);
            colors.text = ReadColor(variables, "--color-text", colors.text);
            colors.mutedText = ReadColor(variables, "--color-muted-text", colors.mutedText);
            colors.error = ReadColor(variables, "--color-error", colors.error);
            colors.success = ReadColor(variables, "--color-success", colors.success);
            colors.warning = ReadColor(variables, "--color-warning", colors.warning);
        }

        private static void ApplyTypographyVariables(GPUITypographySet typography, Dictionary<string, string> variables)
        {
            typography.bodySize = ReadPixels(variables, "--font-size-body", typography.bodySize);
            typography.headingSize = ReadPixels(variables, "--font-size-heading", typography.headingSize);
            typography.lineSpacing = ReadPixels(variables, "--line-height", typography.lineSpacing);
            typography.characterSpacing = ReadPixels(variables, "--letter-spacing", typography.characterSpacing);
        }

        private static GPUIShapeStyle CreateShapeFromVariables(Dictionary<string, string> variables)
        {
            GPUIShapeStyle shape = ScriptableObject.CreateInstance<GPUIShapeStyle>();
            float radius = ReadPixels(variables, "--radius-md", 8f);
            shape.cornerRadius = new Vector4(radius, radius, radius, radius);
            shape.fillColors = StateColors(ReadColor(variables, "--color-surface", new Color(0.15f, 0.17f, 0.2f, 1f)), Color.white);
            return shape;
        }

        private static void GenerateClassSkins(
            IReadOnlyList<GPUICssRule> rules,
            Dictionary<string, string> variables,
            string outputFolder,
            GPUITypographySet typography,
            GPUITextSkin defaultText,
            GPUIButtonSkin defaultButton,
            GPUIShapeStyle defaultShape)
        {
            for (int i = 0; i < rules.Count; i++)
            {
                GPUICssRule rule = rules[i];
                if (!rule.Selector.StartsWith("."))
                    continue;

                string name = SanitizeName(rule.Selector);
                GPUIShapeStyle shape = CreateShapeFromRule(rule, variables, outputFolder, name, defaultShape);
                CreateAsset(shape, outputFolder, name + ".shape.asset");

                GPUITextSkin text = CreateTextSkinFromRule(rule, variables, typography, defaultText);
                CreateAsset(text, outputFolder, name + ".text.asset");

                GPUIComponentSkin component = ScriptableObject.CreateInstance<GPUIComponentSkin>();
                component.backgroundShape = shape;
                CreateAsset(component, outputFolder, name + ".component.asset");

                GPUIButtonSkin button = ScriptableObject.CreateInstance<GPUIButtonSkin>();
                button.backgroundShape = shape;
                Color disabled = defaultButton != null ? defaultButton.textColors.disabled : new Color(text.color.r, text.color.g, text.color.b, 0.45f);
                button.textColors = StateColors(text.color, disabled);
                button.contentColors = button.textColors;
                CreateAsset(button, outputFolder, name + ".button.asset");
            }
        }

        private static GPUIShapeStyle CreateShapeFromRule(GPUICssRule rule, Dictionary<string, string> variables, string outputFolder, string name, GPUIShapeStyle fallback)
        {
            GPUIShapeStyle shape = ScriptableObject.CreateInstance<GPUIShapeStyle>();
            Color fallbackFill = fallback != null ? fallback.GetFillColor(GPUIState.Normal) : Color.white;
            Color fill = ReadColor(rule.Properties, variables, "background-color", fallbackFill);
            shape.fillColors = StateColors(fill, new Color(fill.r, fill.g, fill.b, Mathf.Min(fill.a, 0.45f)));
            float radius = ReadPixels(rule.Properties, variables, "border-radius", fallback != null ? fallback.cornerRadius.x : 0f);
            shape.cornerRadius = new Vector4(radius, radius, radius, radius);
            shape.cornerSegments = fallback != null ? fallback.cornerSegments : 8;

            float borderWidth = ReadPixels(rule.Properties, variables, "border-width", 0f);
            Color borderColor = ReadColor(rule.Properties, variables, "border-color", Color.clear);
            if (borderWidth > 0f && borderColor.a > 0f)
            {
                GPUIBorderStyle border = ScriptableObject.CreateInstance<GPUIBorderStyle>();
                border.thickness = borderWidth;
                border.colors = StateColors(borderColor, new Color(borderColor.r, borderColor.g, borderColor.b, Mathf.Min(borderColor.a, 0.35f)));
                CreateAsset(border, outputFolder, name + ".border.asset");
                shape.border = border;
            }

            GPUIShadowStyle shadow = CreateShadowFromRule(rule, variables);
            if (shadow != null)
            {
                CreateAsset(shadow, outputFolder, name + ".shadow.asset");
                shape.shadow = shadow;
            }

            return shape;
        }

        private static GPUITextSkin CreateTextSkinFromRule(GPUICssRule rule, Dictionary<string, string> variables, GPUITypographySet typography, GPUITextSkin fallback)
        {
            GPUITextSkin text = ScriptableObject.CreateInstance<GPUITextSkin>();
            text.typography = typography;
            text.color = ReadColor(rule.Properties, variables, "color", fallback != null ? fallback.color : Color.white);
            text.size = ReadPixels(rule.Properties, variables, "font-size", fallback != null ? fallback.size : typography.bodySize);
            text.style = ParseFontStyle(GetResolved(rule.Properties, variables, "font-weight"), fallback != null ? fallback.style : TMPro.FontStyles.Normal);
            return text;
        }

        private static GPUIShadowStyle CreateShadowFromRule(GPUICssRule rule, Dictionary<string, string> variables)
        {
            string value = GetResolved(rule.Properties, variables, "box-shadow");
            if (string.IsNullOrWhiteSpace(value) || value == "none")
                return null;

            string[] tokens = SplitWhitespaceRespectingParens(value);
            if (tokens.Length < 3)
                return null;

            GPUIShadowStyle shadow = ScriptableObject.CreateInstance<GPUIShadowStyle>();
            shadow.offset = new Vector2(ReadPixels(tokens[0], 0f), -ReadPixels(tokens[1], 0f));
            shadow.size = 0f;
            shadow.softness = ReadPixels(tokens[2], shadow.softness);
            if (tokens.Length > 3)
                shadow.color = TryParseColor(tokens[tokens.Length - 1], shadow.color);
            return shadow;
        }

        private static void GenerateLayoutPresets(IReadOnlyList<GPUICssRule> rules, Dictionary<string, string> variables, string outputFolder)
        {
            for (int i = 0; i < rules.Count; i++)
            {
                GPUICssRule rule = rules[i];
                if (!Has(rule, "display", "flex"))
                    continue;

                GPUILayoutPreset preset = ScriptableObject.CreateInstance<GPUILayoutPreset>();
                preset.direction = Has(rule, "flex-direction", "column") ? GPUIFlexDirection.Column : GPUIFlexDirection.Row;
                preset.wrap = Has(rule, "flex-wrap", "wrap") ? GPUIFlexWrap.Wrap : GPUIFlexWrap.NoWrap;
                preset.mainGap = ReadPixels(rule.Properties, variables, "gap", preset.mainGap);
                preset.crossGap = ReadPixels(rule.Properties, variables, "row-gap", preset.mainGap);
                preset.padding = ParseBoxOffset(GetResolved(rule.Properties, variables, "padding"));
                preset.mainAlignment = ParseMainAlignment(Get(rule, "justify-content"));
                preset.crossAlignment = ParseCrossAlignment(Get(rule, "align-items"), GPUICrossAlignment.Center);
                preset.lineAlignment = ParseCrossAlignment(Get(rule, "align-content"), GPUICrossAlignment.Start);

                string name = SanitizeName(rule.Selector);
                CreateAsset(preset, outputFolder, name + ".layout.asset");
            }
        }

        private static GPUIMainAlignment ParseMainAlignment(string value)
        {
            switch (value)
            {
                case "center":
                    return GPUIMainAlignment.Center;
                case "flex-end":
                case "end":
                    return GPUIMainAlignment.End;
                case "space-between":
                    return GPUIMainAlignment.SpaceBetween;
                case "space-around":
                    return GPUIMainAlignment.SpaceAround;
                case "space-evenly":
                    return GPUIMainAlignment.SpaceEvenly;
                default:
                    return GPUIMainAlignment.Start;
            }
        }

        private static GPUICrossAlignment ParseCrossAlignment(string value, GPUICrossAlignment fallback)
        {
            switch (value)
            {
                case "center":
                    return GPUICrossAlignment.Center;
                case "flex-end":
                case "end":
                    return GPUICrossAlignment.End;
                case "stretch":
                    return GPUICrossAlignment.Stretch;
                case "flex-start":
                case "start":
                    return GPUICrossAlignment.Start;
                default:
                    return fallback;
            }
        }

        private static GPUIStateColorSet StateColors(Color normal, Color disabled)
        {
            return new GPUIStateColorSet
            {
                normal = normal,
                hover = Lerp(normal, Color.white, 0.08f),
                pressed = Lerp(normal, Color.black, 0.12f),
                selected = Lerp(normal, Color.white, 0.14f),
                focused = Lerp(normal, Color.white, 0.14f),
                disabled = disabled,
                loading = normal,
                error = new Color(0.95f, 0.23f, 0.22f, 1f),
                success = new Color(0.22f, 0.72f, 0.42f, 1f),
                warning = new Color(0.95f, 0.68f, 0.2f, 1f)
            };
        }

        private static Color Lerp(Color a, Color b, float t)
        {
            return Color.Lerp(a, b, t);
        }

        private static Color ReadColor(Dictionary<string, string> values, string key, Color fallback)
        {
            string value;
            if (!values.TryGetValue(key, out value))
                return fallback;
            return TryParseColor(value, fallback);
        }

        private static Color ReadColor(Dictionary<string, string> values, Dictionary<string, string> variables, string key, Color fallback)
        {
            string value = GetResolved(values, variables, key);
            return string.IsNullOrEmpty(value) ? fallback : TryParseColor(value, fallback);
        }

        private static Color TryParseColor(string value, Color fallback)
        {
            if (string.IsNullOrEmpty(value))
                return fallback;

            value = value.Trim();
            if (value.StartsWith("var("))
                return fallback;
            if (ColorUtility.TryParseHtmlString(value, out Color parsed))
                return parsed;
            if (value.StartsWith("rgb(") || value.StartsWith("rgba("))
                return TryParseRgb(value, fallback);
            return fallback;
        }

        private static Color TryParseRgb(string value, Color fallback)
        {
            int start = value.IndexOf('(');
            int end = value.IndexOf(')');
            if (start < 0 || end <= start)
                return fallback;

            string[] parts = value.Substring(start + 1, end - start - 1).Split(',');
            if (parts.Length < 3)
                return fallback;

            float r;
            float g;
            float b;
            float a = 1f;
            if (!float.TryParse(parts[0].Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out r))
                return fallback;
            if (!float.TryParse(parts[1].Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out g))
                return fallback;
            if (!float.TryParse(parts[2].Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out b))
                return fallback;
            if (parts.Length > 3)
                float.TryParse(parts[3].Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out a);

            return new Color(Mathf.Clamp01(r / 255f), Mathf.Clamp01(g / 255f), Mathf.Clamp01(b / 255f), Mathf.Clamp01(a));
        }

        private static float ReadPixels(Dictionary<string, string> values, string key, float fallback)
        {
            string value;
            if (!values.TryGetValue(key, out value))
                return fallback;

            return ReadPixels(value, fallback);
        }

        private static float ReadPixels(Dictionary<string, string> values, Dictionary<string, string> variables, string key, float fallback)
        {
            return ReadPixels(GetResolved(values, variables, key), fallback);
        }

        private static float ReadPixels(string value, float fallback)
        {
            if (string.IsNullOrWhiteSpace(value))
                return fallback;

            value = value.Trim().Replace("px", string.Empty);
            float result;
            return float.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out result) ? result : fallback;
        }

        private static string GetResolved(Dictionary<string, string> values, Dictionary<string, string> variables, string key)
        {
            string value;
            if (!values.TryGetValue(key, out value))
                return string.Empty;

            value = value.Trim();
            if (!value.StartsWith("var("))
                return value;

            int start = value.IndexOf('(');
            int end = value.IndexOf(')');
            if (start < 0 || end <= start)
                return value;

            string variableName = value.Substring(start + 1, end - start - 1).Trim();
            string resolved;
            return variables.TryGetValue(variableName, out resolved) ? resolved : string.Empty;
        }

        private static TMPro.FontStyles ParseFontStyle(string value, TMPro.FontStyles fallback)
        {
            if (string.IsNullOrWhiteSpace(value))
                return fallback;

            value = value.Trim().ToLowerInvariant();
            return value == "bold" || value == "700" || value == "800" || value == "900" ? TMPro.FontStyles.Bold : TMPro.FontStyles.Normal;
        }

        private static RectOffset ParseBoxOffset(string value)
        {
            string[] tokens = SplitWhitespaceRespectingParens(value);
            if (tokens.Length == 0)
                return new RectOffset();

            int top = Mathf.RoundToInt(ReadPixels(tokens[0], 0f));
            int right = Mathf.RoundToInt(ReadPixels(tokens.Length > 1 ? tokens[1] : tokens[0], top));
            int bottom = Mathf.RoundToInt(ReadPixels(tokens.Length > 2 ? tokens[2] : tokens[0], top));
            int left = Mathf.RoundToInt(ReadPixels(tokens.Length > 3 ? tokens[3] : tokens.Length > 1 ? tokens[1] : tokens[0], right));
            return new RectOffset(left, right, top, bottom);
        }

        private static string[] SplitWhitespaceRespectingParens(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return new string[0];

            List<string> tokens = new List<string>();
            int depth = 0;
            int start = -1;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsWhiteSpace(c) && depth == 0)
                {
                    if (start >= 0)
                    {
                        tokens.Add(value.Substring(start, i - start));
                        start = -1;
                    }
                    continue;
                }

                if (start < 0)
                    start = i;

                if (c == '(')
                    depth++;
                else if (c == ')')
                    depth = Mathf.Max(0, depth - 1);
            }

            if (start >= 0)
                tokens.Add(value.Substring(start));
            return tokens.ToArray();
        }

        private static bool Has(GPUICssRule rule, string property, string value)
        {
            string actual = Get(rule, property);
            return actual == value;
        }

        private static string Get(GPUICssRule rule, string property)
        {
            string value;
            return rule.Properties.TryGetValue(property, out value) ? value.Trim() : string.Empty;
        }

        private static string SanitizeName(string selector)
        {
            string name = selector.Replace(".", string.Empty).Replace("#", string.Empty).Replace(":", string.Empty).Trim();
            if (string.IsNullOrEmpty(name))
                name = "CssPreset";
            foreach (char invalid in System.IO.Path.GetInvalidFileNameChars())
                name = name.Replace(invalid.ToString(), string.Empty);
            return name;
        }

        private static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder))
                return;

            string[] parts = folder.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        private static void CreateAsset(Object asset, string folder, string fileName)
        {
            string path = AssetDatabase.GenerateUniqueAssetPath(folder + "/" + fileName);
            AssetDatabase.CreateAsset(asset, path);
        }
    }
}
