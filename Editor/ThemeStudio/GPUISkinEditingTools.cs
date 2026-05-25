using RedCorp.GPUI;
using RedCorp.GPUI.Editor;
using UnityEditor;

namespace RedCorp.GPUI.ThemeStudio.Editor
{
    public static class GPUISkinEditingTools
    {
        public static bool ResetToStarterPreset(GPUISkin skin)
        {
            if (skin == null)
            {
                return false;
            }

            Undo.RecordObject(skin, "Reset GPUI Skin Preset");
            GPUISkinPresetLibrary.ApplyStarterPreset(skin);
            EditorUtility.SetDirty(skin);
            AssetDatabase.SaveAssets();
            return true;
        }

        public static bool CopyNormalStateToAll(GPUISelectableSkin skin)
        {
            if (skin == null)
            {
                return false;
            }

            Undo.RecordObject(skin, "Copy GPUI Normal State");
            GPUISelectableAppearanceData states = skin.States;
            GPUIVisualAppearanceData normal = states.Normal;
            states.Highlighted = normal;
            states.Pressed = normal;
            states.Selected = normal;
            states.Disabled = normal;
            skin.States = states;
            EditorUtility.SetDirty(skin);
            AssetDatabase.SaveAssets();
            return true;
        }

        public static bool CopySelectableState(
            GPUISelectableSkin skin,
            GPUIThemeStudioPreviewState source,
            GPUIThemeStudioPreviewState target)
        {
            if (skin == null)
            {
                return false;
            }

            Undo.RecordObject(skin, "Copy GPUI Selectable State");
            GPUISelectableAppearanceData states = skin.States;
            GPUIVisualAppearanceData sourceAppearance = GetSelectableState(states, source);
            SetSelectableState(ref states, target, sourceAppearance);
            skin.States = states;
            EditorUtility.SetDirty(skin);
            AssetDatabase.SaveAssets();
            return true;
        }

        public static bool ApplySelectableStateColorTokens(
            GPUISelectableSkin skin,
            GPUIThemeStudioPreviewState state,
            GPUIColorToken fill,
            GPUIColorToken detail)
        {
            if (skin == null)
            {
                return false;
            }

            Undo.RecordObject(skin, "Apply GPUI State Tokens");
            GPUISelectableAppearanceData states = skin.States;
            GPUIVisualAppearanceData appearance = GetSelectableState(states, state);
            ApplyColorTokens(ref appearance, fill, detail);

            SetSelectableState(ref states, state, appearance);
            skin.States = states;
            EditorUtility.SetDirty(skin);
            AssetDatabase.SaveAssets();
            return true;
        }

        public static bool ApplySurfaceColorTokens(
            GPUISurfaceSkin skin,
            GPUIColorToken fill,
            GPUIColorToken detail)
        {
            if (skin == null)
            {
                return false;
            }

            Undo.RecordObject(skin, "Apply GPUI Surface Tokens");
            GPUIVisualAppearanceData appearance = skin.Appearance;
            ApplyColorTokens(ref appearance, fill, detail);
            skin.Appearance = appearance;
            EditorUtility.SetDirty(skin);
            AssetDatabase.SaveAssets();
            return true;
        }

        public static GPUIVisualAppearanceData GetSelectableState(
            GPUISelectableAppearanceData states,
            GPUIThemeStudioPreviewState state)
        {
            switch (state)
            {
                case GPUIThemeStudioPreviewState.Highlighted:
                    return states.Highlighted;
                case GPUIThemeStudioPreviewState.Pressed:
                    return states.Pressed;
                case GPUIThemeStudioPreviewState.Selected:
                    return states.Selected;
                case GPUIThemeStudioPreviewState.Disabled:
                    return states.Disabled;
                default:
                    return states.Normal;
            }
        }

        private static void SetSelectableState(
            ref GPUISelectableAppearanceData states,
            GPUIThemeStudioPreviewState state,
            GPUIVisualAppearanceData appearance)
        {
            switch (state)
            {
                case GPUIThemeStudioPreviewState.Highlighted:
                    states.Highlighted = appearance;
                    break;
                case GPUIThemeStudioPreviewState.Pressed:
                    states.Pressed = appearance;
                    break;
                case GPUIThemeStudioPreviewState.Selected:
                    states.Selected = appearance;
                    break;
                case GPUIThemeStudioPreviewState.Disabled:
                    states.Disabled = appearance;
                    break;
                default:
                    states.Normal = appearance;
                    break;
            }
        }

        private static void ApplyColorTokens(
            ref GPUIVisualAppearanceData appearance,
            GPUIColorToken fill,
            GPUIColorToken detail)
        {
            GPUIColorValue fillValue = ColorToken(fill);
            GPUIColorValue detailValue = ColorToken(detail);

            appearance.Background.Fill = fillValue;
            appearance.Details.Detail = detailValue;
            appearance.Details.Text = detailValue;
            appearance.Details.Icon = detailValue;
        }

        private static GPUIColorValue ColorToken(GPUIColorToken token)
        {
            return new GPUIColorValue
            {
                Source = GPUITokenValueSource.PaletteToken,
                Token = token,
                Literal = default
            };
        }
    }
}
