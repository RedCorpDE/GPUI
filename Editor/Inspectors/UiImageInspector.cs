using RedCorp.GPUI.Runtime;
using UnityEditor;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiImage)), CanEditMultipleObjects]
    public sealed class UiImageInspector : UnityEditor.UI.ImageEditor
    {
        private bool nativeSettings = true;

        public override void OnInspectorGUI()
        {
            GPUIInspectorGUI.StyledComponent(serializedObject,
                "GPUI style owns tint, material and configured sprite references. If this image is assigned to another GPUI control, edit that control's appearance instead. Native image geometry and raycast settings remain below.");
            if (GPUIInspectorGUI.NativeSettings(ref nativeSettings, "Unity Image Settings"))
                base.OnInspectorGUI();
        }
    }
}
