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
        private GPUICssImportReport report;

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
                report = null;
                return;
            }

            GPUICssSkinGenerator generator = new GPUICssSkinGenerator();
            report = generator.Analyze(source.text, outputFolder);
            preview = $"Source: {AssetDatabase.GetAssetPath(source)}\nOutput: {outputFolder}\n\n" + report.ToPreviewText();
        }

        private void Generate()
        {
            if (source == null)
                return;

            GPUICssSkinGenerator generator = new GPUICssSkinGenerator();
            GPUICssImportResult result = generator.GenerateWithReport(source.text, outputFolder);
            report = result.Report;
            preview = $"Generated from: {AssetDatabase.GetAssetPath(source)}\nOutput: {outputFolder}\n\n" + report.ToPreviewText();
            Selection.activeObject = result.Palette;
            EditorGUIUtility.PingObject(result.Palette);
        }
    }
}
