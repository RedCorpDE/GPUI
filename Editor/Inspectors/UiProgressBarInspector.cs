using RedCorp.GPUI.Runtime;
using UnityEditor;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiProgressBar)), CanEditMultipleObjects]
    public sealed class UiProgressBarInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            GPUIInspectorGUI.Section("Progress");
            GPUIInspectorGUI.Field(serializedObject, "value");
            GPUIInspectorGUI.Style(serializedObject);
            GPUIInspectorGUI.References(serializedObject, "background", "fill", "fillRect", "label");
            serializedObject.ApplyModifiedProperties();
        }
    }
}
