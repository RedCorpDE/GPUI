using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiToolbar))]
    public sealed class UiToolbarInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            UiToolbar toolbar = (UiToolbar)target;
            if (!toolbar.HasValidRegions)
            {
                EditorGUILayout.HelpBox("Assign distinct direct children in Leading, Spacer, Trailing order. Spacer needs a LayoutElement. Use the Toolbar creation menu for a ready-to-edit hierarchy.", MessageType.Warning);
                return;
            }

            EditorGUILayout.HelpBox("Optional: list discrete native uGUI buttons in their visual order. Rebuild only their left/right navigation; vertical links and host focus are not changed. Do not list sliders or inputs.", MessageType.Info);
            if (!GUILayout.Button("Rebuild Button Navigation"))
                return;

            Button[] buttons = toolbar.GetComponentsInChildren<Button>(true);
            Undo.RecordObjects(buttons, "Rebuild GPUI Toolbar Navigation");
            if (!toolbar.RebuildNavigation())
            {
                EditorUtility.DisplayDialog("GPUI Toolbar", "Check the action order, duplicate or missing buttons, and that exit controls are outside the toolbar.", "OK");
                return;
            }

            foreach (Button button in buttons)
                PrefabUtility.RecordPrefabInstancePropertyModifications(button);
        }
    }
}
