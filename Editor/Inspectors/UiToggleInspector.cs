using RedCorp.GPUI.Runtime;
using UnityEditor;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiToggle)), CanEditMultipleObjects]
    public sealed class UiToggleInspector : UnityEditor.UI.ToggleEditor
    {
        private bool nativeSettings = true;

        public override void OnInspectorGUI()
        {
            GPUIInspectorGUI.StyledComponent(serializedObject,
                "GPUI styles own the configured background, checkmark and label appearance. Native toggle value, group, navigation and events remain available below.", "background", "checkmark", "label");
            if (GPUIInspectorGUI.NativeSettings(ref nativeSettings, "Unity Toggle Settings"))
                base.OnInspectorGUI();
        }
    }
}
