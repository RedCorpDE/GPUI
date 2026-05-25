using System;
using System.Collections.Generic;
using TMPro;
using RedCorp.GPUI;
using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    public static class GPUIPaletteAssetFactory
    {
        public const string DefaultPaletteRoot = "Assets/GPUI/Palettes";

        private static readonly string[] SkinCategoryFolders =
        {
            "Text",
            "Images",
            "Surfaces",
            "Buttons",
            "Toggles",
            "Sliders",
            "Inputs",
            "Dropdowns",
            "ScrollViews",
            "Windows",
            "Feedback",
            "Custom"
        };

        public static GPUIPaletteAssetCreationResult CreatePaletteFolder(
            string rootFolder,
            string paletteName,
            GPUIPalette parent = null,
            bool seedTokenOverrides = true)
        {
            if (string.IsNullOrWhiteSpace(rootFolder))
            {
                rootFolder = DefaultPaletteRoot;
            }

            rootFolder = NormalizeAssetPath(rootFolder);
            if (!rootFolder.StartsWith("Assets", StringComparison.Ordinal))
            {
                throw new ArgumentException("Palette folders must be created inside the Assets folder.", nameof(rootFolder));
            }

            string sanitizedPaletteName = SanitizeAssetName(paletteName);
            EnsureFolder(rootFolder);

            string paletteFolder = AssetDatabase.GenerateUniqueAssetPath($"{rootFolder}/{sanitizedPaletteName}");
            EnsureFolder(paletteFolder);

            string tokensFolder = EnsureFolder($"{paletteFolder}/Tokens");
            string skinsFolder = EnsureFolder($"{paletteFolder}/Skins");
            string layoutFolder = EnsureFolder($"{paletteFolder}/Layout");

            foreach (string category in SkinCategoryFolders)
            {
                EnsureFolder($"{skinsFolder}/{category}");
            }

            GPUIColorTokens colors = CreateAsset<GPUIColorTokens>(
                $"{tokensFolder}/Colors.asset",
                asset => SeedColorTokens(asset, seedTokenOverrides));

            GPUIValueTokens values = CreateAsset<GPUIValueTokens>(
                $"{tokensFolder}/Values.asset",
                asset => SeedValueTokens(asset, seedTokenOverrides));

            GPUIShadowTokens shadows = CreateAsset<GPUIShadowTokens>(
                $"{tokensFolder}/Shadows.asset",
                asset => SeedShadowTokens(asset, seedTokenOverrides));

            GPUITypographyConfiguration typography = CreateAsset<GPUITypographyConfiguration>(
                $"{tokensFolder}/Typography.asset",
                asset => SeedTypographyTokens(asset, seedTokenOverrides));

            GPUICursorConfiguration cursor = CreateAsset<GPUICursorConfiguration>(
                $"{tokensFolder}/Cursors.asset",
                asset => SeedCursorTokens(asset, seedTokenOverrides));

            GPUIPalette palette = CreateAsset<GPUIPalette>(
                $"{paletteFolder}/{sanitizedPaletteName}.asset",
                asset =>
                {
                    asset.Parent = parent;
                    asset.Colors = colors;
                    asset.Values = values;
                    asset.Shadows = shadows;
                    asset.Typography = typography;
                    asset.Cursor = cursor;
                });

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            return new GPUIPaletteAssetCreationResult(
                palette,
                paletteFolder,
                tokensFolder,
                skinsFolder,
                layoutFolder);
        }

        private static T CreateAsset<T>(string path, Action<T> configure = null) where T : ScriptableObject
        {
            T asset = ScriptableObject.CreateInstance<T>();
            configure?.Invoke(asset);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void SeedColorTokens(GPUIColorTokens target, bool overrideValues)
        {
            target.Colors.Clear();
            foreach (GPUIColorToken token in Enum.GetValues(typeof(GPUIColorToken)))
            {
                target.Colors.Add(new GPUIColorTokenEntry
                {
                    Token = token,
                    Override = overrideValues,
                    Value = GetDefaultColor(token)
                });
            }
        }

        private static void SeedValueTokens(GPUIValueTokens target, bool overrideValues)
        {
            target.Values.Clear();
            foreach (GPUIFloatToken token in Enum.GetValues(typeof(GPUIFloatToken)))
            {
                target.Values.Add(new GPUIFloatTokenEntry
                {
                    Token = token,
                    Override = overrideValues,
                    Value = GetDefaultValue(token)
                });
            }
        }

        private static void SeedShadowTokens(GPUIShadowTokens target, bool overrideValues)
        {
            target.Shadows.Clear();
            foreach (GPUIShadowToken token in Enum.GetValues(typeof(GPUIShadowToken)))
            {
                target.Shadows.Add(new GPUIShadowTokenEntry
                {
                    Token = token,
                    Override = overrideValues,
                    Value = GetDefaultShadow(token)
                });
            }
        }

        private static void SeedTypographyTokens(GPUITypographyConfiguration target, bool overrideValues)
        {
            target.Typography.Clear();
            foreach (GPUITypographyToken token in Enum.GetValues(typeof(GPUITypographyToken)))
            {
                target.Typography.Add(new GPUITypographyTokenEntry
                {
                    Token = token,
                    Override = overrideValues,
                    Value = GetDefaultTypography(token)
                });
            }
        }

        private static void SeedCursorTokens(GPUICursorConfiguration target, bool overrideValues)
        {
            target.Cursors.Clear();
            foreach (GPUICursorToken token in Enum.GetValues(typeof(GPUICursorToken)))
            {
                target.Cursors.Add(new GPUICursorTokenEntry
                {
                    Token = token,
                    Override = overrideValues,
                    Value = new GPUICursorDefinition
                    {
                        Texture = null,
                        Hotspot = Vector2.zero,
                        Mode = CursorMode.Auto
                    }
                });
            }
        }

        private static Color GetDefaultColor(GPUIColorToken token)
        {
            switch (token)
            {
                case GPUIColorToken.CanvasBackground:
                    return new Color32(18, 20, 24, 255);
                case GPUIColorToken.SurfaceBase:
                    return new Color32(34, 37, 43, 255);
                case GPUIColorToken.SurfaceRaised:
                    return new Color32(44, 48, 56, 255);
                case GPUIColorToken.SurfaceOverlay:
                    return new Color32(55, 60, 70, 255);
                case GPUIColorToken.BorderSubtle:
                    return new Color32(72, 78, 88, 255);
                case GPUIColorToken.BorderStrong:
                    return new Color32(116, 126, 140, 255);
                case GPUIColorToken.Primary:
                    return new Color32(88, 166, 255, 255);
                case GPUIColorToken.PrimaryContrast:
                    return Color.white;
                case GPUIColorToken.Secondary:
                    return new Color32(112, 129, 158, 255);
                case GPUIColorToken.Accent:
                    return new Color32(124, 201, 151, 255);
                case GPUIColorToken.TextPrimary:
                case GPUIColorToken.IconPrimary:
                    return new Color32(240, 243, 248, 255);
                case GPUIColorToken.TextSecondary:
                    return new Color32(196, 203, 214, 255);
                case GPUIColorToken.TextMuted:
                case GPUIColorToken.IconMuted:
                    return new Color32(145, 154, 168, 255);
                case GPUIColorToken.TextDisabled:
                    return new Color32(100, 108, 120, 255);
                case GPUIColorToken.Info:
                    return new Color32(80, 176, 255, 255);
                case GPUIColorToken.Success:
                    return new Color32(91, 194, 123, 255);
                case GPUIColorToken.Warning:
                    return new Color32(245, 187, 86, 255);
                case GPUIColorToken.Error:
                    return new Color32(241, 91, 102, 255);
                case GPUIColorToken.Focus:
                    return new Color32(116, 194, 255, 255);
                case GPUIColorToken.ModalScrim:
                    return new Color32(0, 0, 0, 160);
                case GPUIColorToken.Shadow:
                    return new Color32(0, 0, 0, 115);
                default:
                    return Color.white;
            }
        }

        private static float GetDefaultValue(GPUIFloatToken token)
        {
            switch (token)
            {
                case GPUIFloatToken.SpacingXXS:
                    return 2f;
                case GPUIFloatToken.SpacingXS:
                    return 4f;
                case GPUIFloatToken.SpacingS:
                    return 8f;
                case GPUIFloatToken.SpacingM:
                    return 12f;
                case GPUIFloatToken.SpacingL:
                    return 16f;
                case GPUIFloatToken.SpacingXL:
                    return 24f;
                case GPUIFloatToken.SpacingXXL:
                    return 32f;
                case GPUIFloatToken.PaddingCompact:
                    return 8f;
                case GPUIFloatToken.PaddingStandard:
                    return 12f;
                case GPUIFloatToken.PaddingSpacious:
                    return 18f;
                case GPUIFloatToken.GapCompact:
                    return 6f;
                case GPUIFloatToken.GapStandard:
                    return 10f;
                case GPUIFloatToken.GapSpacious:
                    return 16f;
                case GPUIFloatToken.RadiusNone:
                    return 0f;
                case GPUIFloatToken.RadiusSmall:
                    return 4f;
                case GPUIFloatToken.RadiusMedium:
                    return 8f;
                case GPUIFloatToken.RadiusLarge:
                    return 14f;
                case GPUIFloatToken.RadiusPill:
                    return 999f;
                case GPUIFloatToken.BorderThin:
                    return 1f;
                case GPUIFloatToken.BorderStandard:
                    return 2f;
                case GPUIFloatToken.BorderStrong:
                    return 3f;
                case GPUIFloatToken.GridCellSmall:
                    return 48f;
                case GPUIFloatToken.GridCellStandard:
                    return 72f;
                case GPUIFloatToken.GridCellLarge:
                    return 96f;
                case GPUIFloatToken.ControlHeightCompact:
                    return 32f;
                case GPUIFloatToken.ControlHeightStandard:
                    return 40f;
                case GPUIFloatToken.ControlHeightLarge:
                    return 48f;
                default:
                    return 0f;
            }
        }

        private static GPUIShadowDefinition GetDefaultShadow(GPUIShadowToken token)
        {
            switch (token)
            {
                case GPUIShadowToken.Subtle:
                    return CreateShadow(true, 0f, -1f, 3f, 2f, 55);
                case GPUIShadowToken.Raised:
                    return CreateShadow(true, 0f, -3f, 8f, 5f, 75);
                case GPUIShadowToken.Overlay:
                    return CreateShadow(true, 0f, -5f, 16f, 10f, 95);
                case GPUIShadowToken.Modal:
                    return CreateShadow(true, 0f, -8f, 28f, 16f, 120);
                case GPUIShadowToken.Toast:
                    return CreateShadow(true, 0f, -4f, 18f, 12f, 105);
                default:
                    return CreateShadow(false, 0f, 0f, 0f, 0f, 0);
            }
        }

        private static GPUIShadowDefinition CreateShadow(
            bool enabled,
            float x,
            float y,
            float size,
            float softness,
            byte alpha)
        {
            return new GPUIShadowDefinition
            {
                Enabled = enabled,
                Color = new Color32(0, 0, 0, alpha),
                Offset = new Vector2(x, y),
                Size = size,
                Softness = softness
            };
        }

        private static GPUITypographyDefinition GetDefaultTypography(GPUITypographyToken token)
        {
            switch (token)
            {
                case GPUITypographyToken.Display:
                    return CreateTypography(32f, FontStyles.Bold, "Display");
                case GPUITypographyToken.HeadingLarge:
                    return CreateTypography(24f, FontStyles.Bold, "Heading Large");
                case GPUITypographyToken.HeadingMedium:
                    return CreateTypography(20f, FontStyles.Bold, "Heading Medium");
                case GPUITypographyToken.HeadingSmall:
                    return CreateTypography(17f, FontStyles.Bold, "Heading Small");
                case GPUITypographyToken.BodyEmphasis:
                    return CreateTypography(14f, FontStyles.Bold, "Body Emphasis");
                case GPUITypographyToken.Caption:
                    return CreateTypography(12f, FontStyles.Normal, "Caption");
                case GPUITypographyToken.ButtonLabel:
                    return CreateTypography(14f, FontStyles.Bold, "Button Label");
                case GPUITypographyToken.InputLabel:
                    return CreateTypography(12f, FontStyles.Normal, "Input Label");
                case GPUITypographyToken.InputValue:
                    return CreateTypography(14f, FontStyles.Normal, "Input Value");
                case GPUITypographyToken.Tooltip:
                    return CreateTypography(12f, FontStyles.Normal, "Tooltip");
                case GPUITypographyToken.HudNumber:
                    return CreateTypography(18f, FontStyles.Bold, "HUD Number");
                default:
                    return CreateTypography(14f, FontStyles.Normal, "Body");
            }
        }

        private static GPUITypographyDefinition CreateTypography(float size, FontStyles style, string styleName)
        {
            return new GPUITypographyDefinition
            {
                Font = null,
                StyleSheet = null,
                StyleName = styleName,
                Size = size,
                Style = style
            };
        }

        private static string EnsureFolder(string assetPath)
        {
            assetPath = NormalizeAssetPath(assetPath);
            string[] segments = assetPath.Split('/');
            if (segments.Length == 0 || segments[0] != "Assets")
            {
                throw new ArgumentException($"Asset folder path must start with Assets: {assetPath}", nameof(assetPath));
            }

            string current = "Assets";
            for (int i = 1; i < segments.Length; i++)
            {
                string next = $"{current}/{segments[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, segments[i]);
                }

                current = next;
            }

            return current;
        }

        private static string NormalizeAssetPath(string path)
        {
            return path.Replace('\\', '/').TrimEnd('/');
        }

        private static string SanitizeAssetName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "New Palette";
            }

            string sanitized = value.Trim();
            foreach (char invalid in System.IO.Path.GetInvalidFileNameChars())
            {
                sanitized = sanitized.Replace(invalid, '_');
            }

            return sanitized;
        }
    }

    public readonly struct GPUIPaletteAssetCreationResult
    {
        public GPUIPaletteAssetCreationResult(
            GPUIPalette palette,
            string paletteFolder,
            string tokensFolder,
            string skinsFolder,
            string layoutFolder)
        {
            Palette = palette;
            PaletteFolder = paletteFolder;
            TokensFolder = tokensFolder;
            SkinsFolder = skinsFolder;
            LayoutFolder = layoutFolder;
        }

        public GPUIPalette Palette { get; }
        public string PaletteFolder { get; }
        public string TokensFolder { get; }
        public string SkinsFolder { get; }
        public string LayoutFolder { get; }
    }
}
