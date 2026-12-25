using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiToastHost))]
    public sealed class UiToastHostInspector : UnityEditor.Editor
    {
        private string title = "Preview notification";
        private string description = "";
        private UiToastTone tone = UiToastTone.Info;
        private float duration = 5f;
        private bool dismissible = true;
        private string previewResult;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            UiToastHost host = (UiToastHost)target;
            if (!host.HasValidConfiguration)
            {
                EditorGUILayout.HelpBox("Assign an inactive direct-child Toast View with separate title, details, marker and dismiss button references. Temporarily activate the template to edit its existing controls, then deactivate it before play. Review visible/queue limits and duration. The Toast Host creation menu provides the real editable hierarchy.", MessageType.Warning);
                return;
            }

            EditorGUILayout.HelpBox("Messages are local to this host, not global. A queued notice starts timing when shown; zero duration is sticky and must be dismissible. The host never selects a new toast.", MessageType.Info);
            if (!Application.isPlaying)
                return;

            EditorGUILayout.LabelField("Visible / queued", $"{host.VisibleCount} / {host.QueuedCount}");
            title = EditorGUILayout.TextField("Preview title", title);
            description = EditorGUILayout.TextField("Preview details", description);
            tone = (UiToastTone)EditorGUILayout.EnumPopup("Tone", tone);
            duration = EditorGUILayout.FloatField("Duration seconds", duration);
            dismissible = EditorGUILayout.Toggle("Dismissible", dismissible);
            if (GUILayout.Button("Show Toast"))
            {
                previewResult = host.TryShow(title, description, tone, duration, dismissible, out long id)
                    ? $"Accepted notification {id}."
                    : "Not accepted. Check the message, duration, host state and queue capacity.";
            }
            if (GUILayout.Button("Clear Toasts"))
                host.Clear();
            if (!string.IsNullOrEmpty(previewResult))
                EditorGUILayout.HelpBox(previewResult, MessageType.None);
        }
    }
}
