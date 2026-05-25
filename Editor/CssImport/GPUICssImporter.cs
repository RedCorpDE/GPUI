using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    public static class GPUICssImporter
    {
        private static readonly Regex CommentPattern = new Regex(@"/\*.*?\*/", RegexOptions.Singleline | RegexOptions.Compiled);
        private static readonly Regex RulePattern = new Regex(@"(?<selector>[^{}]+)\{(?<body>[^{}]+)\}", RegexOptions.Compiled);
        private static readonly Regex DeclarationPattern = new Regex(@"(?<name>[-A-Za-z0-9_]+)\s*:\s*(?<value>[^;{}]+)\s*;?", RegexOptions.Compiled);
        private static readonly Regex VariablePattern = new Regex(@"--([A-Za-z0-9_-]+)\s*:\s*([^;{}]+)\s*;", RegexOptions.Compiled);
        private static readonly Regex RgbPattern = new Regex(@"^rgba?\(([^)]+)\)$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public static GPUICssImportReport ImportVariables(GPUIPalette palette, string css, string source = "CSS")
        {
            GPUICssImportReport report = new GPUICssImportReport();
            if (palette == null || string.IsNullOrWhiteSpace(css))
                return report;

            EnsureTokenAssets(palette);

            string strippedCss = CommentPattern.Replace(css, string.Empty);
            MatchCollection matches = VariablePattern.Matches(strippedCss);
            for (int i = 0; i < matches.Count; i++)
            {
                string name = matches[i].Groups[1].Value.Trim();
                string rawValue = matches[i].Groups[2].Value.Trim();
                ImportVariable(palette, source, name, rawValue, report);
            }

            EditorUtility.SetDirty(palette);
            if (palette.Colors != null)
                EditorUtility.SetDirty(palette.Colors);
            if (palette.Values != null)
                EditorUtility.SetDirty(palette.Values);

            return report;
        }

        public static GPUICssImportReport ImportSelectorSkins(
            GPUIPalette palette,
            string css,
            IEnumerable<GPUICssSelectorSkinMapping> mappings,
            string source = "CSS")
        {
            GPUICssImportReport report = new GPUICssImportReport();
            if (palette == null || string.IsNullOrWhiteSpace(css) || mappings == null)
                return report;

            Dictionary<string, Dictionary<string, string>> rules = ParseRuleMap(css);
            foreach (GPUICssSelectorSkinMapping mapping in mappings)
            {
                if (mapping == null || string.IsNullOrWhiteSpace(mapping.Selector))
                    continue;

                string selector = mapping.Selector.Trim();
                if (!rules.TryGetValue(selector, out Dictionary<string, string> declarations))
                {
                    report.Add(new GPUICssImportEntry(
                        source,
                        selector,
                        string.Empty,
                        GPUICssImportMappingStatus.Unsupported,
                        GPUICssImportValueKind.Raw,
                        mapping.Kind.ToString(),
                        "Selector not found"));
                    continue;
                }

                GPUISkinAssetCreationResult result = GPUISkinAssetFactory.CreateSkin(
                    palette,
                    mapping.Kind,
                    string.IsNullOrWhiteSpace(mapping.SkinName) ? SanitizeSelectorName(selector) : mapping.SkinName,
                    mapping.BindAsDefault);

                ApplySkinDeclarations(result.Skin, declarations);
                if (mapping.SkinKey != null)
                {
                    result.Skin.SkinKey = mapping.SkinKey;
                    if (mapping.BindReplacement)
                        UpsertReplacement(palette, mapping.SkinKey, result.Skin);
                }

                EditorUtility.SetDirty(result.Skin);
                EditorUtility.SetDirty(palette);
                report.Add(new GPUICssImportEntry(
                    source,
                    selector,
                    string.Join("; ", DeclarationsToStrings(declarations)),
                    GPUICssImportMappingStatus.Mapped,
                    GPUICssImportValueKind.Raw,
                    mapping.Kind.ToString(),
                    result.Skin.GetType().Name,
                    result.AssetPath));
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return report;
        }

        public static GPUICssImportReport ImportLayoutPresets(GPUIPalette palette, string css, string source = "CSS")
        {
            GPUICssImportReport report = new GPUICssImportReport();
            if (palette == null || string.IsNullOrWhiteSpace(css))
                return report;

            string layoutFolder = EnsurePaletteSubfolder(palette, "Layout");
            Dictionary<string, Dictionary<string, string>> rules = ParseRuleMap(css);
            foreach (KeyValuePair<string, Dictionary<string, string>> rule in rules)
            {
                if (!IsSimpleClassSelector(rule.Key) || !TryBuildLayoutPreset(rule.Value, out GPUILayoutPreset preset))
                    continue;

                string assetPath = AssetDatabase.GenerateUniqueAssetPath($"{layoutFolder}/{SanitizeSelectorName(rule.Key)} Layout.asset");
                AssetDatabase.CreateAsset(preset, assetPath);
                report.Add(new GPUICssImportEntry(
                    source,
                    rule.Key,
                    string.Join("; ", DeclarationsToStrings(rule.Value)),
                    GPUICssImportMappingStatus.Mapped,
                    GPUICssImportValueKind.Raw,
                    nameof(GPUILayoutPreset),
                    preset.Mode.ToString(),
                    assetPath));
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return report;
        }

        private static void ImportVariable(GPUIPalette palette, string source, string name, string rawValue, GPUICssImportReport report)
        {
            if (TryMapColorToken(name, out GPUIColorToken colorToken))
            {
                if (TryParseColor(rawValue, out Color color))
                {
                    UpsertColor(palette.Colors, colorToken, color);
                    report.Add(new GPUICssImportEntry(
                        source,
                        name,
                        rawValue,
                        GPUICssImportMappingStatus.Mapped,
                        GPUICssImportValueKind.Color,
                        colorToken.ToString(),
                        ColorUtility.ToHtmlStringRGBA(color)));
                    return;
                }

                AddRawToken(palette, source, name, rawValue);
                report.Add(new GPUICssImportEntry(
                    source,
                    name,
                    rawValue,
                    GPUICssImportMappingStatus.Unsupported,
                    GPUICssImportValueKind.Color,
                    colorToken.ToString(),
                    string.Empty));
                return;
            }

            if (TryMapFloatToken(name, out GPUIFloatToken floatToken))
            {
                if (TryParseFloat(rawValue, out float value))
                {
                    UpsertFloat(palette.Values, floatToken, value);
                    report.Add(new GPUICssImportEntry(
                        source,
                        name,
                        rawValue,
                        GPUICssImportMappingStatus.Mapped,
                        GPUICssImportValueKind.Float,
                        floatToken.ToString(),
                        value.ToString(CultureInfo.InvariantCulture)));
                    return;
                }

                AddRawToken(palette, source, name, rawValue);
                report.Add(new GPUICssImportEntry(
                    source,
                    name,
                    rawValue,
                    GPUICssImportMappingStatus.Unsupported,
                    GPUICssImportValueKind.Float,
                    floatToken.ToString(),
                    string.Empty));
                return;
            }

            AddRawToken(palette, source, name, rawValue);
            report.Add(new GPUICssImportEntry(
                source,
                name,
                rawValue,
                GPUICssImportMappingStatus.Unmapped,
                GPUICssImportValueKind.Raw,
                string.Empty,
                rawValue));
        }

        private static void EnsureTokenAssets(GPUIPalette palette)
        {
            if (palette.Colors == null)
                palette.Colors = ScriptableObject.CreateInstance<GPUIColorTokens>();
            if (palette.Values == null)
                palette.Values = ScriptableObject.CreateInstance<GPUIValueTokens>();
        }

        private static bool TryMapColorToken(string variableName, out GPUIColorToken token)
        {
            return TryMapEnumToken(variableName, "color", out token);
        }

        private static bool TryMapFloatToken(string variableName, out GPUIFloatToken token)
        {
            return TryMapEnumToken(variableName, "value", out token) ||
                TryMapEnumToken(variableName, "float", out token) ||
                TryMapEnumToken(variableName, "space", out token) ||
                TryMapEnumToken(variableName, "layout", out token);
        }

        private static bool TryMapEnumToken<T>(string variableName, string domainPrefix, out T token)
            where T : struct, Enum
        {
            string normalized = NormalizeName(variableName);
            string trimmed = StripKnownPrefixes(normalized, domainPrefix);
            foreach (T candidate in Enum.GetValues(typeof(T)))
            {
                if (trimmed == NormalizeName(candidate.ToString()))
                {
                    token = candidate;
                    return true;
                }
            }

            token = default;
            return false;
        }

        private static string StripKnownPrefixes(string normalized, string domainPrefix)
        {
            string[] prefixes =
            {
                "gpui" + domainPrefix,
                "ui" + domainPrefix,
                domainPrefix,
                "gpui",
                "ui"
            };

            for (int i = 0; i < prefixes.Length; i++)
            {
                string prefix = prefixes[i];
                if (normalized.StartsWith(prefix, StringComparison.Ordinal) && normalized.Length > prefix.Length)
                    return normalized.Substring(prefix.Length);
            }

            return normalized;
        }

        private static string NormalizeName(string value)
        {
            StringBuilder builder = new StringBuilder(value.Length);
            for (int i = 0; i < value.Length; i++)
            {
                char character = value[i];
                if (char.IsLetterOrDigit(character))
                    builder.Append(char.ToLowerInvariant(character));
            }

            return builder.ToString();
        }

        private static bool TryParseColor(string rawValue, out Color color)
        {
            string value = rawValue.Trim();
            if (ColorUtility.TryParseHtmlString(value, out color))
                return true;

            Match match = RgbPattern.Match(value);
            if (!match.Success)
                return false;

            string[] parts = match.Groups[1].Value.Split(',');
            if (parts.Length < 3 || parts.Length > 4)
                return false;

            if (!TryParseRgbPart(parts[0], out float red) ||
                !TryParseRgbPart(parts[1], out float green) ||
                !TryParseRgbPart(parts[2], out float blue))
                return false;

            float alpha = 1f;
            if (parts.Length == 4 && !TryParseAlphaPart(parts[3], out alpha))
                return false;

            color = new Color(red, green, blue, alpha);
            return true;
        }

        private static bool TryParseRgbPart(string rawPart, out float value)
        {
            rawPart = rawPart.Trim();
            if (rawPart.EndsWith("%", StringComparison.Ordinal))
            {
                if (float.TryParse(rawPart.TrimEnd('%'), NumberStyles.Float, CultureInfo.InvariantCulture, out float percent))
                {
                    value = Mathf.Clamp01(percent / 100f);
                    return true;
                }

                value = 0f;
                return false;
            }

            if (float.TryParse(rawPart, NumberStyles.Float, CultureInfo.InvariantCulture, out float channel))
            {
                value = Mathf.Clamp01(channel / 255f);
                return true;
            }

            value = 0f;
            return false;
        }

        private static bool TryParseAlphaPart(string rawPart, out float value)
        {
            rawPart = rawPart.Trim();
            if (rawPart.EndsWith("%", StringComparison.Ordinal))
            {
                if (float.TryParse(rawPart.TrimEnd('%'), NumberStyles.Float, CultureInfo.InvariantCulture, out float percent))
                {
                    value = Mathf.Clamp01(percent / 100f);
                    return true;
                }

                value = 1f;
                return false;
            }

            return float.TryParse(rawPart, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private static bool TryParseFloat(string rawValue, out float value)
        {
            string normalized = rawValue.Trim().ToLowerInvariant();
            string[] suffixes = { "px", "pt", "rem", "em" };
            for (int i = 0; i < suffixes.Length; i++)
            {
                string suffix = suffixes[i];
                if (normalized.EndsWith(suffix, StringComparison.Ordinal))
                {
                    normalized = normalized.Substring(0, normalized.Length - suffix.Length).Trim();
                    break;
                }
            }

            return float.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private static void UpsertColor(GPUIColorTokens target, GPUIColorToken token, Color value)
        {
            for (int i = 0; i < target.Colors.Count; i++)
            {
                GPUIColorTokenEntry entry = target.Colors[i];
                if (entry.Token != token)
                    continue;

                entry.Override = true;
                entry.Value = value;
                target.Colors[i] = entry;
                return;
            }

            target.Colors.Add(new GPUIColorTokenEntry
            {
                Token = token,
                Override = true,
                Value = value
            });
        }

        private static void UpsertFloat(GPUIValueTokens target, GPUIFloatToken token, float value)
        {
            for (int i = 0; i < target.Values.Count; i++)
            {
                GPUIFloatTokenEntry entry = target.Values[i];
                if (entry.Token != token)
                    continue;

                entry.Override = true;
                entry.Value = value;
                target.Values[i] = entry;
                return;
            }

            target.Values.Add(new GPUIFloatTokenEntry
            {
                Token = token,
                Override = true,
                Value = value
            });
        }

        private static void AddRawToken(GPUIPalette palette, string source, string name, string rawValue)
        {
            palette.ImportedRawTokens.Add(new GPUIImportedRawToken
            {
                Source = source,
                Name = name,
                Value = rawValue
            });
        }

        private static Dictionary<string, Dictionary<string, string>> ParseRuleMap(string css)
        {
            Dictionary<string, Dictionary<string, string>> rules = new Dictionary<string, Dictionary<string, string>>();
            string strippedCss = CommentPattern.Replace(css, string.Empty);
            foreach (Match ruleMatch in RulePattern.Matches(strippedCss))
            {
                string selector = ruleMatch.Groups["selector"].Value.Trim();
                if (string.IsNullOrEmpty(selector))
                    continue;

                Dictionary<string, string> declarations = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (Match declarationMatch in DeclarationPattern.Matches(ruleMatch.Groups["body"].Value))
                {
                    declarations[declarationMatch.Groups["name"].Value.Trim()] = declarationMatch.Groups["value"].Value.Trim();
                }

                rules[selector] = declarations;
            }

            return rules;
        }

        private static IEnumerable<string> DeclarationsToStrings(Dictionary<string, string> declarations)
        {
            foreach (KeyValuePair<string, string> declaration in declarations)
                yield return declaration.Key + ": " + declaration.Value;
        }

        private static void ApplySkinDeclarations(GPUISkin skin, Dictionary<string, string> declarations)
        {
            GPUIVisualAppearanceData appearance = default;
            if (skin is GPUISurfaceSkin surfaceSkin)
                appearance = surfaceSkin.Appearance;
            if (skin is GPUISelectableSkin selectableSkin)
                appearance = selectableSkin.States.Normal;

            if (TryGetValue(declarations, "background-color", out string background) &&
                TryParseColorValue(background, out GPUIColorValue fill))
            {
                appearance.Background.Fill = fill;
            }

            if (TryGetValue(declarations, "color", out string color) &&
                TryParseColorValue(color, out GPUIColorValue detail))
            {
                appearance.Details.Text = detail;
                appearance.Details.Icon = detail;
                appearance.Details.Detail = detail;
            }

            if (TryGetValue(declarations, "border-radius", out string radius) &&
                TryParseFloatValue(radius, out GPUIFloatValue radiusValue))
            {
                appearance.Shape.Radius = radiusValue;
            }

            bool outlineEnabled = false;
            if (TryGetValue(declarations, "border-width", out string borderWidth) &&
                TryParseFloatValue(borderWidth, out GPUIFloatValue borderWidthValue))
            {
                appearance.Outline.Thickness = borderWidthValue;
                outlineEnabled = true;
            }

            if (TryGetValue(declarations, "border-color", out string borderColor) &&
                TryParseColorValue(borderColor, out GPUIColorValue borderColorValue))
            {
                appearance.Outline.Color = borderColorValue;
                outlineEnabled = true;
            }

            if (outlineEnabled)
                appearance.Outline.Enabled = true;

            if (skin is GPUISelectableSkin selectable)
            {
                GPUISelectableAppearanceData states = selectable.States;
                states.Normal = appearance;
                selectable.States = states;
            }
            else if (skin is GPUISurfaceSkin surface)
            {
                surface.Appearance = appearance;
            }
        }

        private static bool TryBuildLayoutPreset(Dictionary<string, string> declarations, out GPUILayoutPreset preset)
        {
            preset = null;
            if (!TryGetValue(declarations, "display", out string display))
                return false;

            display = display.Trim().ToLowerInvariant();
            if (display != "flex" && display != "grid")
                return false;

            preset = ScriptableObject.CreateInstance<GPUILayoutPreset>();
            if (display == "grid")
            {
                preset.Mode = GPUILayoutMode.Grid;
            }
            else
            {
                string direction = TryGetValue(declarations, "flex-direction", out string directionValue)
                    ? directionValue.Trim().ToLowerInvariant()
                    : "column";
                bool horizontal = direction == "row" || direction == "row-reverse";
                bool wrap = TryGetValue(declarations, "flex-wrap", out string wrapValue) &&
                    wrapValue.Trim().Equals("wrap", StringComparison.OrdinalIgnoreCase);
                preset.Mode = horizontal
                    ? wrap ? GPUILayoutMode.HorizontalWrap : GPUILayoutMode.Horizontal
                    : wrap ? GPUILayoutMode.VerticalWrap : GPUILayoutMode.Vertical;
            }

            if (TryGetValue(declarations, "align-items", out string alignItems))
                preset.CrossAlignment = ParseAlignment(alignItems, preset.CrossAlignment);

            if (TryGetValue(declarations, "gap", out string gap) && TryParseFloatValue(gap, out GPUIFloatValue gapValue))
            {
                preset.HorizontalSpacing = gapValue;
                preset.VerticalSpacing = gapValue;
            }

            if (TryGetValue(declarations, "column-gap", out string columnGap) && TryParseFloatValue(columnGap, out GPUIFloatValue columnGapValue))
                preset.HorizontalSpacing = columnGapValue;
            if (TryGetValue(declarations, "row-gap", out string rowGap) && TryParseFloatValue(rowGap, out GPUIFloatValue rowGapValue))
                preset.VerticalSpacing = rowGapValue;
            if (TryGetValue(declarations, "padding", out string padding) && TryParsePaddingValue(padding, out GPUIPaddingValue paddingValue))
                preset.Padding = paddingValue;
            if (TryGetValue(declarations, "width", out string width) && TryParseFloatValue(width, out GPUIFloatValue widthValue))
                preset.CellWidth = widthValue;
            if (TryGetValue(declarations, "height", out string height) && TryParseFloatValue(height, out GPUIFloatValue heightValue))
                preset.CellHeight = heightValue;

            return true;
        }

        private static GPUILayoutAlignment ParseAlignment(string value, GPUILayoutAlignment fallback)
        {
            switch (value.Trim().ToLowerInvariant())
            {
                case "center":
                    return GPUILayoutAlignment.Center;
                case "flex-end":
                case "end":
                    return GPUILayoutAlignment.End;
                case "stretch":
                    return GPUILayoutAlignment.Stretch;
                case "flex-start":
                case "start":
                    return GPUILayoutAlignment.Start;
                default:
                    return fallback;
            }
        }

        private static bool TryParseColorValue(string rawValue, out GPUIColorValue value)
        {
            if (TryParseColorTokenReference(rawValue, out GPUIColorToken token))
            {
                value = new GPUIColorValue
                {
                    Source = GPUITokenValueSource.PaletteToken,
                    Token = token
                };
                return true;
            }

            if (TryParseColor(rawValue, out Color color))
            {
                value = new GPUIColorValue
                {
                    Source = GPUITokenValueSource.Literal,
                    Literal = color
                };
                return true;
            }

            value = default;
            return false;
        }

        private static bool TryParseFloatValue(string rawValue, out GPUIFloatValue value)
        {
            if (TryParseFloatTokenReference(rawValue, out GPUIFloatToken token))
            {
                value = new GPUIFloatValue
                {
                    Source = GPUITokenValueSource.PaletteToken,
                    Token = token
                };
                return true;
            }

            if (TryParseFloat(rawValue, out float literal))
            {
                value = new GPUIFloatValue
                {
                    Source = GPUITokenValueSource.Literal,
                    Literal = literal
                };
                return true;
            }

            value = default;
            return false;
        }

        private static bool TryParsePaddingValue(string rawValue, out GPUIPaddingValue value)
        {
            if (TryParseFloatTokenReference(rawValue, out GPUIFloatToken token))
            {
                value = new GPUIPaddingValue
                {
                    Source = GPUITokenValueSource.PaletteToken,
                    Token = token
                };
                return true;
            }

            string[] parts = SplitWhitespaceRespectingParens(rawValue);
            if (parts.Length == 0 || parts.Length > 4)
            {
                value = default;
                return false;
            }

            if (!TryParseFloat(parts[0], out float top))
            {
                value = default;
                return false;
            }

            float right = top;
            float bottom = top;
            float left = top;

            if (parts.Length > 1 && !TryParseFloat(parts[1], out right))
            {
                value = default;
                return false;
            }

            if (parts.Length > 2 && !TryParseFloat(parts[2], out bottom))
            {
                value = default;
                return false;
            }

            if (parts.Length > 3 && !TryParseFloat(parts[3], out left))
            {
                value = default;
                return false;
            }

            if (parts.Length == 2)
                left = right;
            if (parts.Length == 3)
                left = right;

            value = new GPUIPaddingValue
            {
                Source = GPUITokenValueSource.Literal,
                Literal = new RectOffset(
                    Mathf.RoundToInt(left),
                    Mathf.RoundToInt(right),
                    Mathf.RoundToInt(top),
                    Mathf.RoundToInt(bottom))
            };
            return true;
        }

        private static bool TryParseColorTokenReference(string rawValue, out GPUIColorToken token)
        {
            return TryParseTokenReference(rawValue, TryMapColorToken, out token);
        }

        private static bool TryParseFloatTokenReference(string rawValue, out GPUIFloatToken token)
        {
            return TryParseTokenReference(rawValue, TryMapFloatToken, out token);
        }

        private static bool TryParseTokenReference<T>(string rawValue, TryMapToken<T> mapper, out T token)
        {
            string trimmed = rawValue.Trim();
            if (!trimmed.StartsWith("var(", StringComparison.OrdinalIgnoreCase) || !trimmed.EndsWith(")", StringComparison.Ordinal))
            {
                token = default;
                return false;
            }

            string variableName = trimmed.Substring(4, trimmed.Length - 5).Trim();
            if (variableName.StartsWith("--", StringComparison.Ordinal))
                variableName = variableName.Substring(2);

            return mapper(variableName, out token);
        }

        private static string[] SplitWhitespaceRespectingParens(string value)
        {
            List<string> tokens = new List<string>();
            int depth = 0;
            int start = -1;
            for (int i = 0; i < value.Length; i++)
            {
                char character = value[i];
                if (char.IsWhiteSpace(character) && depth == 0)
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
                if (character == '(')
                    depth++;
                else if (character == ')')
                    depth = Mathf.Max(0, depth - 1);
            }

            if (start >= 0)
                tokens.Add(value.Substring(start));
            return tokens.ToArray();
        }

        private static bool TryGetValue(Dictionary<string, string> declarations, string key, out string value)
        {
            return declarations.TryGetValue(key, out value);
        }

        private static bool IsSimpleClassSelector(string selector)
        {
            return selector.StartsWith(".", StringComparison.Ordinal) &&
                selector.IndexOfAny(new[] { ' ', ',', '#', ':' }) < 0;
        }

        private static void UpsertReplacement(GPUIPalette palette, GPUISkinKey key, GPUISkin skin)
        {
            for (int i = 0; i < palette.Replacements.Count; i++)
            {
                GPUISkinReplacementBinding binding = palette.Replacements[i];
                if (binding.Key != key)
                    continue;

                binding.Skin = skin;
                palette.Replacements[i] = binding;
                return;
            }

            palette.Replacements.Add(new GPUISkinReplacementBinding
            {
                Key = key,
                Skin = skin
            });
        }

        private static string EnsurePaletteSubfolder(GPUIPalette palette, string childFolder)
        {
            string palettePath = AssetDatabase.GetAssetPath(palette);
            if (string.IsNullOrEmpty(palettePath))
                throw new ArgumentException("Palette must be saved as an asset before CSS import can create assets.", nameof(palette));

            string paletteFolder = System.IO.Path.GetDirectoryName(palettePath)?.Replace('\\', '/');
            if (string.IsNullOrEmpty(paletteFolder))
                throw new ArgumentException("Could not resolve Palette folder.", nameof(palette));

            string folder = $"{paletteFolder}/{childFolder}";
            if (!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder(paletteFolder, childFolder);
            return folder;
        }

        private static string SanitizeSelectorName(string selector)
        {
            string sanitized = selector.Trim().TrimStart('.', '#').Replace('-', ' ');
            if (string.IsNullOrWhiteSpace(sanitized))
                sanitized = "CSS Imported";

            foreach (char invalid in System.IO.Path.GetInvalidFileNameChars())
                sanitized = sanitized.Replace(invalid, '_');

            return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(sanitized);
        }

        private delegate bool TryMapToken<T>(string variableName, out T token);
    }

    public sealed class GPUICssSelectorSkinMapping
    {
        public GPUICssSelectorSkinMapping(
            string selector,
            GPUISkinAssetKind kind,
            string skinName = null,
            bool bindAsDefault = false,
            GPUISkinKey skinKey = null,
            bool bindReplacement = false)
        {
            Selector = selector;
            Kind = kind;
            SkinName = skinName;
            BindAsDefault = bindAsDefault;
            SkinKey = skinKey;
            BindReplacement = bindReplacement;
        }

        public string Selector { get; }
        public GPUISkinAssetKind Kind { get; }
        public string SkinName { get; }
        public bool BindAsDefault { get; }
        public GPUISkinKey SkinKey { get; }
        public bool BindReplacement { get; }
    }
}
