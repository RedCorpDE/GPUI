using System;
using System.Collections.Generic;
using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RedCorp.GPUI.Editor
{
    public static class GPUIProjectSettingsProvider
    {
        private const string SettingsPath = "Assets/RedCorpGPUIProjectSettings.asset";

        [InitializeOnLoadMethod]
        private static void Initialize()
        {
            EditorApplication.delayCall += LoadEditorDefault;
            EditorApplication.playModeStateChanged -= HandlePlayMode;
            EditorApplication.playModeStateChanged += HandlePlayMode;
        }

        private static void HandlePlayMode(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingEditMode || state == PlayModeStateChange.EnteredEditMode)
                LoadEditorDefault();
        }

        private static void LoadEditorDefault()
        {
            UiFrameworkProjectSettings settings = AssetDatabase.LoadAssetAtPath<UiFrameworkProjectSettings>(SettingsPath);
            // A missing authoring asset is also a valid baseline. Do not retain
            // a live override set by the previous Play session in that case.
            UiThemeLookup.ProjectSettingsOverride = settings;
        }

        [SettingsProvider]
        public static SettingsProvider CreateProvider()
        {
            return new SettingsProvider("Project/Red Corp/Modular General Purpose UI Framework", SettingsScope.Project)
            {
                label = "Modular General Purpose UI Framework",
                guiHandler = _ =>
                {
                    UiFrameworkProjectSettings settings = AssetDatabase.LoadAssetAtPath<UiFrameworkProjectSettings>(SettingsPath);
                    if (settings == null)
                    {
                        EditorGUILayout.HelpBox("No GPUI project settings asset is configured. Scene Theme Scopes continue to work without one.", MessageType.Info);
                        if (GUILayout.Button("Create GPUI project settings"))
                        {
                            try
                            {
                                settings = GetOrCreateSettings();
                                UiThemeLookup.ProjectSettingsOverride = settings;
                            }
                            catch (InvalidOperationException exception)
                            {
                                EditorUtility.DisplayDialog("GPUI Project Settings", exception.Message, "OK");
                            }
                        }
                        return;
                    }

                    SerializedObject serializedSettings = new SerializedObject(settings);
                    serializedSettings.Update();
                    EditorGUILayout.PropertyField(serializedSettings.FindProperty("defaultTheme"));
                    EditorGUILayout.PropertyField(serializedSettings.FindProperty("editorPreviewTheme"));
                    EditorGUILayout.PropertyField(serializedSettings.FindProperty("validationLogLevel"));
                    if (serializedSettings.ApplyModifiedProperties())
                        GPUIEditorCompatibility.RefreshOpenSceneStyledElements();
                    UiThemeLookup.ProjectSettingsOverride = settings;

                    bool registered = Array.IndexOf(PlayerSettings.GetPreloadedAssets(), settings) >= 0;
                    EditorGUI.BeginChangeCheck();
                    bool preload = EditorGUILayout.ToggleLeft("Use this default theme in players", registered && settings.RegisterAsProjectDefault);
                    if (EditorGUI.EndChangeCheck())
                        SetPlayerDefault(settings, preload);

                    EditorGUILayout.HelpBox("Scene Theme Scopes override the project default. Enabling the player default registers this single settings asset in Unity's preloaded assets; existing entries are preserved.", MessageType.Info);
                    if (registered != settings.RegisterAsProjectDefault)
                        EditorGUILayout.HelpBox("The GPUI default and Player Settings preload entry disagree. Toggle the option to repair the registration.", MessageType.Warning);
                }
            };
        }

        public static UiFrameworkProjectSettings GetOrCreateSettings() => GetOrCreateSettings(SettingsPath);

        public static UiFrameworkProjectSettings GetOrCreateSettings(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath) || !assetPath.StartsWith("Assets/", StringComparison.Ordinal) ||
                !assetPath.EndsWith(".asset", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("GPUI settings must use an Assets/*.asset path.", nameof(assetPath));

            UiFrameworkProjectSettings settings = AssetDatabase.LoadAssetAtPath<UiFrameworkProjectSettings>(assetPath);
            if (settings != null)
                return settings;

            if (!string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(assetPath, AssetPathToGUIDOptions.OnlyExistingAssets)) || System.IO.File.Exists(assetPath))
                throw new InvalidOperationException("The GPUI settings path is occupied by a different or unreadable asset. Back up the existing asset and move it explicitly before creating fresh settings. GPUI did not replace it.");

            settings = ScriptableObject.CreateInstance<UiFrameworkProjectSettings>();
            AssetDatabase.CreateAsset(settings, assetPath);
            AssetDatabase.SaveAssetIfDirty(settings);
            return settings;
        }

        private static void SetPlayerDefault(UiFrameworkProjectSettings settings, bool enabled)
        {
            var assets = new List<Object>(PlayerSettings.GetPreloadedAssets());
            if (enabled)
            {
                foreach (Object asset in assets)
                {
                    if (asset is UiFrameworkProjectSettings other && other != settings)
                    {
                        EditorUtility.DisplayDialog("GPUI Default Theme", "Another GPUI settings asset is already preloaded. Remove that registration in Player Settings before selecting this default.", "OK");
                        return;
                    }
                }
            }

            Undo.RecordObject(settings, "Change GPUI Default Theme Registration");
            settings.RegisterAsProjectDefault = enabled;
            assets.RemoveAll(asset => asset == settings);
            if (enabled)
                assets.Add(settings);
            PlayerSettings.SetPreloadedAssets(assets.ToArray());
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssetIfDirty(settings);
        }
    }
}
