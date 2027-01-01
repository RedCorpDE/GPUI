using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiShadow)), CanEditMultipleObjects]
    public sealed class UiShadowInspector : GraphicEditor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            GPUIInspectorGUI.Section("GPUI Shadow");
            GPUIInspectorGUI.Field(serializedObject, "definition.color");
            EditorGUI.BeginChangeCheck();
            GPUIInspectorGUI.Field(serializedObject, "definition.offset");
            bool offsetChanged = EditorGUI.EndChangeCheck();
            GPUIInspectorGUI.Fields(serializedObject, "definition.spread", "definition.softness");
            GPUIInspectorGUI.Field(serializedObject, "cornerRadius",
                new GUIContent("Corner radii", "X: top left, Y: top right, Z: bottom right, W: bottom left."));
            GPUIInspectorGUI.Field(serializedObject, "segments");
            EditorGUILayout.HelpBox("An owned shadow is decorative and its surface style can override these values. Shadows never block raycasts or participate in layout.", MessageType.Info);

            GPUIInspectorGUI.Section("Unity Graphic Settings");
            EditorGUILayout.PropertyField(m_Material);
            MaskableControlsGUI();
            if (serializedObject.ApplyModifiedProperties() && offsetChanged)
            {
                // A standalone shadow uses its RectTransform for placement.
                // Keep the authored offset and native position synchronized only
                // for this explicit edit, with normal serialized undo/overrides.
                foreach (Object item in targets)
                    ApplyAuthoredOffset((UiShadow)item);
            }
        }

        internal static void ApplyAuthoredOffset(UiShadow shadow)
        {
            SerializedObject definition = new SerializedObject(shadow);
            SerializedObject rect = new SerializedObject(shadow.rectTransform);
            rect.FindProperty("m_AnchoredPosition").vector2Value =
                definition.FindProperty("definition.offset").vector2Value;
            rect.ApplyModifiedProperties();
        }
    }
}
