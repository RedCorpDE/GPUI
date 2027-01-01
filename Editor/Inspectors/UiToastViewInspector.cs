using RedCorp.GPUI.Runtime;
using UnityEditor;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiToastView)), CanEditMultipleObjects]
    public sealed class UiToastViewInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            GPUIInspectorGUI.Section("GPUI Tone Colors");
            GPUIInspectorGUI.Fields(serializedObject, "infoColor", "successColor", "warningColor", "dangerColor");
            GPUIInspectorGUI.References(serializedObject, "title", "description", "toneMarker", "dismissButton");
            serializedObject.ApplyModifiedProperties();
            if (!serializedObject.isEditingMultipleObjects && !((UiToastView)target).HasValidConfiguration)
                EditorGUILayout.HelpBox("Assign distinct title, details, tone marker and dismiss button components inside the toast view.", MessageType.Warning);
        }
    }
}
