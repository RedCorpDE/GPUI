using System;
using System.Collections.Generic;
using RedCorp.GPUI;
using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.ThemeStudio.Editor
{
    public sealed class GPUIThemeStudioAssetIndex
    {
        public GPUIThemeStudioAssetIndex(
            GPUIPalette palette,
            string palettePath,
            string paletteFolder,
            List<GPUISkin> skins,
            List<GPUISkinKey> skinKeys)
        {
            Palette = palette;
            PalettePath = palettePath;
            PaletteFolder = paletteFolder;
            Skins = skins;
            SkinKeys = skinKeys;
        }

        public GPUIPalette Palette { get; }
        public string PalettePath { get; }
        public string PaletteFolder { get; }
        public List<GPUISkin> Skins { get; }
        public List<GPUISkinKey> SkinKeys { get; }

        public List<GPUISkin> FilterSkins(string query)
        {
            List<GPUISkin> results = new List<GPUISkin>();
            for (int i = 0; i < Skins.Count; i++)
            {
                GPUISkin skin = Skins[i];
                if (MatchesSkin(skin, query))
                {
                    results.Add(skin);
                }
            }

            return results;
        }

        public List<GPUISkinKey> FilterSkinKeys(string query)
        {
            List<GPUISkinKey> results = new List<GPUISkinKey>();
            for (int i = 0; i < SkinKeys.Count; i++)
            {
                GPUISkinKey key = SkinKeys[i];
                if (MatchesSkinKey(key, query))
                {
                    results.Add(key);
                }
            }

            return results;
        }

        public static GPUIThemeStudioAssetIndex Build(GPUIPalette palette)
        {
            if (palette == null)
            {
                return new GPUIThemeStudioAssetIndex(null, string.Empty, string.Empty, new List<GPUISkin>(), new List<GPUISkinKey>());
            }

            string palettePath = AssetDatabase.GetAssetPath(palette);
            if (string.IsNullOrEmpty(palettePath))
            {
                return new GPUIThemeStudioAssetIndex(palette, string.Empty, string.Empty, new List<GPUISkin>(), new List<GPUISkinKey>());
            }

            string paletteFolder = System.IO.Path.GetDirectoryName(palettePath)?.Replace('\\', '/');
            if (string.IsNullOrEmpty(paletteFolder))
            {
                return new GPUIThemeStudioAssetIndex(palette, palettePath, string.Empty, new List<GPUISkin>(), new List<GPUISkinKey>());
            }

            List<GPUISkin> skins = new List<GPUISkin>();
            List<GPUISkinKey> skinKeys = new List<GPUISkinKey>();
            string[] guids = AssetDatabase.FindAssets(string.Empty, new[] { paletteFolder });

            for (int i = 0; i < guids.Length; i++)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guids[i]);
                ScriptableObject asset = AssetDatabase.LoadAssetAtPath<ScriptableObject>(assetPath);
                if (asset == null || asset == palette)
                {
                    continue;
                }

                if (asset is GPUISkin skin)
                {
                    skins.Add(skin);
                }
                else if (asset is GPUISkinKey skinKey)
                {
                    skinKeys.Add(skinKey);
                }
            }

            skins.Sort(CompareUnityObjectNames);
            skinKeys.Sort(CompareUnityObjectNames);

            return new GPUIThemeStudioAssetIndex(palette, palettePath, paletteFolder, skins, skinKeys);
        }

        private static int CompareUnityObjectNames(UnityEngine.Object left, UnityEngine.Object right)
        {
            return string.Compare(left != null ? left.name : string.Empty, right != null ? right.name : string.Empty, StringComparison.Ordinal);
        }

        private static bool MatchesSkin(GPUISkin skin, string query)
        {
            if (skin == null)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(query))
            {
                return true;
            }

            return Contains(skin.name, query) ||
                Contains(skin.GetType().Name, query) ||
                Contains(skin.SkinKey != null ? skin.SkinKey.name : string.Empty, query) ||
                Contains(skin.SkinKey != null ? skin.SkinKey.DisplayName : string.Empty, query) ||
                Contains(skin.SkinKey != null ? skin.SkinKey.Category : string.Empty, query);
        }

        private static bool MatchesSkinKey(GPUISkinKey key, string query)
        {
            if (key == null)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(query))
            {
                return true;
            }

            return Contains(key.name, query) ||
                Contains(key.DisplayName, query) ||
                Contains(key.Category, query) ||
                Contains(key.Description, query);
        }

        private static bool Contains(string value, string query)
        {
            return !string.IsNullOrEmpty(value) &&
                value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
