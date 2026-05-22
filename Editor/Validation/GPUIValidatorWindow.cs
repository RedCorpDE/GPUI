using System.IO;
using UnityEditor;
using UnityEngine.EventSystems;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    public sealed class GPUIValidatorWindow : EditorWindow
    {
        private Vector2 scroll;
        private string report = "Run validation to inspect the package.";

        [MenuItem("Tools/GPUI/Validator")]
        public static void Open()
        {
            GetWindow<GPUIValidatorWindow>("GPUI Validator");
        }

        private void OnGUI()
        {
            if (GUILayout.Button("Run Package Validation"))
                report = RunValidation();
            if (GUILayout.Button("Validate Open Scene"))
                report = RunSceneValidation();

            scroll = GUILayout.BeginScrollView(scroll);
            EditorGUILayout.TextArea(report, GUILayout.ExpandHeight(true));
            GUILayout.EndScrollView();
        }

        private static string RunValidation()
        {
            string packageRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "../Packages/GPUI"));
            if (!Directory.Exists(packageRoot))
                packageRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "../Packages/com.redcorp.gpui"));

            int issues = 0;
            System.Text.StringBuilder builder = new System.Text.StringBuilder();
            builder.AppendLine("GPUI validation report");

            if (!Directory.Exists(packageRoot))
            {
                builder.AppendLine("Package root could not be located from the current project.");
                return builder.ToString();
            }

            string packageJsonPath = Path.Combine(packageRoot, "package.json");
            if (File.Exists(packageJsonPath))
            {
                string packageJson = File.ReadAllText(packageJsonPath);
                if (packageJson.Contains("https://") || packageJson.Contains("git+"))
                {
                    issues++;
                    builder.AppendLine("package.json contains a URL dependency. Base GPUI should use registry dependencies only.");
                }
            }

            if (issues == 0)
                builder.AppendLine("No package-level validation issues found.");
            else
                builder.AppendLine($"{issues} issue(s) found.");

            return builder.ToString();
        }

        private static string RunSceneValidation()
        {
            int issues = 0;
            System.Text.StringBuilder builder = new System.Text.StringBuilder();
            builder.AppendLine("GPUI scene validation report");

            if (Object.FindObjectOfType<EventSystem>() == null)
            {
                issues++;
                builder.AppendLine("Missing EventSystem. Use Tools/GPUI/Setup Wizard to create one.");
            }

            if (Object.FindObjectOfType<GPUICanvasRoot>() == null)
            {
                issues++;
                builder.AppendLine("Missing GPUICanvasRoot. Add it to the main UI canvas.");
            }

            GPUIComponent[] components = Object.FindObjectsOfType<GPUIComponent>(true);
            for (int i = 0; i < components.Length; i++)
            {
                if (components[i] != null && !components[i].ValidateReferences())
                {
                    issues++;
                    builder.AppendLine($"{components[i].name} has missing GPUI references.");
                }
            }

            GPUISelectable[] selectables = Object.FindObjectsOfType<GPUISelectable>(true);
            for (int i = 0; i < selectables.Length; i++)
            {
                if (selectables[i] != null && selectables[i].targetGraphic == null)
                {
                    issues++;
                    builder.AppendLine($"{selectables[i].name} has no target graphic.");
                }
            }

            if (issues == 0)
                builder.AppendLine("No scene validation issues found.");
            else
                builder.AppendLine($"{issues} issue(s) found.");

            return builder.ToString();
        }
    }
}
