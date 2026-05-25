using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(GPUISelectable), true)]
    public sealed class GPUISelectableEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            GPUIInspectorSections.DrawSerializedObject(serializedObject, target);
            serializedObject.ApplyModifiedProperties();

            GUILayout.Space(8f);
            GUILayout.Label("GPUI", EditorStyles.boldLabel);

            if (GUILayout.Button("Apply Skin Now"))
                ApplySkin();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Preview Normal"))
                Preview(GPUIState.Normal);
            if (GUILayout.Button("Preview Hover"))
                Preview(GPUIState.Hover);
            if (GUILayout.Button("Preview Pressed"))
                Preview(GPUIState.Pressed);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Preview Selected"))
                Preview(GPUIState.Selected);
            if (GUILayout.Button("Preview Disabled"))
                Preview(GPUIState.Disabled);
            GUILayout.EndHorizontal();
        }

        private void ApplySkin()
        {
            foreach (Object targetObject in targets)
            {
                if (targetObject is GPUISelectable selectable)
                {
                    Undo.RecordObject(selectable, "Apply GPUI Skin");
                    selectable.ApplySkin();
                    EditorUtility.SetDirty(selectable);
                }
            }
        }

        private void Preview(GPUIState state)
        {
            foreach (Object targetObject in targets)
            {
                if (targetObject is GPUISelectable selectable)
                {
                    Undo.RecordObject(selectable, "Preview GPUI State");
                    selectable.UsePreviewState = true;
                    selectable.PreviewState = state;
                    selectable.ApplySkin();
                    EditorUtility.SetDirty(selectable);
                }
            }
        }
    }
}
