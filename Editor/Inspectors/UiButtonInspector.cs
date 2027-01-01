using RedCorp.GPUI.Runtime;
using UnityEditor;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiButton)), CanEditMultipleObjects]
    public sealed class UiButtonInspector : UnityEditor.UI.ButtonEditor
    {
        private bool nativeSettings = true;

        public override void OnInspectorGUI()
        {
            GPUIInspectorGUI.StyledComponent(serializedObject,
                "Use GPUI styles for visual states. Native interactability, navigation, transitions and click events remain available below.", "background", "label", "icon");
            if (GPUIInspectorGUI.NativeSettings(ref nativeSettings, "Unity Button Settings"))
                base.OnInspectorGUI();
        }
    }
}
