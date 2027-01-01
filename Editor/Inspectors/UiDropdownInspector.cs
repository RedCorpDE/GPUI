using RedCorp.GPUI.Runtime;
using UnityEditor;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiDropdown)), CanEditMultipleObjects]
    public sealed class UiDropdownInspector : TMPro.EditorUtilities.DropdownEditor
    {
        private bool nativeSettings = true;

        public override void OnInspectorGUI()
        {
            GPUIInspectorGUI.StyledComponent(serializedObject,
                "GPUI styles own the configured dropdown appearance, including caption and live item visuals. Edit native template, options, value, navigation and events below.", "background", "arrow", "itemBackground");
            if (GPUIInspectorGUI.NativeSettings(ref nativeSettings, "TextMeshPro Dropdown Settings"))
                base.OnInspectorGUI();
        }
    }
}
