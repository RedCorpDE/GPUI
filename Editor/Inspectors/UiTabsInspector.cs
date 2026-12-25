using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiTabs))]
    public sealed class UiTabsInspector : UnityEditor.Editor
    {
        private string newKey;
        private string newLabel;
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            UiTabs tabs = (UiTabs)target;
            if (!tabs.HasValidConfiguration)
            {
                EditorGUILayout.HelpBox("Assign a direct Tab Bar before a direct Panel Host, then register every distinct panel once with its UiTab button, unique key and non-raycastable selected indicator. Use Settings Tabs Reference to start with a fully wired hierarchy.", MessageType.Warning);
                return;
            }

            EditorGUILayout.HelpBox("Native arrows navigate buttons; Submit/Click activates the selected tab. Changing tab keeps focus on its button and preserves the hidden panel objects. The host owns any external navigation and application data.", MessageType.Info);
            if (Application.isPlaying || tabs.SelectedTab == null)
                return;

            newKey = EditorGUILayout.TextField("New tab key", newKey ?? string.Empty);
            newLabel = EditorGUILayout.TextField("New tab label", newLabel ?? string.Empty);
            if (GUILayout.Button("Add Empty Tab"))
            {
                if (GPUITabsReferenceUtility.TryAddEmptyTab(tabs, newKey, newLabel, out string error))
                {
                    newKey = newLabel = string.Empty;
                    return;
                }
                EditorUtility.DisplayDialog("GPUI Tabs", error, "OK");
            }
            if (!GUILayout.Button("Apply Selected Tab to Hierarchy"))
                return;

            Transform[] hierarchy = tabs.GetComponentsInChildren<Transform>(true);
            Object[] objects = new Object[hierarchy.Length + 1];
            objects[0] = tabs;
            for (int i = 0; i < hierarchy.Length; i++)
                objects[i + 1] = hierarchy[i].gameObject;
            Undo.RecordObjects(objects, "Apply GPUI Tab Selection");
            if (tabs.TrySelect(tabs.SelectedTab))
            {
                foreach (Object item in objects)
                    PrefabUtility.RecordPrefabInstancePropertyModifications(item);
            }
        }
    }
}
