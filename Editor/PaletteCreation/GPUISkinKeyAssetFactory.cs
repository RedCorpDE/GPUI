using System;
using RedCorp.GPUI;
using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    public static class GPUISkinKeyAssetFactory
    {
        public static GPUISkinKey CreateSkinKey(
            GPUIPalette palette,
            string displayName,
            string category = "",
            string description = "")
        {
            string paletteFolder = GetPaletteFolder(palette);
            string keysFolder = EnsureFolder($"{paletteFolder}/SkinKeys");
            string safeName = SanitizeAssetName(displayName, "New Skin Key");
            string assetPath = AssetDatabase.GenerateUniqueAssetPath($"{keysFolder}/{safeName}.asset");

            GPUISkinKey key = ScriptableObject.CreateInstance<GPUISkinKey>();
            key.DisplayName = string.IsNullOrWhiteSpace(displayName) ? safeName : displayName.Trim();
            key.Category = category;
            key.Description = description;

            AssetDatabase.CreateAsset(key, assetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            return key;
        }

        public static void AssignSkinKey(GPUISkin skin, GPUISkinKey key)
        {
            if (skin == null)
            {
                throw new ArgumentNullException(nameof(skin));
            }

            skin.SkinKey = key;
            EditorUtility.SetDirty(skin);
            AssetDatabase.SaveAssets();
        }

        public static void SetReplacementBinding(GPUIPalette palette, GPUISkinKey key, GPUISkin skin)
        {
            if (palette == null)
            {
                throw new ArgumentNullException(nameof(palette));
            }

            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }

            for (int i = 0; i < palette.Replacements.Count; i++)
            {
                GPUISkinReplacementBinding binding = palette.Replacements[i];
                if (binding.Key == key)
                {
                    binding.Skin = skin;
                    palette.Replacements[i] = binding;
                    EditorUtility.SetDirty(palette);
                    AssetDatabase.SaveAssets();
                    return;
                }
            }

            palette.Replacements.Add(new GPUISkinReplacementBinding
            {
                Key = key,
                Skin = skin
            });
            EditorUtility.SetDirty(palette);
            AssetDatabase.SaveAssets();
        }

        public static GPUISkinAssetCreationResult CreateSkinVariant(
            GPUIPalette palette,
            GPUISkin sourceSkin,
            string variantName,
            GPUISkinKey key = null,
            bool bindAsReplacement = false)
        {
            if (sourceSkin == null)
            {
                throw new ArgumentNullException(nameof(sourceSkin));
            }

            string paletteFolder = GetPaletteFolder(palette);
            string categoryFolder = EnsureFolder($"{paletteFolder}/Skins/{GetCategoryFolder(sourceSkin)}");
            string safeName = SanitizeAssetName(variantName, $"{sourceSkin.name} Variant");
            string assetPath = AssetDatabase.GenerateUniqueAssetPath($"{categoryFolder}/{safeName}.asset");

            GPUISkin variant = UnityEngine.Object.Instantiate(sourceSkin);
            variant.name = safeName;
            variant.SkinKey = key != null ? key : sourceSkin.SkinKey;

            AssetDatabase.CreateAsset(variant, assetPath);

            if (bindAsReplacement && variant.SkinKey != null)
            {
                SetReplacementBinding(palette, variant.SkinKey, variant);
            }
            else
            {
                AssetDatabase.SaveAssets();
            }

            AssetDatabase.Refresh();
            return new GPUISkinAssetCreationResult(variant, assetPath, string.Empty);
        }

        private static string GetPaletteFolder(GPUIPalette palette)
        {
            if (palette == null)
            {
                throw new ArgumentNullException(nameof(palette));
            }

            string palettePath = AssetDatabase.GetAssetPath(palette);
            if (string.IsNullOrEmpty(palettePath))
            {
                throw new ArgumentException("Palette must be saved as an asset before managed GPUI assets can be created.", nameof(palette));
            }

            string paletteFolder = System.IO.Path.GetDirectoryName(palettePath)?.Replace('\\', '/');
            if (string.IsNullOrEmpty(paletteFolder))
            {
                throw new ArgumentException("Could not resolve Palette folder.", nameof(palette));
            }

            return paletteFolder;
        }

        private static string GetCategoryFolder(GPUISkin skin)
        {
            if (skin is GPUITextSkin)
                return "Text";
            if (skin is GPUIImageSkin || skin is GPUIIconSkin)
                return "Images";
            if (skin is GPUIButtonSkin)
                return "Buttons";
            if (skin is GPUIToggleSkin)
                return "Toggles";
            if (skin is GPUISliderSkin)
                return "Sliders";
            if (skin is GPUIInputSkin)
                return "Inputs";
            if (skin is GPUIDropdownSkin)
                return "Dropdowns";
            if (skin is GPUIScrollViewSkin)
                return "ScrollViews";
            if (skin is GPUIWindowSkin)
                return "Windows";
            if (skin is GPUITooltipSkin || skin is GPUIToastSkin || skin is GPUIBadgeSkin || skin is GPUIProgressSkin)
                return "Feedback";
            if (skin is GPUISurfaceSkin)
                return "Surfaces";

            return "Custom";
        }

        private static string EnsureFolder(string assetPath)
        {
            assetPath = assetPath.Replace('\\', '/').TrimEnd('/');
            string[] segments = assetPath.Split('/');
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

        private static string SanitizeAssetName(string value, string fallback)
        {
            string sanitized = string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
            foreach (char invalid in System.IO.Path.GetInvalidFileNameChars())
            {
                sanitized = sanitized.Replace(invalid, '_');
            }

            return sanitized;
        }
    }
}
