using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    [CustomEditor(typeof(GPUIComponent), true)]
    public sealed class GPUIComponentEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            GPUIInspectorSections.DrawSerializedObject(serializedObject, target);

            GUILayout.Space(8f);
            if (GUILayout.Button("Apply Skin Now"))
            {
                foreach (Object targetObject in targets)
                {
                    if (targetObject is GPUIComponent component)
                    {
                        Undo.RecordObject(component, "Apply GPUI Skin");
                        component.ApplySkin();
                        EditorUtility.SetDirty(component);
                    }
                }
            }

            if (GUILayout.Button("Validate"))
            {
                foreach (Object targetObject in targets)
                {
                    if (targetObject is GPUIComponent component)
                        component.ValidateReferences();
                }
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
