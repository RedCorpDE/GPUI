using RedCorp.GPUI.Runtime;
using UnityEditor;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiModal))]
    public sealed class UiModalInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            UiModal modal = (UiModal)target;
            if (!modal.HasValidConfiguration)
            {
                EditorGUILayout.HelpBox("Use a host with two direct children: a background CanvasGroup and a stretched last-sibling overlay with an enabled, raycastable Graphic and CanvasGroup. Assign initial focus inside the overlay; fallback focus belongs to the background. The Modal Reference menu creates this starting hierarchy.", MessageType.Warning);
                return;
            }

            if (!modal.HasSupportedBackground)
            {
                EditorGUILayout.HelpBox("The background contains a CanvasGroup that ignores its parents or an active independently sorted Canvas. These can bypass the modal's native CanvasGroup. Close any background dropdown popup or disable/remove the independent sorting before opening.", MessageType.Warning);
                return;
            }

            EditorGUILayout.HelpBox("Keep the overlay inactive until Open is called. The modal owns this host only; use the opened/closed events to coordinate gameplay input or other canvases. Native cancel forwarding is optional on discrete owned buttons.", MessageType.Info);
        }
    }
}
