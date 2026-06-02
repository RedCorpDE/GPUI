using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    public static class GPUIProjectSettingsProvider
    {
        private const string SettingsPath = "Assets/RedCorpGPUIProjectSettings.asset";

        [SettingsProvider]
        public static SettingsProvider CreateProvider()
        {
            return new SettingsProvider("Project/RedCorp GPUI", SettingsScope.Project)
            {
                label = "RedCorp GPUI",
                guiHandler = _ =>
                {
                    UiFrameworkProjectSettings settings = GetOrCreateSettings();
                    SerializedObject serializedSettings = new SerializedObject(settings);
                    serializedSettings.Update();
                    EditorGUILayout.PropertyField(serializedSettings.FindProperty("defaultTheme"));
                    EditorGUILayout.PropertyField(serializedSettings.FindProperty("editorPreviewTheme"));
                    EditorGUILayout.PropertyField(serializedSettings.FindProperty("validationLogLevel"));
                    serializedSettings.ApplyModifiedProperties();
                    UiThemeLookup.ProjectSettingsOverride = settings;
                }
            };
        }

        public static UiFrameworkProjectSettings GetOrCreateSettings()
        {
            UiFrameworkProjectSettings settings = AssetDatabase.LoadAssetAtPath<UiFrameworkProjectSettings>(SettingsPath);
            if (settings != null)
                return settings;

            settings = ScriptableObject.CreateInstance<UiFrameworkProjectSettings>();
            AssetDatabase.CreateAsset(settings, SettingsPath);
            AssetDatabase.SaveAssets();
            return settings;
        }
    }
}
