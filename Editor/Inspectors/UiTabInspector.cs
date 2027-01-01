using RedCorp.GPUI.Runtime;
using UnityEditor;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiTab)), CanEditMultipleObjects]
    public sealed class UiTabInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            GPUIInspectorGUI.Section("GPUI Tab");
            GPUIInspectorGUI.Fields(serializedObject, "key", "panel", "selectedIndicator");
            serializedObject.ApplyModifiedProperties();
            if (!serializedObject.isEditingMultipleObjects && !((UiTab)target).HasValidConfiguration)
                EditorGUILayout.HelpBox("Assign a unique key, a panel and a non-raycastable indicator inside this tab button.", MessageType.Warning);
            EditorGUILayout.HelpBox("Use the Button inspector on this object for native navigation, click events and button styling.", MessageType.Info);
        }
    }
}
