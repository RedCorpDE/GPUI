using System.IO;
using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    public sealed class GPUICssImportWizard : EditorWindow
    {
        private TextAsset source;
        private Vector2 scroll;
        private string outputFolder = "Assets/GPUI/Generated/CssTheme";
        private string preview = "Select a CSS file to preview supported rules.";

        [MenuItem("Tools/GPUI/CSS Import Wizard")]
        public static void Open()
        {
            GetWindow<GPUICssImportWizard>("GPUI CSS Import");
        }

        private void OnGUI()
        {
            EditorGUI.BeginChangeCheck();
            source = (TextAsset)EditorGUILayout.ObjectField("CSS Source", source, typeof(TextAsset), false);
            if (EditorGUI.EndChangeCheck())
                Preview();

            if (GUILayout.Button("Preview"))
                Preview();

            outputFolder = EditorGUILayout.TextField("Output Folder", outputFolder);

            using (new EditorGUI.DisabledScope(source == null || string.IsNullOrWhiteSpace(outputFolder) || !outputFolder.StartsWith("Assets/")))
            {
                if (GUILayout.Button("Generate GPUI Assets"))
                    Generate();
            }

            scroll = GUILayout.BeginScrollView(scroll);
            EditorGUILayout.TextArea(preview, GUILayout.ExpandHeight(true));
            GUILayout.EndScrollView();
        }

        private void Preview()
        {
            if (source == null)
            {
                preview = "Select a CSS file to preview supported rules.";
                return;
            }

            GPUICssParser parser = new GPUICssParser();
            System.Text.StringBuilder builder = new System.Text.StringBuilder();
            builder.AppendLine($"Source: {AssetDatabase.GetAssetPath(source)}");

            foreach (GPUICssRule rule in parser.Parse(source.text))
            {
                builder.AppendLine(rule.Selector);
                foreach (var property in rule.Properties)
                    builder.AppendLine($"  {property.Key}: {property.Value}");
            }

            preview = builder.ToString();
        }

        private void Generate()
        {
            if (source == null)
                return;

            GPUICssSkinGenerator generator = new GPUICssSkinGenerator();
            GPUISkinPalette palette = generator.Generate(source.text, outputFolder);
            Selection.activeObject = palette;
            EditorGUIUtility.PingObject(palette);
            Preview();
        }
    }
}
