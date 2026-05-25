using System;
using RedCorp.GPUI;
using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    public static class GPUISkinAssetFactory
    {
        public static GPUISkinAssetCreationResult CreateSkin(
            GPUIPalette palette,
            GPUISkinAssetKind kind,
            string skinName,
            bool bindAsDefault = false)
        {
            if (palette == null)
            {
                throw new ArgumentNullException(nameof(palette));
            }

            string palettePath = AssetDatabase.GetAssetPath(palette);
            if (string.IsNullOrEmpty(palettePath))
            {
                throw new ArgumentException("Palette must be saved as an asset before Skin assets can be created.", nameof(palette));
            }

            string paletteFolder = System.IO.Path.GetDirectoryName(palettePath)?.Replace('\\', '/');
            if (string.IsNullOrEmpty(paletteFolder))
            {
                throw new ArgumentException("Could not resolve Palette folder.", nameof(palette));
            }

            string categoryFolder = EnsureFolder($"{paletteFolder}/Skins/{GetCategoryFolder(kind)}");
            string safeName = SanitizeAssetName(skinName);
            string assetPath = AssetDatabase.GenerateUniqueAssetPath($"{categoryFolder}/{safeName}.asset");

            GPUISkin skin = (GPUISkin)ScriptableObject.CreateInstance(GetSkinType(kind));
            GPUISkinPresetLibrary.ApplyStarterPreset(skin);
            AssetDatabase.CreateAsset(skin, assetPath);

            string defaultId = GetDefaultId(kind);
            if (bindAsDefault && !string.IsNullOrEmpty(defaultId))
            {
                SetDefaultBinding(palette, defaultId, skin);
                EditorUtility.SetDirty(palette);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            return new GPUISkinAssetCreationResult(skin, assetPath, defaultId);
        }

        public static string GetDefaultId(GPUISkinAssetKind kind)
        {
            switch (kind)
            {
                case GPUISkinAssetKind.Text:
                    return GPUIDefaultSkinIds.Text;
                case GPUISkinAssetKind.Image:
                    return GPUIDefaultSkinIds.Image;
                case GPUISkinAssetKind.Icon:
                    return GPUIDefaultSkinIds.Icon;
                case GPUISkinAssetKind.Surface:
                    return GPUIDefaultSkinIds.Surface;
                case GPUISkinAssetKind.Button:
                    return GPUIDefaultSkinIds.Button;
                case GPUISkinAssetKind.Toggle:
                    return GPUIDefaultSkinIds.Toggle;
                case GPUISkinAssetKind.Slider:
                    return GPUIDefaultSkinIds.Slider;
                case GPUISkinAssetKind.Input:
                    return GPUIDefaultSkinIds.Input;
                case GPUISkinAssetKind.Dropdown:
                    return GPUIDefaultSkinIds.Dropdown;
                case GPUISkinAssetKind.ScrollView:
                    return GPUIDefaultSkinIds.ScrollView;
                case GPUISkinAssetKind.Window:
                    return GPUIDefaultSkinIds.Window;
                case GPUISkinAssetKind.Tooltip:
                    return GPUIDefaultSkinIds.Tooltip;
                case GPUISkinAssetKind.Toast:
                    return GPUIDefaultSkinIds.Toast;
                case GPUISkinAssetKind.Badge:
                    return GPUIDefaultSkinIds.Badge;
                case GPUISkinAssetKind.Progress:
                    return GPUIDefaultSkinIds.Progress;
                default:
                    return string.Empty;
            }
        }

        private static Type GetSkinType(GPUISkinAssetKind kind)
        {
            switch (kind)
            {
                case GPUISkinAssetKind.Text:
                    return typeof(GPUITextSkin);
                case GPUISkinAssetKind.Image:
                    return typeof(GPUIImageSkin);
                case GPUISkinAssetKind.Icon:
                    return typeof(GPUIIconSkin);
                case GPUISkinAssetKind.Surface:
                    return typeof(GPUISurfaceSkin);
                case GPUISkinAssetKind.Button:
                    return typeof(GPUIButtonSkin);
                case GPUISkinAssetKind.Toggle:
                    return typeof(GPUIToggleSkin);
                case GPUISkinAssetKind.Slider:
                    return typeof(GPUISliderSkin);
                case GPUISkinAssetKind.Input:
                    return typeof(GPUIInputSkin);
                case GPUISkinAssetKind.Dropdown:
                    return typeof(GPUIDropdownSkin);
                case GPUISkinAssetKind.ScrollView:
                    return typeof(GPUIScrollViewSkin);
                case GPUISkinAssetKind.Window:
                    return typeof(GPUIWindowSkin);
                case GPUISkinAssetKind.Tooltip:
                    return typeof(GPUITooltipSkin);
                case GPUISkinAssetKind.Toast:
                    return typeof(GPUIToastSkin);
                case GPUISkinAssetKind.Badge:
                    return typeof(GPUIBadgeSkin);
                case GPUISkinAssetKind.Progress:
                    return typeof(GPUIProgressSkin);
                default:
                    throw new ArgumentOutOfRangeException(nameof(kind), kind, null);
            }
        }

        private static string GetCategoryFolder(GPUISkinAssetKind kind)
        {
            switch (kind)
            {
                case GPUISkinAssetKind.Text:
                    return "Text";
                case GPUISkinAssetKind.Image:
                case GPUISkinAssetKind.Icon:
                    return "Images";
                case GPUISkinAssetKind.Surface:
                    return "Surfaces";
                case GPUISkinAssetKind.Button:
                    return "Buttons";
                case GPUISkinAssetKind.Toggle:
                    return "Toggles";
                case GPUISkinAssetKind.Slider:
                    return "Sliders";
                case GPUISkinAssetKind.Input:
                    return "Inputs";
                case GPUISkinAssetKind.Dropdown:
                    return "Dropdowns";
                case GPUISkinAssetKind.ScrollView:
                    return "ScrollViews";
                case GPUISkinAssetKind.Window:
                    return "Windows";
                case GPUISkinAssetKind.Tooltip:
                case GPUISkinAssetKind.Toast:
                case GPUISkinAssetKind.Badge:
                case GPUISkinAssetKind.Progress:
                    return "Feedback";
                default:
                    return "Custom";
            }
        }

        private static void SetDefaultBinding(GPUIPalette palette, string defaultId, GPUISkin skin)
        {
            for (int i = 0; i < palette.Defaults.Bindings.Count; i++)
            {
                GPUIDefaultSkinBinding binding = palette.Defaults.Bindings[i];
                if (binding.DefaultId == defaultId)
                {
                    binding.Skin = skin;
                    palette.Defaults.Bindings[i] = binding;
                    return;
                }
            }

            palette.Defaults.Bindings.Add(new GPUIDefaultSkinBinding
            {
                DefaultId = defaultId,
                Skin = skin
            });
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

        private static string SanitizeAssetName(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "New Skin";
            }

            string sanitized = value.Trim();
            foreach (char invalid in System.IO.Path.GetInvalidFileNameChars())
            {
                sanitized = sanitized.Replace(invalid, '_');
            }

            return sanitized;
        }
    }

    public enum GPUISkinAssetKind
    {
        Text,
        Image,
        Icon,
        Surface,
        Button,
        Toggle,
        Slider,
        Input,
        Dropdown,
        ScrollView,
        Window,
        Tooltip,
        Toast,
        Badge,
        Progress
    }

    public readonly struct GPUISkinAssetCreationResult
    {
        public GPUISkinAssetCreationResult(GPUISkin skin, string assetPath, string defaultId)
        {
            Skin = skin;
            AssetPath = assetPath;
            DefaultId = defaultId;
        }

        public GPUISkin Skin { get; }
        public string AssetPath { get; }
        public string DefaultId { get; }
    }
}
