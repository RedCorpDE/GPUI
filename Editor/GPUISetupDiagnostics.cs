using System;
using System.Collections.Generic;
using RedCorp.GPUI.Runtime;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem.UI;

namespace RedCorp.GPUI.Editor
{
    public static class GPUISetupDiagnostics
    {
        [MenuItem("Red Corp/Modular General Purpose UI Framework/Setup Diagnostics")]
        public static void Show()
        {
            EditorUtility.DisplayDialog("GPUI Setup Diagnostics", string.Join("\n\n", Describe()), "OK");
        }

        public static IReadOnlyList<string> Describe()
        {
            var messages = new List<string>();
            messages.Add($"Unity Editor: {Application.unityVersion}");
            messages.Add(DescribeAssembly("uGUI", typeof(Button)));
            messages.Add(DescribeAssembly("TMP", typeof(TMP_Text)));
            messages.Add(DescribeAssembly("Input System", typeof(InputSystemUIInputModule)));

            // Search assets without invoking a TMP settings accessor that may prompt
            // for import or construct missing resources.
            bool hasConfiguredFont = false;
            foreach (string guid in AssetDatabase.FindAssets("t:TMP_Settings"))
            {
                TMP_Settings settings = AssetDatabase.LoadAssetAtPath<TMP_Settings>(AssetDatabase.GUIDToAssetPath(guid));
                if (settings == null)
                    continue;

                var serialized = new SerializedObject(settings);
                SerializedProperty font = serialized.FindProperty("m_defaultFontAsset");
                if (font != null && font.objectReferenceValue != null)
                {
                    hasConfiguredFont = true;
                    break;
                }
            }

            messages.Add(hasConfiguredFont
                ? "TMP settings with a default font found."
                : "No TMP settings with a default font found. Use Window > TextMeshPro > Import TMP Essential Resources, or configure the project's TMP settings.");

#if ENABLE_INPUT_SYSTEM
            messages.Add("Input System is enabled. Use Input System Package (New) as Active Input Handling. GPUI creates the native Input System UI Input Module and preserves existing input mappings.");
#else
            messages.Add("Input System is installed but not enabled. Set Edit > Project Settings > Player > Active Input Handling to Input System Package (New), then restart Unity.");
#endif
            UnityEngine.EventSystems.EventSystem eventSystem = GPUIEditorCompatibility.FindEventSystem();
            if (eventSystem == null)
                messages.Add("No EventSystem in loaded scenes. Creating a scene control will add one with the Input System UI Input Module.");
            else
            {
                InputSystemUIInputModule module = eventSystem.GetComponent<InputSystemUIInputModule>();
                if (module == null)
                    messages.Add("Existing EventSystem has no Input System UI Input Module. Replace its input module explicitly and assign the project's UI actions; GPUI will not modify an existing host.");
                else if (!eventSystem.isActiveAndEnabled || !module.isActiveAndEnabled)
                    messages.Add("The existing EventSystem or Input System UI Input Module is disabled. Enable/configure it explicitly; GPUI will not create a duplicate.");
                else
                    messages.Add("An enabled EventSystem with Input System UI Input Module exists. Verify its Move, Submit, Cancel and Pointer actions.");
            }
            messages.Add("Use Create Starter Kit and Starter Gallery to verify import, rendered appearance and actual keyboard/pointer behavior. Diagnostics are not a player-build or accessibility certification.");
            return messages;
        }

        private static string DescribeAssembly(string label, Type type)
        {
            UnityEditor.PackageManager.PackageInfo package = UnityEditor.PackageManager.PackageInfo.FindForAssembly(type.Assembly);
            string installed = package != null ? $"{package.name} {package.version}" : "package version not resolved";
            return $"{label}: {type.Assembly.GetName().Name} ({installed})";
        }
    }
}
