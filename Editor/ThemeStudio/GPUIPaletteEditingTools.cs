using RedCorp.GPUI;
using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.ThemeStudio.Editor
{
    public static class GPUIPaletteEditingTools
    {
        public static bool ApplyColorToken(
            GPUIPalette palette,
            GPUIColorToken token,
            Color value,
            bool enabled)
        {
            if (palette == null || palette.Colors == null)
            {
                return false;
            }

            Undo.RecordObject(palette.Colors, "Apply GPUI Color Token");
            for (int i = 0; i < palette.Colors.Colors.Count; i++)
            {
                GPUIColorTokenEntry entry = palette.Colors.Colors[i];
                if (entry.Token != token)
                {
                    continue;
                }

                entry.Override = enabled;
                entry.Value = value;
                palette.Colors.Colors[i] = entry;
                EditorUtility.SetDirty(palette.Colors);
                AssetDatabase.SaveAssets();
                return true;
            }

            palette.Colors.Colors.Add(new GPUIColorTokenEntry
            {
                Token = token,
                Override = enabled,
                Value = value
            });
            EditorUtility.SetDirty(palette.Colors);
            AssetDatabase.SaveAssets();
            return true;
        }
    }
}
