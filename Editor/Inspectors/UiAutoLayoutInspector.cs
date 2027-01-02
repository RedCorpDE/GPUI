using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(UiAutoLayout)), CanEditMultipleObjects]
    public sealed class UiAutoLayoutInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            GPUIInspectorGUI.Style(serializedObject, DrawLayoutStyle);
            GPUIInspectorGUI.Section("Layout");
            GPUIInspectorGUI.Field(serializedObject, "m_Padding");
            GPUIInspectorGUI.Field(serializedObject, "reverseArrangement",
                new GUIContent("Reverse Arrangement", "Reverse visual placement without reordering the hierarchy."));

            GPUIInspectorGUI.Section("Child Sizing");
            AxisPair("Control Child Size", "controlChildWidth", "controlChildHeight");
            AxisPair("Use Child Scale", "childScaleWidth", "childScaleHeight");
            AxisPair("Child Force Expand", "childForceExpandWidth", "childForceExpandHeight");
            EditorGUILayout.HelpBox("Force Expand distributes spare space in horizontal/vertical runs; grid uses its own cell sizing. Uncontrolled dimensions retain the child's own size.", MessageType.Info);

            GPUIInspectorGUI.Section("Resolved Layout");
            using (new EditorGUI.DisabledScope(true))
            {
                GPUIInspectorGUI.Fields(serializedObject, "direction", "gap", "m_ChildAlignment");
                if (!serializedObject.isEditingMultipleObjects && target is UiAutoLayout layout)
                {
                    EditorGUILayout.Vector2Field("Effective Spacing", layout.Spacing);
                    if (layout.Direction == UiAutoLayoutDirection.Grid)
                    {
                        EditorGUILayout.Vector2Field("Grid Cell Size", layout.GridCellSize);
                        EditorGUILayout.EnumPopup("Grid Constraint", layout.GridConstraint);
                        EditorGUILayout.EnumPopup("Start Axis", layout.GridStartAxis);
                        EditorGUILayout.EnumPopup("Start Corner", layout.GridStartCorner);
                        EditorGUILayout.Vector2IntField("Grid Tracks", new Vector2Int(layout.GridColumns, layout.GridRows));
                    }
                }
            }

            EditorGUILayout.HelpBox("Direction, spacing, grid settings and alignment come from the selected GPUI style. Change them in the style asset or local style above. Component sizing and padding are per instance.", MessageType.Info);
            serializedObject.ApplyModifiedProperties();
        }

        private void AxisPair(string label, string width, string height)
        {
            EditorGUILayout.LabelField(label, EditorStyles.boldLabel);
            using (new EditorGUI.IndentLevelScope())
            {
                GPUIInspectorGUI.Field(serializedObject, width, new GUIContent("Width"));
                GPUIInspectorGUI.Field(serializedObject, height, new GUIContent("Height"));
            }
        }

        internal static void DrawLayoutStyle(SerializedProperty style)
        {
            SerializedProperty direction = style.FindPropertyRelative("direction");
            EditorGUILayout.PropertyField(direction, new GUIContent("Direction"));
            EditorGUILayout.PropertyField(style.FindPropertyRelative("childAlignment"));

            GPUIInspectorGUI.Section("Spacing");
            SerializedProperty separate = style.FindPropertyRelative("useSeparateGaps");
            EditorGUILayout.PropertyField(separate, new GUIContent("Separate X / Y Spacing"));
            if (separate.hasMultipleDifferentValues || !separate.boolValue)
                EditorGUILayout.PropertyField(style.FindPropertyRelative("gap"), new GUIContent("Gap"), true);
            if (separate.hasMultipleDifferentValues || separate.boolValue)
            {
                EditorGUILayout.PropertyField(style.FindPropertyRelative("horizontalGap"), new GUIContent("Horizontal Gap"), true);
                EditorGUILayout.PropertyField(style.FindPropertyRelative("verticalGap"), new GUIContent("Vertical Gap"), true);
            }

            if (!direction.hasMultipleDifferentValues && direction.enumValueIndex != (int)UiAutoLayoutDirection.Grid)
                return;

            GPUIInspectorGUI.Section("Grid");
            EditorGUILayout.PropertyField(style.FindPropertyRelative("gridCellSize"), new GUIContent("Cell Size"));
            EditorGUILayout.PropertyField(style.FindPropertyRelative("gridFitWidth"), new GUIContent("Fit Cell Width"));
            EditorGUILayout.PropertyField(style.FindPropertyRelative("gridFitHeight"), new GUIContent("Fit Cell Height"));
            SerializedProperty constraint = style.FindPropertyRelative("gridConstraint");
            EditorGUILayout.PropertyField(constraint, new GUIContent("Constraint"));
            if (constraint.hasMultipleDifferentValues || constraint.enumValueIndex != (int)GridLayoutGroup.Constraint.Flexible)
                EditorGUILayout.PropertyField(style.FindPropertyRelative("gridConstraintCount"), new GUIContent("Constraint Count"));
            EditorGUILayout.PropertyField(style.FindPropertyRelative("gridStartAxis"), new GUIContent("Start Axis"));
            EditorGUILayout.PropertyField(style.FindPropertyRelative("gridStartCorner"), new GUIContent("Start Corner"));
            EditorGUILayout.HelpBox("Flexible wraps along the start axis. Fixed columns or rows are useful with Content Size Fitter. Fit Cell Width/Height distributes the available space among tracks.", MessageType.Info);
        }
    }
}
