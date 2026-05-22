using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    public static class GPUISkinStudioAssetCreator
    {
        public static GPUISkinPalette CreatePalette(string folder)
        {
            EnsureFolder(folder);
            return GPUIDefaultAssetGenerator.CreateDefaultPalette(folder);
        }

        public static Object CreateSkin(GPUISkinStudioAssetKind kind, string folder, GPUIComponentSkin parent = null)
        {
            EnsureFolder(folder);
            Object asset = CreateAssetInstance(kind);
            if (asset == null)
                return null;

            if (asset is GPUIComponentSkin componentSkin)
            {
                componentSkin.inheritsFrom = parent;
                componentSkin.overrideContentColors = parent == null;
            }

            if (asset is GPUIButtonSkin buttonSkin)
                buttonSkin.overrideTextColors = parent == null;
            if (asset is GPUIInputSkin inputSkin)
                inputSkin.overridePlaceholderColor = parent == null;

            string fileName = "GPUI_" + GPUISkinStudioAssetIndex.GetGroupName(kind).Replace(" ", string.Empty) + ".asset";
            string path = AssetDatabase.GenerateUniqueAssetPath(folder.TrimEnd('/') + "/" + fileName);
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return asset;
        }

        public static Object Duplicate(Object source)
        {
            if (source == null)
                return null;

            string sourcePath = AssetDatabase.GetAssetPath(source);
            if (string.IsNullOrEmpty(sourcePath))
                return null;

            string copyPath = AssetDatabase.GenerateUniqueAssetPath(sourcePath);
            if (!AssetDatabase.CopyAsset(sourcePath, copyPath))
                return null;

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return AssetDatabase.LoadAssetAtPath<Object>(copyPath);
        }

        public static bool Delete(Object asset)
        {
            if (asset == null)
                return false;

            string path = AssetDatabase.GetAssetPath(asset);
            if (string.IsNullOrEmpty(path))
                return false;

            bool ok = EditorUtility.DisplayDialog("Delete GPUI Asset", $"Delete {asset.name}?", "Delete", "Cancel");
            if (!ok)
                return false;

            AssetDatabase.DeleteAsset(path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return true;
        }

        public static bool AssignAsPaletteDefault(GPUISkinPalette palette, Object asset)
        {
            if (palette == null || asset == null)
                return false;

            bool assigned = true;
            Undo.RecordObject(palette, "Assign GPUI Palette Default");
            if (asset is GPUIColorTokenSet colors)
                palette.colors = colors;
            else if (asset is GPUITypographySet typography)
                palette.typography = typography;
            else if (asset is GPUIShapeStyle shape)
                palette.defaultShape = shape;
            else if (asset is GPUITextSkin text)
                palette.defaultText = text;
            else if (asset is GPUIButtonSkin button)
                palette.defaultButton = button;
            else if (asset is GPUIInputSkin input)
                palette.defaultInput = input;
            else if (asset is GPUIWindowSkin window)
                palette.defaultWindow = window;
            else
                assigned = false;

            if (!assigned)
                return false;

            EditorUtility.SetDirty(palette);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return true;
        }

        public static string GroupFolder(string paletteFolder, GPUISkinStudioAssetKind kind)
        {
            string group = GPUISkinStudioAssetIndex.GetGroupName(kind).Replace(" ", string.Empty);
            return paletteFolder.TrimEnd('/') + "/" + group;
        }

        public static void EnsureFolder(string folder)
        {
            if (string.IsNullOrWhiteSpace(folder) || !folder.StartsWith("Assets/") && folder != "Assets")
                return;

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

        private static Object CreateAssetInstance(GPUISkinStudioAssetKind kind)
        {
            switch (kind)
            {
                case GPUISkinStudioAssetKind.Colors:
                    return ScriptableObject.CreateInstance<GPUIColorTokenSet>();
                case GPUISkinStudioAssetKind.Typography:
                    return ScriptableObject.CreateInstance<GPUITypographySet>();
                case GPUISkinStudioAssetKind.Shape:
                    return ScriptableObject.CreateInstance<GPUIShapeStyle>();
                case GPUISkinStudioAssetKind.Border:
                    return ScriptableObject.CreateInstance<GPUIBorderStyle>();
                case GPUISkinStudioAssetKind.Shadow:
                    return ScriptableObject.CreateInstance<GPUIShadowStyle>();
                case GPUISkinStudioAssetKind.ComponentSkin:
                    return ScriptableObject.CreateInstance<GPUIComponentSkin>();
                case GPUISkinStudioAssetKind.TextSkin:
                    return ScriptableObject.CreateInstance<GPUITextSkin>();
                case GPUISkinStudioAssetKind.ButtonSkin:
                    return ScriptableObject.CreateInstance<GPUIButtonSkin>();
                case GPUISkinStudioAssetKind.InputSkin:
                    return ScriptableObject.CreateInstance<GPUIInputSkin>();
                case GPUISkinStudioAssetKind.WindowSkin:
                    return ScriptableObject.CreateInstance<GPUIWindowSkin>();
                case GPUISkinStudioAssetKind.LayoutPreset:
                    return ScriptableObject.CreateInstance<GPUILayoutPreset>();
                default:
                    return null;
            }
        }
    }
}
