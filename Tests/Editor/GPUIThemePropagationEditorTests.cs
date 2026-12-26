using System.Reflection;
using NUnit.Framework;
using RedCorp.GPUI.Editor;
using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace RedCorp.GPUI.Tests.Editor
{
    public sealed class GPUIThemePropagationEditorTests
    {
        [Test]
        public void TextRefreshBeforeTmpSetupPreservesAuthoredStyleAndAppliesSize()
        {
            var host = new GameObject("GPUI preflight text", typeof(RectTransform));
            host.SetActive(false);
            var label = host.AddComponent<UiText>();
            var authoredSheet = ScriptableObject.CreateInstance<TMP_StyleSheet>();
            try
            {
                label.styleSheet = authoredSheet;
                label.LocalStyle.tmpStyleName = "Optional Accent";
                label.LocalStyle.fontSize = 29;

                Assert.DoesNotThrow(label.RefreshStyle);
                Assert.AreSame(authoredSheet, label.styleSheet);
                Assert.AreEqual(29f, label.fontSize);
            }
            finally
            {
                Object.DestroyImmediate(host);
                Object.DestroyImmediate(authoredSheet);
            }
        }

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
        public void SurfaceTokenStyle_PersistsOptionalReferencesAndLiteralValues()
        {
            string folder = AssetDatabase.GenerateUniqueAssetPath("Assets/GPUISurfaceTokenTest");
            try
            {
                AssetDatabase.CreateFolder("Assets", folder.Substring("Assets/".Length));
                UiGradientToken gradient = GPUIThemeStudioAssetUtility.CreateToken<UiGradientToken>(folder + "/Gradient.asset");
                UiCornerRadiusToken radius = GPUIThemeStudioAssetUtility.CreateToken<UiCornerRadiusToken>(folder + "/Radius.asset");
                UiBorderToken border = GPUIThemeStudioAssetUtility.CreateToken<UiBorderToken>(folder + "/Border.asset");
                UiShadowToken shadow = GPUIThemeStudioAssetUtility.CreateToken<UiShadowToken>(folder + "/Shadow.asset");
                PanelUiStyle style = ScriptableObject.CreateInstance<PanelUiStyle>();
                style.Data.gradient = UiGradientDefinition.Solid(Color.red);
                style.Data.cornerRadius = Vector4.one * 7f;
                style.Data.border = new UiBorderDefinition { width = 3f, color = Color.green };
                style.Data.shadow = new UiShadowDefinition { color = Color.black, offset = Vector2.one };
                style.Data.gradientToken = gradient;
                style.Data.cornerRadiusToken = radius;
                style.Data.borderToken = border;
                style.Data.shadowToken = shadow;
                string path = folder + "/Surface.asset";
                AssetDatabase.CreateAsset(style, path);
                AssetDatabase.SaveAssets();
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);

                PanelUiStyle reloaded = AssetDatabase.LoadAssetAtPath<PanelUiStyle>(path);
                Assert.NotNull(reloaded);
                Assert.AreSame(gradient, reloaded.Data.gradientToken);
                Assert.AreSame(radius, reloaded.Data.cornerRadiusToken);
                Assert.AreSame(border, reloaded.Data.borderToken);
                Assert.AreSame(shadow, reloaded.Data.shadowToken);
                Assert.AreEqual(Color.red, reloaded.Data.ResolveGradient(null).startColor);
                Assert.AreEqual(Vector4.one * 7f, reloaded.Data.ResolveCornerRadius(null));
                Assert.AreEqual(3f, reloaded.Data.ResolveBorder(null).width);
                Assert.AreEqual(Vector2.one, reloaded.Data.ResolveShadow(null).offset);
            }
            finally
            {
                AssetDatabase.DeleteAsset(folder);
            }
        }

        [Test]
        public void SurfaceTokenButtonStates_UseNativeHoverDisabledAndThemePreview()
        {
            UiCornerRadiusToken normal = ScriptableObject.CreateInstance<UiCornerRadiusToken>();
            UiCornerRadiusToken hover = ScriptableObject.CreateInstance<UiCornerRadiusToken>();
            UiCornerRadiusToken disabled = ScriptableObject.CreateInstance<UiCornerRadiusToken>();
            UiBorderToken border = ScriptableObject.CreateInstance<UiBorderToken>();
            UiGradientToken gradient = ScriptableObject.CreateInstance<UiGradientToken>();
            UiTheme first = ScriptableObject.CreateInstance<UiTheme>();
            UiTheme second = ScriptableObject.CreateInstance<UiTheme>();
            ButtonUiStyle authored = ScriptableObject.CreateInstance<ButtonUiStyle>();
            GameObject root = new GameObject("Surface Button Theme", typeof(RectTransform), typeof(UiThemeScope));
            try
            {
                first.SetToken(normal, Vector4.one * 3f);
                first.SetToken(hover, Vector4.one * 6f);
                first.SetToken(disabled, Vector4.one * 9f);
                second.SetToken(hover, Vector4.one * 12f);
                second.SetToken(disabled, Vector4.one * 15f);
                second.SetToken(border, new UiBorderDefinition { color = Color.green, width = 5f });
                second.SetToken(gradient, UiGradientDefinition.Solid(Color.blue));

                authored.Data.normal.background.cornerRadiusToken = normal;
                authored.Data.highlighted.background.cornerRadiusToken = hover;
                authored.Data.highlighted.background.borderToken = border;
                authored.Data.highlighted.background.gradientToken = gradient;
                authored.Data.highlighted.background.fillMode = UiFillMode.LinearGradient;
                authored.Data.highlighted.background.fillColor = UiColorReference.Literal(Color.white);
                authored.Data.disabled.background.cornerRadiusToken = disabled;

                GameObject buttonObject = new GameObject("Button", typeof(RectTransform), typeof(UiRectShape), typeof(UiButton));
                buttonObject.transform.SetParent(root.transform, false);
                UiButton button = buttonObject.GetComponent<UiButton>();
                UiRectShape shape = buttonObject.GetComponent<UiRectShape>();
                button.transition = Selectable.Transition.None;
                button.targetGraphic = shape;
                SerializedObject serialized = new SerializedObject(button);
                serialized.FindProperty("background").objectReferenceValue = shape;
                serialized.FindProperty("authoredStyle").objectReferenceValue = authored;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                UiThemeScope scope = root.GetComponent<UiThemeScope>();
                scope.SetTheme(first);

                Assert.AreEqual(Vector4.one * 3f, shape.CornerRadius);
                // Native Selectable changes the current selection state.
                var pointer = new PointerEventData(EventSystem.current);
                button.OnPointerEnter(pointer);
                Assert.AreEqual(Vector4.one * 6f, shape.CornerRadius);
                scope.SetTheme(second);
                Assert.AreEqual(Vector4.one * 12f, shape.CornerRadius);
                Assert.AreEqual(5f, shape.Border.width);
                Assert.AreEqual(Color.blue, shape.Gradient.startColor);

                VisualElement preview = GPUIThemePreview.Build(second, authored, UiPreviewState.Highlighted);
                Label swatch = preview.Q<Label>("style-preview-swatch");
                Assert.NotNull(swatch);
                Assert.AreEqual(shape.CornerRadius.x, swatch.style.borderTopLeftRadius.value.value);
                Assert.AreEqual(shape.Border.width, swatch.style.borderTopWidth.value);
                Assert.AreEqual(shape.Border.color, swatch.style.borderTopColor.value);
                Assert.AreEqual(Color.blue, swatch.style.backgroundColor.value);

                button.interactable = false;
                Assert.AreEqual(Vector4.one * 15f, shape.CornerRadius);
                scope.SetTheme(first);
                Assert.AreEqual(Vector4.one * 9f, shape.CornerRadius);
                button.OnPointerExit(pointer);
                button.interactable = true;
                Assert.AreEqual(Vector4.one * 3f, shape.CornerRadius);
            }
            finally
            {
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(authored);
                Object.DestroyImmediate(first);
                Object.DestroyImmediate(second);
                Object.DestroyImmediate(normal);
                Object.DestroyImmediate(hover);
                Object.DestroyImmediate(disabled);
                Object.DestroyImmediate(border);
                Object.DestroyImmediate(gradient);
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
