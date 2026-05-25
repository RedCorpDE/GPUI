using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    public enum GPUISkinStudioAssetKind
    {
        Unknown,
        Palette,
        Colors,
        Typography,
        Shape,
        Border,
        Shadow,
        ComponentSkin,
        TextSkin,
        ButtonSkin,
        InputSkin,
        WindowSkin,
        LayoutPreset
    }

    public sealed class GPUISkinStudioAssetIndex
    {
        public static readonly GPUISkinStudioAssetKind[] CreatableKinds =
        {
            GPUISkinStudioAssetKind.Colors,
            GPUISkinStudioAssetKind.Typography,
            GPUISkinStudioAssetKind.Shape,
            GPUISkinStudioAssetKind.Border,
            GPUISkinStudioAssetKind.Shadow,
            GPUISkinStudioAssetKind.ComponentSkin,
            GPUISkinStudioAssetKind.TextSkin,
            GPUISkinStudioAssetKind.ButtonSkin,
            GPUISkinStudioAssetKind.InputSkin,
            GPUISkinStudioAssetKind.WindowSkin,
            GPUISkinStudioAssetKind.LayoutPreset
        };

        private readonly List<PaletteRecord> palettes = new List<PaletteRecord>();

        public IReadOnlyList<PaletteRecord> Palettes => palettes;

        public static GPUISkinStudioAssetIndex Build()
        {
            GPUISkinStudioAssetIndex index = new GPUISkinStudioAssetIndex();
            string[] guids = AssetDatabase.FindAssets("t:GPUISkinPalette");
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                GPUISkinPalette palette = AssetDatabase.LoadAssetAtPath<GPUISkinPalette>(path);
                if (palette == null)
                    continue;

                PaletteRecord record = new PaletteRecord(palette, path);
                index.PopulatePalette(record);
                index.palettes.Add(record);
            }

            index.palettes.Sort((a, b) => string.CompareOrdinal(a.DisplayName, b.DisplayName));
            return index;
        }

        public static GPUISkinStudioAssetKind GetKind(Object asset)
        {
            if (asset is GPUISkinPalette)
                return GPUISkinStudioAssetKind.Palette;
            if (asset is GPUIColorTokenSet)
                return GPUISkinStudioAssetKind.Colors;
            if (asset is GPUITypographySet)
                return GPUISkinStudioAssetKind.Typography;
            if (asset is GPUIShapeStyle)
                return GPUISkinStudioAssetKind.Shape;
            if (asset is GPUIBorderStyle)
                return GPUISkinStudioAssetKind.Border;
            if (asset is GPUIShadowStyle)
                return GPUISkinStudioAssetKind.Shadow;
            if (asset is GPUIButtonSkin)
                return GPUISkinStudioAssetKind.ButtonSkin;
            if (asset is GPUIInputSkin)
                return GPUISkinStudioAssetKind.InputSkin;
            if (asset is GPUIWindowSkin)
                return GPUISkinStudioAssetKind.WindowSkin;
            if (asset is GPUIComponentSkin)
                return GPUISkinStudioAssetKind.ComponentSkin;
            if (asset is GPUITextSkin)
                return GPUISkinStudioAssetKind.TextSkin;
            if (asset is GPUILayoutPreset)
                return GPUISkinStudioAssetKind.LayoutPreset;
            return GPUISkinStudioAssetKind.Unknown;
        }

        public static string GetGroupName(GPUISkinStudioAssetKind kind)
        {
            switch (kind)
            {
                case GPUISkinStudioAssetKind.Colors:
                    return "Colors";
                case GPUISkinStudioAssetKind.Typography:
                    return "Typography";
                case GPUISkinStudioAssetKind.Shape:
                    return "Shapes";
                case GPUISkinStudioAssetKind.Border:
                    return "Borders";
                case GPUISkinStudioAssetKind.Shadow:
                    return "Shadows";
                case GPUISkinStudioAssetKind.ComponentSkin:
                    return "Component Skins";
                case GPUISkinStudioAssetKind.TextSkin:
                    return "Text Skins";
                case GPUISkinStudioAssetKind.ButtonSkin:
                    return "Button Skins";
                case GPUISkinStudioAssetKind.InputSkin:
                    return "Input Skins";
                case GPUISkinStudioAssetKind.WindowSkin:
                    return "Window Skins";
                case GPUISkinStudioAssetKind.LayoutPreset:
                    return "Layout Presets";
                default:
                    return "Other";
            }
        }

        public static bool CanCreate(GPUISkinStudioAssetKind kind)
        {
            return kind != GPUISkinStudioAssetKind.Unknown && kind != GPUISkinStudioAssetKind.Palette;
        }

        private void PopulatePalette(PaletteRecord record)
        {
            AddDirectReferences(record);

            string[] guids = AssetDatabase.FindAssets(string.Empty, new[] { record.Folder });
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                Object asset = AssetDatabase.LoadAssetAtPath<Object>(path);
                GPUISkinStudioAssetKind kind = GetKind(asset);
                if (kind == GPUISkinStudioAssetKind.Unknown || kind == GPUISkinStudioAssetKind.Palette)
                    continue;

                record.AddAsset(asset, path, kind, false);
            }
        }

        private static void AddDirectReferences(PaletteRecord record)
        {
            GPUISkinPalette palette = record.Palette;
            AddDirect(record, palette.colors);
            AddDirect(record, palette.typography);
            AddDirect(record, palette.defaultShape);
            AddDirect(record, palette.defaultText);
            AddDirect(record, palette.defaultButton);
            AddDirect(record, palette.defaultInput);
            AddDirect(record, palette.defaultWindow);
        }

        private static void AddDirect(PaletteRecord record, Object asset)
        {
            if (asset == null)
                return;

            GPUISkinStudioAssetKind kind = GetKind(asset);
            if (kind == GPUISkinStudioAssetKind.Unknown)
                return;

            record.AddAsset(asset, AssetDatabase.GetAssetPath(asset), kind, true);
        }

        public sealed class PaletteRecord
        {
            private readonly Dictionary<GPUISkinStudioAssetKind, List<AssetRecord>> groups =
                new Dictionary<GPUISkinStudioAssetKind, List<AssetRecord>>();
            private readonly HashSet<string> paths = new HashSet<string>();

            public PaletteRecord(GPUISkinPalette palette, string path)
            {
                Palette = palette;
                Path = path;
                Folder = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
            }

            public GPUISkinPalette Palette { get; }
            public string Path { get; }
            public string Folder { get; }
            public string DisplayName => Palette != null ? Palette.name : "Missing Palette";
            public IReadOnlyDictionary<GPUISkinStudioAssetKind, List<AssetRecord>> Groups => groups;

            public void AddAsset(Object asset, string path, GPUISkinStudioAssetKind kind, bool directReference)
            {
                if (asset == null || string.IsNullOrEmpty(path))
                    return;

                string key = path + ":" + asset.GetEntityId();
                if (!paths.Add(key))
                    return;

                if (!groups.TryGetValue(kind, out List<AssetRecord> assets))
                {
                    assets = new List<AssetRecord>();
                    groups.Add(kind, assets);
                }

                assets.Add(new AssetRecord(asset, path, kind, directReference));
                assets.Sort((a, b) =>
                {
                    int direct = b.IsDirectReference.CompareTo(a.IsDirectReference);
                    return direct != 0 ? direct : string.CompareOrdinal(a.Asset.name, b.Asset.name);
                });
            }
        }

        public readonly struct AssetRecord
        {
            public AssetRecord(Object asset, string path, GPUISkinStudioAssetKind kind, bool directReference)
            {
                Asset = asset;
                Path = path;
                Kind = kind;
                IsDirectReference = directReference;
            }

            public Object Asset { get; }
            public string Path { get; }
            public GPUISkinStudioAssetKind Kind { get; }
            public bool IsDirectReference { get; }
        }
    }
}
