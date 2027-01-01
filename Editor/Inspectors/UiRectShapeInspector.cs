using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiRectShape)), CanEditMultipleObjects]
    public sealed class UiRectShapeInspector : GraphicEditor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            GPUIInspectorGUI.Section("GPUI Shape");
            SerializedProperty mode = serializedObject.FindProperty("fillMode");
            EditorGUILayout.PropertyField(mode);
            EditorGUILayout.PropertyField(m_Color, new GUIContent("Fill color / tint"));
            if (mode.hasMultipleDifferentValues || mode.enumValueIndex == (int)UiFillMode.LinearGradient)
                GPUIInspectorGUI.Field(serializedObject, "gradient");
            GPUIInspectorGUI.Field(serializedObject, "cornerRadius",
                new GUIContent("Corner radii", "X: top left, Y: top right, Z: bottom right, W: bottom left."));
            GPUIInspectorGUI.Fields(serializedObject, "border", "segments", "shadow");
            EditorGUILayout.HelpBox("If this shape is a styled control's background or fill, its appearance is driven by that control's GPUI style.", MessageType.Info);

            GPUIInspectorGUI.Section("Unity Graphic Settings");
            EditorGUILayout.PropertyField(m_Material);
            RaycastControlsGUI();
            MaskableControlsGUI();
            serializedObject.ApplyModifiedProperties();
        }
    }
}
