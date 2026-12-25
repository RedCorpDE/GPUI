using System.Reflection;
using NUnit.Framework;
using RedCorp.GPUI.Editor;
using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEngine;
using TMPro;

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
        public void NativeTextStyles_ResolveNamedStylesAndRestoreAuthoredValuesAfterThemeSwapAndPrefabReload()
        {
            const string authoredName = "GPUI Test Authored";
            const string themedName = "GPUI Test Themed";
            string folder = AssetDatabase.GenerateUniqueAssetPath("Assets/GPUITextStylesTest");
            UiFrameworkProjectSettings previous = UiThemeLookup.ProjectSettingsOverride;
            GameObject root = null;
            GameObject reloaded = null;
            try
            {
                AssetDatabase.CreateFolder("Assets", folder.Substring("Assets/".Length));
                UiThemeLookup.ProjectSettingsOverride = null;

                TMP_StyleSheet authored = CreateSheet(folder + "/Authored.asset", authoredName, "<i>", "</i>");
                TMP_StyleSheet first = CreateSheet(folder + "/First.asset", themedName, "<b>", "</b>");
                TMP_StyleSheet second = CreateSheet(folder + "/Second.asset", themedName, "<u>", "</u>");
                UiTheme firstTheme = CreateTheme(folder + "/FirstTheme.asset", first);
                UiTheme secondTheme = CreateTheme(folder + "/SecondTheme.asset", second);
                UiTheme withoutSheet = CreateTheme(folder + "/WithoutSheet.asset", null);

                root = new GameObject("Text Style Scope", typeof(RectTransform), typeof(UiThemeScope));
                root.SetActive(false);
                UiThemeScope scope = root.GetComponent<UiThemeScope>();
                GameObject labelObject = new GameObject("Standalone Label", typeof(RectTransform));
                labelObject.transform.SetParent(root.transform, false);
                UiText label = labelObject.AddComponent<UiText>();

                GameObject inputObject = new GameObject("Input Owner", typeof(RectTransform));
                inputObject.transform.SetParent(root.transform, false);
                UiInputField input = inputObject.AddComponent<UiInputField>();
                GameObject rawObject = new GameObject("Native TMP Text", typeof(RectTransform));
                rawObject.transform.SetParent(inputObject.transform, false);
                TextMeshProUGUI raw = rawObject.AddComponent<TextMeshProUGUI>();
                input.textComponent = raw;

                foreach (TMP_Text text in new TMP_Text[] { label, raw })
                {
                    text.styleSheet = authored;
                    text.textStyle = authored.GetStyle(authoredName);
                }

                label.LocalStyle.tmpStyleName = themedName;
                input.LocalStyle.text.tmpStyleName = themedName;
                scope.SetTheme(firstTheme);
                AssertNativeStyle(label, first, themedName, "<b>");
                AssertNativeStyle(raw, first, themedName, "<b>");
                scope.SetTheme(secondTheme);
                AssertNativeStyle(label, second, themedName, "<u>");
                AssertNativeStyle(raw, second, themedName, "<u>");

                label.LocalStyle.tmpStyleName = "GPUI Test Missing";
                input.LocalStyle.text.tmpStyleName = "GPUI Test Missing";
                label.RefreshStyle();
                input.RefreshStyle();
                AssertNativeStyle(label, second, "Normal", string.Empty);
                AssertNativeStyle(raw, second, "Normal", string.Empty);

                // Persist the native fields and the narrowly scoped binding
                // together, then restore the authored values from a new copy.
                string prefabPath = folder + "/TextStyles.prefab";
                Assert.NotNull(PrefabUtility.SaveAsPrefabAsset(root, prefabPath));
                AssetDatabase.SaveAssets();
                AssetDatabase.ImportAsset(prefabPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                Assert.NotNull(prefab);
                reloaded = Object.Instantiate(prefab);
                UiText savedLabel = reloaded.GetComponentInChildren<UiText>(true);
                UiInputField savedInput = reloaded.GetComponentInChildren<UiInputField>(true);
                TMP_Text savedRaw = savedInput.textComponent;
                AssertNativeStyle(savedLabel, second, "Normal", string.Empty);
                AssertNativeStyle(savedRaw, second, "Normal", string.Empty);

                savedLabel.LocalStyle.tmpStyleName = null;
                savedInput.LocalStyle.text.tmpStyleName = null;
                reloaded.GetComponent<UiThemeScope>().SetTheme(withoutSheet);
                AssertNativeStyle(savedLabel, authored, authoredName, "<i>");
                AssertNativeStyle(savedRaw, authored, authoredName, "<i>");

                // An unset GPUI style leaves the actual native selection alone
                // when no theme stylesheet is configured.
                savedLabel.RefreshStyle();
                savedInput.RefreshStyle();
                AssertNativeStyle(savedLabel, authored, authoredName, "<i>");
                AssertNativeStyle(savedRaw, authored, authoredName, "<i>");
            }
            finally
            {
                if (reloaded != null)
                    Object.DestroyImmediate(reloaded);
                if (root != null)
                    Object.DestroyImmediate(root);
                UiThemeLookup.ProjectSettingsOverride = previous;
                AssetDatabase.DeleteAsset(folder);
            }
        }

        private static TMP_StyleSheet CreateSheet(string path, string name, string opening, string closing)
        {
            TMP_StyleSheet sheet = ScriptableObject.CreateInstance<TMP_StyleSheet>();
            SerializedObject serialized = new SerializedObject(sheet);
            SerializedProperty styles = serialized.FindProperty("m_StyleList");
            styles.arraySize = 1;
            SerializedProperty style = styles.GetArrayElementAtIndex(0);
            style.FindPropertyRelative("m_Name").stringValue = name;
            style.FindPropertyRelative("m_OpeningDefinition").stringValue = opening;
            style.FindPropertyRelative("m_ClosingDefinition").stringValue = closing;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            sheet.RefreshStyles();
            AssetDatabase.CreateAsset(sheet, path);
            return sheet;
        }

        private static UiTheme CreateTheme(string path, TMP_StyleSheet sheet)
        {
            UiTheme theme = ScriptableObject.CreateInstance<UiTheme>();
            SerializedObject serialized = new SerializedObject(theme);
            serialized.FindProperty("styleSheet").objectReferenceValue = sheet;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(theme, path);
            return theme;
        }

        private static void AssertNativeStyle(TMP_Text text, TMP_StyleSheet sheet, string name, string opening)
        {
            Assert.NotNull(text);
            Assert.AreSame(sheet, text.styleSheet);
            Assert.AreEqual(name, text.textStyle.name);
            Assert.AreEqual(opening, text.textStyle.styleOpeningDefinition);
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
