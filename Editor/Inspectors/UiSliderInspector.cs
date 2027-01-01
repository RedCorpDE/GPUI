using RedCorp.GPUI.Runtime;
using UnityEditor;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiSlider)), CanEditMultipleObjects]
    public sealed class UiSliderInspector : UnityEditor.UI.SliderEditor
    {
        private bool nativeSettings = true;

        public override void OnInspectorGUI()
        {
            GPUIInspectorGUI.StyledComponent(serializedObject,
                "GPUI styles own the track, fill and handle appearance. Native range, value, direction, navigation and events remain available below.", "trackShape", "fillShape", "handleShape");
            if (GPUIInspectorGUI.NativeSettings(ref nativeSettings, "Unity Slider Settings"))
                base.OnInspectorGUI();
        }
    }
}
