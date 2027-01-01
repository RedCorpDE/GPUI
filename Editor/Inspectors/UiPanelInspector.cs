using RedCorp.GPUI.Runtime;
using UnityEditor;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiPanel)), CanEditMultipleObjects]
    public sealed class UiPanelInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            GPUIInspectorGUI.StyledComponent(serializedObject,
                "The background shape renders the panel style. Assign an existing GPUI Rect Shape if needed.", "background");
        }
    }
}
