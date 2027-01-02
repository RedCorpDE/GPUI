using System;
using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    /// <summary>One authoring layout for GPUI-owned serialized values; native editors retain their own behavior.</summary>
    internal static class GPUIInspectorGUI
    {
        public static void Section(string title)
        {
            EditorGUILayout.Space();
            EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
        }

        public static void Field(SerializedObject serialized, string path, GUIContent label = null)
        {
            SerializedProperty property = serialized.FindProperty(path);
            if (property == null)
            {
                EditorGUILayout.HelpBox("The GPUI property is unavailable: " + path, MessageType.Warning);
                return;
            }

            if (label == null)
                EditorGUILayout.PropertyField(property, true);
            else
                EditorGUILayout.PropertyField(property, label, true);
        }

        public static void Fields(SerializedObject serialized, params string[] paths)
        {
            foreach (string path in paths)
                Field(serialized, path);
        }

        public static void References(SerializedObject serialized, params string[] paths)
        {
            if (paths.Length == 0)
                return;
            Section("GPUI References");
            Fields(serialized, paths);
        }

        public static void Style(SerializedObject serialized, Action<SerializedProperty> drawLocalStyle = null)
        {
            Section("GPUI Style");
            SerializedProperty mode = serialized.FindProperty("styleMode");
            SerializedProperty asset = serialized.FindProperty("authoredStyle");
            SerializedProperty local = serialized.FindProperty("localStyle");
            if (mode == null || asset == null || local == null)
            {
                EditorGUILayout.HelpBox("The GPUI style configuration is unavailable.", MessageType.Warning);
                return;
            }

            EditorGUILayout.PropertyField(mode);
            if (mode.hasMultipleDifferentValues)
            {
                EditorGUILayout.HelpBox("Choose the same style mode for all selected components to edit their style settings together.", MessageType.Info);
                return;
            }

            if (mode.enumValueIndex == (int)UiComponentStyleMode.StyleAsset)
            {
                EditorGUILayout.PropertyField(asset, new GUIContent("Style asset", "The active theme can resolve a replacement for this asset's style role."));
                if (asset.hasMultipleDifferentValues)
                {
                    EditorGUILayout.HelpBox("The selected components use different style assets. Select components with the same asset state to edit their local fallback.", MessageType.Info);
                    return;
                }
                if (asset.objectReferenceValue != null)
                {
                    EditorGUILayout.HelpBox("Edit the shared style asset or its theme role mapping for consistent appearance. Switch to Local Style for an independent override.", MessageType.Info);
                    return;
                }

                EditorGUILayout.HelpBox("No style asset is assigned. GPUI uses this component's local fallback style.", MessageType.Info);
                Section("Local Fallback Style");
            }
            else
            {
                Section("Local Style");
            }

            if (drawLocalStyle != null)
            {
                drawLocalStyle(local);
                return;
            }

            // Expose each top-level style field directly. Nested control states
            // keep Unity's normal serialized foldouts, token references and drawers.
            SerializedProperty child = local.Copy();
            SerializedProperty end = local.GetEndProperty();
            if (!child.NextVisible(true))
                return;
            do
            {
                if (SerializedProperty.EqualContents(child, end))
                    break;
                EditorGUILayout.PropertyField(child, true);
            }
            while (child.NextVisible(false));
        }

        public static void StyledComponent(SerializedObject serialized, string help, params string[] references)
        {
            serialized.Update();
            Style(serialized);
            if (!string.IsNullOrEmpty(help))
                EditorGUILayout.HelpBox(help, MessageType.Info);
            References(serialized, references);
            // The native inspector calls Update again. Commit GPUI properties
            // first so Unity preserves undo, prefab overrides and OnValidate.
            serialized.ApplyModifiedProperties();
        }

        public static bool NativeSettings(ref bool expanded, string title = "Unity Settings")
        {
            EditorGUILayout.Space();
            expanded = EditorGUILayout.Foldout(expanded, title, true, EditorStyles.foldout);
            return expanded;
        }
    }
}
