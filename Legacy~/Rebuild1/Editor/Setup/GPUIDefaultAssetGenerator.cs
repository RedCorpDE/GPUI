using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    public static class GPUIDefaultAssetGenerator
    {
        public static GPUISkinPalette CreateDefaultPalette(string outputFolder)
        {
            EnsureFolder(outputFolder);

            GPUIColorTokenSet colors = ScriptableObject.CreateInstance<GPUIColorTokenSet>();
            colors.background = new Color(0.08f, 0.09f, 0.1f, 1f);
            colors.surface = new Color(0.16f, 0.18f, 0.21f, 1f);
            colors.primary = new Color(0.2f, 0.45f, 0.95f, 1f);
            colors.text = Color.white;
            colors.mutedText = new Color(0.72f, 0.76f, 0.82f, 1f);
            CreateAsset(colors, outputFolder, "GPUI_Default_Colors.asset");

            GPUITypographySet typography = ScriptableObject.CreateInstance<GPUITypographySet>();
            typography.bodySize = 18f;
            typography.headingSize = 28f;
            CreateAsset(typography, outputFolder, "GPUI_Default_Typography.asset");

            GPUIShadowStyle shadow = ScriptableObject.CreateInstance<GPUIShadowStyle>();
            shadow.offset = new Vector2(0f, -6f);
            shadow.size = 2f;
            shadow.softness = 10f;
            shadow.color = new Color(0f, 0f, 0f, 0.28f);
            CreateAsset(shadow, outputFolder, "GPUI_Default_Shadow.asset");

            GPUIBorderStyle border = ScriptableObject.CreateInstance<GPUIBorderStyle>();
            border.thickness = 1f;
            border.colors = StateColors(new Color(1f, 1f, 1f, 0.14f), new Color(1f, 1f, 1f, 0.08f));
            CreateAsset(border, outputFolder, "GPUI_Default_Border.asset");

            GPUIShapeStyle shape = ScriptableObject.CreateInstance<GPUIShapeStyle>();
            shape.fillColors = StateColors(colors.surface, new Color(0.2f, 0.2f, 0.22f, 0.55f));
            shape.cornerRadius = new Vector4(8f, 8f, 8f, 8f);
            shape.cornerSegments = 8;
            shape.border = border;
            shape.shadow = shadow;
            CreateAsset(shape, outputFolder, "GPUI_Default_Shape.asset");

            GPUITextSkin text = ScriptableObject.CreateInstance<GPUITextSkin>();
            text.typography = typography;
            text.color = colors.text;
            text.size = typography.bodySize;
            CreateAsset(text, outputFolder, "GPUI_Default_Text.asset");

            GPUIButtonSkin button = ScriptableObject.CreateInstance<GPUIButtonSkin>();
            button.backgroundShape = shape;
            button.textColors = StateColors(colors.text, colors.mutedText);
            button.contentColors = button.textColors;
            CreateAsset(button, outputFolder, "GPUI_Default_Button.asset");

            GPUIInputSkin input = ScriptableObject.CreateInstance<GPUIInputSkin>();
            input.backgroundShape = shape;
            input.text = text;
            input.placeholderColor = new Color(colors.text.r, colors.text.g, colors.text.b, 0.45f);
            CreateAsset(input, outputFolder, "GPUI_Default_Input.asset");

            GPUIWindowSkin window = ScriptableObject.CreateInstance<GPUIWindowSkin>();
            window.backgroundShape = shape;
            window.titleText = text;
            CreateAsset(window, outputFolder, "GPUI_Default_Window.asset");

            GPUISkinPalette palette = ScriptableObject.CreateInstance<GPUISkinPalette>();
            palette.colors = colors;
            palette.typography = typography;
            palette.defaultShape = shape;
            palette.defaultText = text;
            palette.defaultButton = button;
            palette.defaultInput = input;
            palette.defaultWindow = window;
            CreateAsset(palette, outputFolder, "GPUI_Default_Palette.asset");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return palette;
        }

        private static GPUIStateColorSet StateColors(Color normal, Color disabled)
        {
            return new GPUIStateColorSet
            {
                normal = normal,
                hover = Color.Lerp(normal, Color.white, 0.08f),
                pressed = Color.Lerp(normal, Color.black, 0.14f),
                selected = Color.Lerp(normal, Color.white, 0.16f),
                focused = Color.Lerp(normal, Color.white, 0.16f),
                disabled = disabled,
                loading = Color.Lerp(normal, Color.white, 0.1f),
                error = new Color(0.95f, 0.23f, 0.22f, 1f),
                success = new Color(0.22f, 0.72f, 0.42f, 1f),
                warning = new Color(0.95f, 0.68f, 0.2f, 1f)
            };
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
            AssetDatabase.CreateAsset(asset, AssetDatabase.GenerateUniqueAssetPath(folder + "/" + fileName));
        }
    }
}
