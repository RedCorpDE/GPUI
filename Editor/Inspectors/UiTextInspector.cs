using RedCorp.GPUI.Runtime;
using UnityEditor;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiText)), CanEditMultipleObjects]
    public sealed class UiTextInspector : TMPro.EditorUtilities.TMP_EditorPanelUI
    {
        private bool nativeSettings = true;

        public override void OnInspectorGUI()
        {
            GPUIInspectorGUI.StyledComponent(serializedObject,
                "GPUI style owns the font, size, color, alignment and named TMP style. If this text is assigned to another GPUI control, edit that control's appearance instead. Native text content and extra settings remain below.");
            if (GPUIInspectorGUI.NativeSettings(ref nativeSettings, "TextMeshPro Text Settings"))
                base.OnInspectorGUI();
        }
    }
}
