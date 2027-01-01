using RedCorp.GPUI.Runtime;
using UnityEditor;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiInputField)), CanEditMultipleObjects]
    public sealed class UiInputFieldInspector : TMPro.EditorUtilities.TMP_InputFieldEditor
    {
        private bool nativeSettings = true;

        public override void OnInspectorGUI()
        {
            GPUIInspectorGUI.StyledComponent(serializedObject,
                "GPUI styles own the configured background, text, placeholder, caret and selection appearance. Edit native text content, validation, navigation and events below.", "background");
            if (GPUIInspectorGUI.NativeSettings(ref nativeSettings, "TextMeshPro Input Settings"))
                base.OnInspectorGUI();
        }
    }
}
