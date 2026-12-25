using System.Reflection;
using NUnit.Framework;
using RedCorp.GPUI.Editor;
using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Tests.Editor
{
    public sealed class GPUIThemePropagationEditorTests
    {
        [Test]
        public void ModeTransition_DiscardsPriorEditorRefreshRequests()
        {
            System.Type queue = typeof(UiTheme).Assembly.GetType("RedCorp.GPUI.Runtime.UiEditorRefreshQueue", true);
            MethodInfo enqueue = queue.GetMethod("Enqueue", BindingFlags.Public | BindingFlags.Static);
            MethodInfo transition = queue.GetMethod("HandlePlayModeState", BindingFlags.NonPublic | BindingFlags.Static);
            MethodInfo flush = queue.GetMethod("Flush", BindingFlags.NonPublic | BindingFlags.Static);
            UiTheme owner = ScriptableObject.CreateInstance<UiTheme>();
            int stale = 0;
            int current = 0;
            try
            {
                enqueue.Invoke(null, new object[] { owner, (System.Action)(() => stale++) });
                transition.Invoke(null, new object[] { PlayModeStateChange.ExitingPlayMode });
                transition.Invoke(null, new object[] { PlayModeStateChange.EnteredEditMode });
                enqueue.Invoke(null, new object[] { owner, (System.Action)(() => current++) });
                flush.Invoke(null, null);

                Assert.AreEqual(0, stale);
                Assert.AreEqual(1, current);
            }
            finally
            {
                Object.DestroyImmediate(owner);
            }
        }

        [Test]
        public void ReturningToEditor_RestoresConfiguredDefaultOrNull()
        {
            UiFrameworkProjectSettings previous = UiThemeLookup.ProjectSettingsOverride;
            UiFrameworkProjectSettings playOverride = ScriptableObject.CreateInstance<UiFrameworkProjectSettings>();
            UiFrameworkProjectSettings expected = AssetDatabase.LoadAssetAtPath<UiFrameworkProjectSettings>(
                "Assets/RedCorpGPUIProjectSettings.asset");
            MethodInfo transition = typeof(GPUIProjectSettingsProvider).GetMethod(
                "HandlePlayMode", BindingFlags.NonPublic | BindingFlags.Static);
            try
            {
                UiThemeLookup.ProjectSettingsOverride = playOverride;
                transition.Invoke(null, new object[] { PlayModeStateChange.EnteredEditMode });
                Assert.AreSame(expected, UiThemeLookup.ProjectSettingsOverride);
            }
            finally
            {
                UiThemeLookup.ProjectSettingsOverride = previous;
                Object.DestroyImmediate(playOverride);
            }
        }

        [Test]
        public void SameRoleReplacement_PersistsRetiredStyleOwnerForUnscopedReferences()
        {
            string folder = AssetDatabase.GenerateUniqueAssetPath("Assets/GPUIThemePropagationTest");
            UiFrameworkProjectSettings previous = UiThemeLookup.ProjectSettingsOverride;
            try
            {
                AssetDatabase.CreateFolder("Assets", folder.Substring("Assets/".Length));
                string themePath = $"{folder}/Theme.asset";
                UiTheme theme = GPUIThemeStudioAssetUtility.CreateTheme(themePath);
                UiStyleRole role = GPUIThemeStudioAssetUtility.CreateRole(UiStyleAssetType.Button, $"{folder}/Role.asset");
                ButtonUiStyle retired = ScriptableObject.CreateInstance<ButtonUiStyle>();
                retired.name = "Retired";
                retired.Role = role;
                ButtonUiStyle replacement = ScriptableObject.CreateInstance<ButtonUiStyle>();
                replacement.name = "Replacement";
                replacement.Role = role;

                GPUIThemeStudioAssetUtility.AddOrReplaceStyleInTheme(theme, retired, themePath);
                GPUIThemeStudioAssetUtility.AddOrReplaceStyleInTheme(theme, replacement, themePath);
                AssetDatabase.SaveAssets();
                AssetDatabase.ImportAsset(themePath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);

                UiTheme reloaded = AssetDatabase.LoadAssetAtPath<UiTheme>(themePath);
                ButtonUiStyle oldReference = null;
                ButtonUiStyle currentStyle = null;
                foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(themePath))
                {
                    if (asset is ButtonUiStyle style)
                    {
                        if (style.name == "Retired")
                            oldReference = style;
                        if (style.name == "Replacement")
                            currentStyle = style;
                    }
                }

                Assert.NotNull(oldReference);
                Assert.NotNull(currentStyle);
                Assert.AreEqual(1, reloaded.Styles.Count);
                Assert.AreSame(currentStyle, reloaded.Styles[0]);
                Assert.AreSame(reloaded, oldReference.OwnerTheme);
                UiThemeLookup.ProjectSettingsOverride = null;
                UiTheme fallback = UiThemeLookup.FindActiveTheme(null, oldReference);
                Assert.AreSame(reloaded, fallback);
                Assert.AreSame(currentStyle, UiStyleResolver.ResolveEffectiveStyle(oldReference, fallback));
            }
            finally
            {
                UiThemeLookup.ProjectSettingsOverride = previous;
                AssetDatabase.DeleteAsset(folder);
            }
        }
    }
}
