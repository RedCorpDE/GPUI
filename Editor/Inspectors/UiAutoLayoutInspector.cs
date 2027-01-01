using RedCorp.GPUI.Runtime;
using UnityEditor;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiAutoLayout)), CanEditMultipleObjects]
    public sealed class UiAutoLayoutInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            GPUIInspectorGUI.Style(serializedObject);
            GPUIInspectorGUI.Section("Layout");
            GPUIInspectorGUI.Field(serializedObject, "m_Padding");
            GPUIInspectorGUI.Fields(serializedObject, "controlChildWidth", "controlChildHeight");

            GPUIInspectorGUI.Section("Resolved Layout");
            using (new EditorGUI.DisabledScope(true))
            {
                GPUIInspectorGUI.Fields(serializedObject, "direction", "gap", "m_ChildAlignment");
            }
            EditorGUILayout.HelpBox("Direction, gap and child alignment come from the selected GPUI style. Change those in the style asset or local style above.", MessageType.Info);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
