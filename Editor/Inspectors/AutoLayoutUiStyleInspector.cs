using RedCorp.GPUI.Runtime;
using UnityEditor;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(AutoLayoutUiStyle)), CanEditMultipleObjects]
    public sealed class AutoLayoutUiStyleInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            // Keep the base style identity and role properties available.
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));
            DrawPropertiesExcluding(serializedObject, "m_Script", "data");
            GPUIInspectorGUI.Section("Layout Style");
            UiAutoLayoutInspector.DrawLayoutStyle(serializedObject.FindProperty("data"));
            serializedObject.ApplyModifiedProperties();
        }
    }
}
