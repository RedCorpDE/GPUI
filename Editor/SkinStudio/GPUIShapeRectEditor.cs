using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(GPUIShapeRect))]
    [CanEditMultipleObjects]
    public sealed class GPUIShapeRectEditor : UnityEditor.Editor
    {
        private SerializedProperty style;
        private SerializedProperty state;

        private void OnEnable()
        {
            style = serializedObject.FindProperty("style");
            state = serializedObject.FindProperty("state");
        }

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            EditorGUILayout.Space(8f);
            EditorGUILayout.LabelField("State Preview", EditorStyles.boldLabel);

            using (new EditorGUILayout.HorizontalScope())
            {
                DrawPreviewButton(GPUIState.Normal);
                DrawPreviewButton(GPUIState.Hover);
                DrawPreviewButton(GPUIState.Pressed);
                DrawPreviewButton(GPUIState.Disabled);
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(style == null || style.objectReferenceValue == null))
                {
                    if (GUILayout.Button("Apply Style"))
                        ApplyToTargets();
                    if (GUILayout.Button("Ping Style"))
                        EditorGUIUtility.PingObject(style.objectReferenceValue);
                }
            }
        }

        private void DrawPreviewButton(GPUIState previewState)
        {
            if (!GUILayout.Button(previewState.ToString()))
                return;

            serializedObject.Update();
            state.enumValueIndex = (int)previewState;
            serializedObject.ApplyModifiedProperties();
            ApplyToTargets();
        }

        private void ApplyToTargets()
        {
            for (int i = 0; i < targets.Length; i++)
            {
                GPUIShapeRect shape = targets[i] as GPUIShapeRect;
                if (shape == null)
                    continue;

                Undo.RecordObject(shape, "Apply GPUI Shape Style");
                shape.ApplyStyle();
                EditorUtility.SetDirty(shape);
            }
        }
    }
}
