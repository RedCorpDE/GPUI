using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    internal static class GPUIInspectorSections
    {
        public static void DrawSerializedObject(SerializedObject serializedObject, Object targetObject = null)
        {
            DrawScript(serializedObject);
            DrawSkinAsset(serializedObject, targetObject);
            DrawSection(serializedObject, "Skin", "skin", "skinAsset", "trackSkin", "fillSkin", "applySkinOnEnable");
            DrawSection(serializedObject, "Content", "text", "value", "label", "icon", "background", "inputField", "dropdown", "slider", "track", "fill", "fillTransform", "checkmark", "panel", "tabs", "toastPrefab", "toastParent", "tooltip", "menu", "source", "target", "canvasGroup", "rectTransform", "placeholder", "caption");
            DrawSection(serializedObject, "State Preview", "previewState", "usePreviewState", "state", "isOn", "selectedIndex", "value");
            DrawSection(serializedObject, "Events", "onClick", "onValueChanged", "onOpened", "onClosed", "onTabChanged", "onPaletteChanged");
            DrawSection(serializedObject, "Animation", "duration", "from", "to");
            DrawSection(serializedObject, "Navigation", "navigation", "group", "tabs", "modalStack", "screenStack", "initialScreen");
            DrawSection(serializedObject, "Debug", "logValidation", "debugLayoutBounds");
            DrawRemaining(serializedObject, "Advanced");
        }

        private static void DrawScript(SerializedObject serializedObject)
        {
            SerializedProperty script = serializedObject.FindProperty("m_Script");
            if (script == null)
                return;

            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(script);
        }

        private static void DrawSkinAsset(SerializedObject serializedObject, Object targetObject)
        {
            SerializedProperty skinAsset = serializedObject.FindProperty("skinAsset");
            if (skinAsset == null || WasDrawn(skinAsset))
                return;

            System.Type allowedType = GetAllowedSkinType(targetObject);
            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField("Skin", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();
            Object current = skinAsset.objectReferenceValue;
            Object next = EditorGUILayout.ObjectField("Skin", current, allowedType, false);
            if (EditorGUI.EndChangeCheck())
                skinAsset.objectReferenceValue = next;

            Object assigned = skinAsset.objectReferenceValue;
            if (assigned != null && !allowedType.IsInstanceOfType(assigned))
                EditorGUILayout.HelpBox($"{assigned.name} is not a valid {allowedType.Name} for this component.", MessageType.Warning);

            DrawCreateDerivedSkinButton(serializedObject, targetObject, skinAsset);
            MarkDrawn(skinAsset);
        }

        private static System.Type GetAllowedSkinType(Object targetObject)
        {
            if (targetObject is GPUIText)
                return typeof(GPUITextSkin);
            if (targetObject is GPUIComponent || targetObject is GPUISelectable)
                return typeof(GPUIComponentSkin);
            return typeof(ScriptableObject);
        }

        private static void DrawCreateDerivedSkinButton(SerializedObject serializedObject, Object targetObject, SerializedProperty skinAsset)
        {
            GPUIComponentSkin baseSkin = skinAsset.objectReferenceValue as GPUIComponentSkin;
            if (baseSkin == null)
                return;

            System.Type derivedType = GetDerivedSkinType(targetObject, baseSkin);
            if (derivedType == null)
                return;

            if (!GUILayout.Button($"Create {ObjectNames.NicifyVariableName(derivedType.Name)} From Assigned Skin"))
                return;

            GPUIComponentSkin derived = CreateDerivedSkinAsset(baseSkin, derivedType);
            if (derived == null)
                return;

            Undo.RecordObject(serializedObject.targetObject, "Assign Derived GPUI Skin");
            skinAsset.objectReferenceValue = derived;
            serializedObject.ApplyModifiedProperties();
            EditorGUIUtility.PingObject(derived);
        }

        private static System.Type GetDerivedSkinType(Object targetObject, GPUIComponentSkin assigned)
        {
            if ((targetObject is GPUIButton || targetObject is GPUToggle) && !(assigned is GPUIButtonSkin))
                return typeof(GPUIButtonSkin);
            if ((targetObject is GPUIInputField || targetObject is GPUIDropdown) && !(assigned is GPUIInputSkin))
                return typeof(GPUIInputSkin);
            if ((targetObject is GPUIWindow || targetObject is GPUIModalWindow) && !(assigned is GPUIWindowSkin))
                return typeof(GPUIWindowSkin);
            return null;
        }

        private static GPUIComponentSkin CreateDerivedSkinAsset(GPUIComponentSkin parent, System.Type derivedType)
        {
            GPUIComponentSkin derived = ScriptableObject.CreateInstance(derivedType) as GPUIComponentSkin;
            if (derived == null)
                return null;

            derived.inheritsFrom = parent;
            derived.overrideContentColors = false;
            if (derived is GPUIButtonSkin buttonSkin)
                buttonSkin.overrideTextColors = false;
            if (derived is GPUIInputSkin inputSkin)
                inputSkin.overridePlaceholderColor = false;

            string parentPath = AssetDatabase.GetAssetPath(parent);
            string folder = string.IsNullOrEmpty(parentPath) ? "Assets/GPUI/Skins" : System.IO.Path.GetDirectoryName(parentPath).Replace('\\', '/');
            EnsureFolder(folder);
            string path = AssetDatabase.GenerateUniqueAssetPath($"{folder}/{parent.name}_{derivedType.Name}.asset");
            AssetDatabase.CreateAsset(derived, path);
            AssetDatabase.SaveAssets();
            return derived;
        }

        private static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder))
                return;

            string[] parts = folder.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        private static void DrawSection(SerializedObject serializedObject, string title, params string[] names)
        {
            bool drewHeader = false;
            for (int i = 0; i < names.Length; i++)
            {
                SerializedProperty property = serializedObject.FindProperty(names[i]);
                if (property == null || property.name == "m_Script" || property.isExpanded && property.hasVisibleChildren)
                {
                    if (property == null)
                        continue;
                }

                if (WasDrawn(property))
                    continue;

                if (!drewHeader)
                {
                    EditorGUILayout.Space(6f);
                    EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
                    drewHeader = true;
                }

                EditorGUILayout.PropertyField(property, true);
                property.isExpanded = property.isExpanded;
                MarkDrawn(property);
            }
        }

        private static void DrawRemaining(SerializedObject serializedObject, string title)
        {
            SerializedProperty iterator = serializedObject.GetIterator();
            bool enterChildren = true;
            bool drewHeader = false;
            while (iterator.NextVisible(enterChildren))
            {
                enterChildren = false;
                if (iterator.name == "m_Script" || WasDrawn(iterator))
                    continue;

                if (!drewHeader)
                {
                    EditorGUILayout.Space(6f);
                    EditorGUILayout.LabelField(title, EditorStyles.boldLabel);
                    drewHeader = true;
                }

                EditorGUILayout.PropertyField(iterator, true);
                MarkDrawn(iterator);
            }

            ClearDrawn();
        }

        private static readonly System.Collections.Generic.HashSet<string> DrawnProperties = new System.Collections.Generic.HashSet<string>();

        private static bool WasDrawn(SerializedProperty property)
        {
            return DrawnProperties.Contains(property.propertyPath);
        }

        private static void MarkDrawn(SerializedProperty property)
        {
            DrawnProperties.Add(property.propertyPath);
        }

        private static void ClearDrawn()
        {
            DrawnProperties.Clear();
        }
    }
}
