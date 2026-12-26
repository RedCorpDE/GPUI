using NUnit.Framework;
using RedCorp.GPUI.Editor;
using RedCorp.GPUI.Runtime;
using System;
using System.Collections.Generic;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEngine.TestTools;

using Object = UnityEngine.Object;

namespace RedCorp.GPUI.Tests.Editor
{
    public sealed class GPUIEditorTests
    {
        [Test]
        public void MenuAttributes_UseSharedRedCorpPackageHierarchy()
        {
            const string root = "Red Corp/Modular General Purpose UI Framework/";
            var registered = new List<string>();
            foreach (Type type in typeof(GPUIObjectMenus).Assembly.GetTypes())
            {
                foreach (var method in type.GetMethods(System.Reflection.BindingFlags.Static |
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.DeclaredOnly))
                {
                    foreach (MenuItem item in method.GetCustomAttributes(typeof(MenuItem), false))
                    {
                        Assert.True(item.menuItem.StartsWith(root, StringComparison.Ordinal) ||
                            item.menuItem.StartsWith("GameObject/UI/" + root, StringComparison.Ordinal),
                            item.menuItem);
                        if (!item.validate)
                            registered.Add(item.menuItem);
                    }
                }
            }

            CollectionAssert.Contains(registered, root + "Theme Studio");
            CollectionAssert.Contains(registered, root + "Setup Diagnostics");
            CollectionAssert.Contains(registered, "GameObject/UI/" + root + "Panel");

            foreach (Type type in typeof(UiTheme).Assembly.GetTypes())
            {
                foreach (AddComponentMenu item in type.GetCustomAttributes(typeof(AddComponentMenu), false))
                {
                    // Empty names deliberately hide internal implementation components.
                    if (!string.IsNullOrEmpty(item.componentMenu))
                        StringAssert.StartsWith(root, item.componentMenu);
                }

                foreach (CreateAssetMenuAttribute item in type.GetCustomAttributes(typeof(CreateAssetMenuAttribute), false))
                    StringAssert.StartsWith(root, item.menuName);
            }

            Assert.AreEqual("Project/" + root.TrimEnd('/'),
                GPUIProjectSettingsProvider.CreateProvider().settingsPath);
        }

        [Test]
        public void SetupDiagnostics_ReportsInstalledNativeUiAssemblies()
        {
            IReadOnlyList<string> diagnostics = GPUISetupDiagnostics.Describe();
            CollectionAssert.Contains(diagnostics, $"Unity Editor: {Application.unityVersion}");
            AssertAssemblyDiagnostic(diagnostics, "uGUI", typeof(UnityEngine.UI.Button));
            AssertAssemblyDiagnostic(diagnostics, "TMP", typeof(TMPro.TMP_Text));
        }

        private static void AssertAssemblyDiagnostic(IReadOnlyList<string> diagnostics, string label, Type type)
        {
            UnityEditor.PackageManager.PackageInfo package = UnityEditor.PackageManager.PackageInfo.FindForAssembly(type.Assembly);
            string installed = package != null ? $"{package.name} {package.version}" : "package version not resolved";
            CollectionAssert.Contains(diagnostics, $"{label}: {type.Assembly.GetName().Name} ({installed})");
        }

        [Test]
        public void ThemeStudio_UxmlContainsRequiredSlots()
        {
            VisualTreeAsset tree = GPUIThemeStudioWindow.LoadVisualTree();
            Assert.NotNull(tree);

            VisualElement root = new VisualElement();
            tree.CloneTree(root);

            foreach (string slotName in GPUIThemeStudioWindow.RequiredSlotNames)
                Assert.NotNull(root.Q(slotName), $"Missing UXML slot '{slotName}'.");

            Assert.NotNull(root.Q<EnumField>("style-type-field"));
            Assert.NotNull(root.Q<EnumField>("preview-state-field"));
            Assert.NotNull(root.Q<FloatField>("spacing-token-value-field"));
        }

        [Test]
        public void ProjectSettingsProvider_CreatesSettingsAssetWithoutReplacingExistingData()
        {
            string path = AssetDatabase.GenerateUniqueAssetPath("Assets/GPUIProjectSettingsTest.asset");
            try
            {
                UiFrameworkProjectSettings settings = GPUIProjectSettingsProvider.GetOrCreateSettings(path);
                Assert.NotNull(settings);
                Assert.AreEqual(path, AssetDatabase.GetAssetPath(settings));
                Assert.AreSame(settings, GPUIProjectSettingsProvider.GetOrCreateSettings(path));
                AssertScriptIdentity(settings);
                AssetDatabase.SaveAssets();
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
                Assert.NotNull(AssetDatabase.LoadAssetAtPath<UiFrameworkProjectSettings>(path));
                Assert.AreEqual(0, AssetDatabase.GetScriptableObjectsWithMissingScriptCount(path));
                // Unity retains the deleted GUID until the Editor closes; a
                // genuinely free path can still be recreated safely.
                Assert.IsTrue(AssetDatabase.DeleteAsset(path));
                Assert.NotNull(GPUIProjectSettingsProvider.GetOrCreateSettings(path));
            }
            finally
            {
                AssetDatabase.DeleteAsset(path);
            }
        }

        [Test]
        public void ProjectSettingsProvider_RefusesToReplaceUnrelatedAsset()
        {
            string path = AssetDatabase.GenerateUniqueAssetPath("Assets/GPUIProjectSettingsCollision.asset");
            UiTheme original = ScriptableObject.CreateInstance<UiTheme>();
            AssetDatabase.CreateAsset(original, path);
            try
            {
                string guid = AssetDatabase.AssetPathToGUID(path);
                Assert.Throws<InvalidOperationException>(() => GPUIProjectSettingsProvider.GetOrCreateSettings(path));
                Assert.AreEqual(guid, AssetDatabase.AssetPathToGUID(path));
                Assert.AreSame(original, AssetDatabase.LoadAssetAtPath<UiTheme>(path));
            }
            finally
            {
                AssetDatabase.DeleteAsset(path);
            }
        }

        [Test]
        public void StarterKit_SavesAllRolesStylesTokensAndPreservesEditsOnRepeat()
        {
            string folder = AssetDatabase.GenerateUniqueAssetPath("Assets/GPUIStarterKitTest");
            try
            {
                Scene activeBefore = SceneManager.GetActiveScene();
                int sceneCountBefore = SceneManager.sceneCount;
                int rootCountBefore = activeBefore.rootCount;
                bool dirtyBefore = activeBefore.isDirty;
                GPUIStarterKitAssets first = GPUIStarterKit.GetOrCreate(folder);
                Assert.AreEqual(activeBefore, SceneManager.GetActiveScene());
                Assert.AreEqual(sceneCountBefore, SceneManager.sceneCount);
                Assert.AreEqual(rootCountBefore, activeBefore.rootCount);
                Assert.AreEqual(dirtyBefore, activeBefore.isDirty);
                Assert.NotNull(first.Light);
                Assert.NotNull(first.Dark);
                Assert.NotNull(first.Gallery);
                Assert.AreEqual(10, first.Light.Styles.Count);
                Assert.AreEqual(10, first.Dark.Styles.Count);
                Assert.That(first.Light.Validate(), Is.Empty);
                Assert.That(first.Dark.Validate(), Is.Empty);
                Assert.AreEqual(0, GPUIEditorCompatibility.CountMissingScripts(first.Gallery));

                foreach (UiBaseStyle style in first.Light.Styles)
                {
                    AssertScriptIdentity(style);
                    AssertScriptIdentity(style.Role);
                    Assert.AreSame(first.Light, style.OwnerTheme);
                    bool matchingRole = false;
                    foreach (UiBaseStyle equivalent in first.Dark.Styles)
                        matchingRole |= equivalent.Role == style.Role && equivalent.GetType() == style.GetType();
                    Assert.True(matchingRole);
                }
                foreach (UiBaseStyle style in first.Dark.Styles)
                    AssertScriptIdentity(style);

                foreach (UiColorTokenValue token in first.Light.ColorTokens)
                    AssertScriptIdentity(token.token);
                foreach (UiSpacingTokenValue token in first.Light.SpacingTokens)
                    AssertScriptIdentity(token.token);

                string lightPath = AssetDatabase.GetAssetPath(first.Light);
                string darkPath = AssetDatabase.GetAssetPath(first.Dark);
                string galleryPath = AssetDatabase.GetAssetPath(first.Gallery);
                string guid = AssetDatabase.AssetPathToGUID(lightPath);
                int fileCount = AssetDatabase.FindAssets("", new[] { folder }).Length;

                UiColorToken changedToken = first.Light.ColorTokens[0].token;
                first.Light.SetToken(changedToken, Color.magenta);
                EditorUtility.SetDirty(first.Light);
                AssetDatabase.SaveAssets();

                GPUIStarterKitAssets again = GPUIStarterKit.GetOrCreate(folder);
                Assert.AreEqual(guid, AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(again.Light)));
                Assert.AreEqual(fileCount, AssetDatabase.FindAssets("", new[] { folder }).Length);
                Assert.True(again.Light.TryResolve(changedToken, out Color changedColor));
                Assert.AreEqual(Color.magenta, changedColor);

                foreach (string assetPath in new[] { lightPath, darkPath, galleryPath })
                    AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);

                UiTheme reloaded = AssetDatabase.LoadAssetAtPath<UiTheme>(lightPath);
                Assert.NotNull(reloaded);
                Assert.AreEqual(10, reloaded.Styles.Count);
                Assert.AreEqual(0, AssetDatabase.GetScriptableObjectsWithMissingScriptCount(lightPath));
                Assert.AreEqual(0, AssetDatabase.GetScriptableObjectsWithMissingScriptCount(darkPath));
                foreach (UiBaseStyle style in reloaded.Styles)
                    Assert.NotNull(style.Role);
                Assert.AreEqual(0, GPUIEditorCompatibility.CountMissingScripts(AssetDatabase.LoadAssetAtPath<GameObject>(galleryPath)));
            }
            finally
            {
                AssetDatabase.DeleteAsset(folder);
            }
        }

        [Test]
        public void EveryConcreteTokenHasItsOwnPersistentScriptIdentity()
        {
            string folder = AssetDatabase.GenerateUniqueAssetPath("Assets/GPUITokenIdentityTest");
            AssetDatabase.CreateFolder("Assets", System.IO.Path.GetFileName(folder));
            Type[] types =
            {
                typeof(UiColorToken), typeof(UiSpacingToken), typeof(UiGradientToken), typeof(UiCornerRadiusToken),
                typeof(UiBorderToken), typeof(UiShadowToken), typeof(UiSpriteToken), typeof(UiMaterialToken)
            };
            try
            {
                foreach (Type type in types)
                {
                    ScriptableObject token = ScriptableObject.CreateInstance(type);
                    string path = $"{folder}/{type.Name}.asset";
                    AssetDatabase.CreateAsset(token, path);
                    AssertScriptIdentity(token);
                    AssetDatabase.SaveAssets();
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
                    ScriptableObject reloaded = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
                    Assert.AreEqual(type, reloaded.GetType());
                    AssertScriptIdentity(reloaded);
                    Assert.AreEqual(0, AssetDatabase.GetScriptableObjectsWithMissingScriptCount(path));
                }
            }
            finally
            {
                AssetDatabase.DeleteAsset(folder);
            }
        }

        [Test]
        public void StarterKit_RefusesToOverwriteIncompleteFolder()
        {
            string folder = AssetDatabase.GenerateUniqueAssetPath("Assets/GPUIIncompleteStarterKit");
            AssetDatabase.CreateFolder("Assets", System.IO.Path.GetFileName(folder));
            string path = $"{folder}/Light.asset";
            UiTheme theme = ScriptableObject.CreateInstance<UiTheme>();
            AssetDatabase.CreateAsset(theme, path);
            try
            {
                string guid = AssetDatabase.AssetPathToGUID(path);
                Assert.Throws<InvalidOperationException>(() => GPUIStarterKit.GetOrCreate(folder));
                Assert.AreEqual(guid, AssetDatabase.AssetPathToGUID(path));
                Assert.IsNull(AssetDatabase.LoadAssetAtPath<GameObject>($"{folder}/Control Gallery.prefab"));
            }
            finally
            {
                AssetDatabase.DeleteAsset(folder);
            }
        }

        [Test]
        public void ButtonOwnedLabelDoesNotReplaceParentStyleOnIndependentRefresh()
        {
            GameObject root = new GameObject("Button", typeof(RectTransform), typeof(UiRectShape), typeof(UiButton));
            GameObject child = new GameObject("Label", typeof(RectTransform), typeof(UiText));
            child.transform.SetParent(root.transform, false);
            try
            {
                UiButton button = root.GetComponent<UiButton>();
                UiText label = child.GetComponent<UiText>();
                label.LocalStyle.color = UiColorReference.Literal(Color.green);
                button.LocalStyle.normal.label.color = UiColorReference.Literal(Color.magenta);
                SerializedObject serialized = new SerializedObject(button);
                serialized.FindProperty("label").objectReferenceValue = label;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                button.RefreshStyle();
                Assert.AreEqual(Color.magenta, label.color);
                label.RefreshStyle();
                Assert.AreEqual(Color.magenta, label.color);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void ThemePreview_UsesTheSelectedButtonStateAndContrast()
        {
            UiTheme theme = ScriptableObject.CreateInstance<UiTheme>();
            ButtonUiStyle style = ScriptableObject.CreateInstance<ButtonUiStyle>();
            try
            {
                style.Data.normal.background.fillColor = UiColorReference.Literal(Color.black);
                style.Data.selected.background.fillColor = UiColorReference.Literal(Color.red);
                VisualElement preview = GPUIThemePreview.Build(theme, style, UiPreviewState.Selected);
                Label swatch = preview.Q<Label>("style-preview-swatch");
                Assert.NotNull(swatch);
                Assert.AreEqual(Color.red, swatch.style.backgroundColor.value);
                Assert.AreEqual(21f, GPUIThemePreview.Contrast(Color.black, Color.white), 0.001f);
            }
            finally
            {
                Object.DestroyImmediate(style);
                Object.DestroyImmediate(theme);
            }
        }

        [UnityTearDown]
        public IEnumerator CleanupPlayModeFixture()
        {
            if (string.IsNullOrEmpty(SessionState.GetString("RedCorp.GPUI.Tests.StarterGallery_ThemeButtonsUsePersistedEventsAndNativeNavigation", string.Empty)) &&
                string.IsNullOrEmpty(SessionState.GetString(DropdownTestKey, string.Empty)))
                yield break;
            if (EditorApplication.isPlaying)
                yield return new ExitPlayMode();
            GPUIPlayModeTestAssets.Cleanup("RedCorp.GPUI.Tests.StarterGallery_ThemeButtonsUsePersistedEventsAndNativeNavigation");
            GPUIPlayModeTestAssets.Cleanup(DropdownTestKey);
        }

        [UnityTest]
        public IEnumerator StarterGallery_ThemeButtonsUsePersistedEventsAndNativeNavigation()
        {
            string folder = GPUIPlayModeTestAssets.Begin("RedCorp.GPUI.Tests.StarterGallery_ThemeButtonsUsePersistedEventsAndNativeNavigation", "GPUIStarterGalleryPlayMode");
            GPUIStarterKit.GetOrCreate(folder);
            AssetDatabase.SaveAssets();
            yield return new EnterPlayMode();
            folder = GPUIPlayModeTestAssets.Resume("RedCorp.GPUI.Tests.StarterGallery_ThemeButtonsUsePersistedEventsAndNativeNavigation");

            GameObject canvas = new GameObject("Gallery Test Canvas", typeof(Canvas), typeof(GraphicRaycaster));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            GameObject playPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{folder}/Control Gallery.prefab");
            Assert.NotNull(playPrefab);
            GameObject gallery = Object.Instantiate(playPrefab, canvas.transform);
            UiThemeScope scope = gallery.GetComponent<UiThemeScope>();
            UiButton[] buttons = gallery.GetComponentsInChildren<UiButton>();
            Assert.AreEqual(2, buttons.Length);
            Assert.AreSame(buttons[1], buttons[0].navigation.selectOnDown);
            Assert.AreSame(buttons[0], buttons[1].navigation.selectOnUp);
            Assert.AreEqual("Light", scope.Theme.name);
            buttons[0].onClick.Invoke();
            Assert.AreEqual("Dark", scope.Theme.name);
            buttons[1].onClick.Invoke();
            Assert.AreEqual("Light", scope.Theme.name);
            Assert.NotNull(gallery.GetComponentInChildren<UiToggle>());
            UiSlider slider = gallery.GetComponentInChildren<UiSlider>();
            Assert.NotNull(slider);
            slider.value = 0.75f;
            Assert.AreEqual(0.75f, gallery.GetComponentInChildren<UiProgressBar>().Value, 0.001f);
            Assert.NotNull(gallery.GetComponentInChildren<UiInputField>());
            Assert.NotNull(gallery.GetComponentInChildren<UiDropdown>());
            Object.Destroy(canvas);
            yield return new ExitPlayMode();
            GPUIPlayModeTestAssets.Cleanup("RedCorp.GPUI.Tests.StarterGallery_ThemeButtonsUsePersistedEventsAndNativeNavigation");
        }

        private static void AssertScriptIdentity(ScriptableObject asset)
        {
            Assert.NotNull(asset);
            MonoScript script = MonoScript.FromScriptableObject(asset);
            Assert.NotNull(script, asset.GetType().FullName);
            Assert.AreEqual(asset.GetType(), script.GetClass());
            Assert.AreEqual(asset.GetType().Name + ".cs", System.IO.Path.GetFileName(AssetDatabase.GetAssetPath(script)));
        }

        [Test]
        public void ThemeStudioAssetUtility_CreatesThemeAsset()
        {
            const string path = "Assets/GPUIThemeStudioAssetUtilityTest.asset";
            AssetDatabase.DeleteAsset(path);

            UiTheme theme = GPUIThemeStudioAssetUtility.CreateTheme(path);
            AssetDatabase.SaveAssets();

            Assert.NotNull(theme);
            Assert.AreEqual(path, AssetDatabase.GetAssetPath(theme));

            AssetDatabase.DeleteAsset(path);
        }

        [Test]
        public void ThemeStudioAssetUtility_CreatesRequestedStyleTypes()
        {
            Assert.IsInstanceOf<PanelUiStyle>(GPUIThemeStudioAssetUtility.CreateStyle(UiStyleAssetType.Panel));
            Assert.IsInstanceOf<TextUiStyle>(GPUIThemeStudioAssetUtility.CreateStyle(UiStyleAssetType.Text));
            Assert.IsInstanceOf<ImageUiStyle>(GPUIThemeStudioAssetUtility.CreateStyle(UiStyleAssetType.Image));
            Assert.IsInstanceOf<ButtonUiStyle>(GPUIThemeStudioAssetUtility.CreateStyle(UiStyleAssetType.Button));
            Assert.IsInstanceOf<AutoLayoutUiStyle>(GPUIThemeStudioAssetUtility.CreateStyle(UiStyleAssetType.AutoLayout));
            Assert.IsInstanceOf<ToggleUiStyle>(GPUIThemeStudioAssetUtility.CreateStyle(UiStyleAssetType.Toggle));
            Assert.IsInstanceOf<ProgressBarUiStyle>(GPUIThemeStudioAssetUtility.CreateStyle(UiStyleAssetType.ProgressBar));
            Assert.IsInstanceOf<SliderUiStyle>(GPUIThemeStudioAssetUtility.CreateStyle(UiStyleAssetType.Slider));
            Assert.IsInstanceOf<InputFieldUiStyle>(GPUIThemeStudioAssetUtility.CreateStyle(UiStyleAssetType.InputField));
            Assert.IsInstanceOf<DropdownUiStyle>(GPUIThemeStudioAssetUtility.CreateStyle(UiStyleAssetType.Dropdown));
        }

        [Test]
        public void ThemeStudioAssetUtility_CreatesMatchingRoleTypes()
        {
            const string folder = "Assets/GPUIRoleFactoryTest";
            AssetDatabase.DeleteAsset(folder);
            AssetDatabase.CreateFolder("Assets", "GPUIRoleFactoryTest");

            Assert.IsInstanceOf<PanelStyleRole>(GPUIThemeStudioAssetUtility.CreateRole(UiStyleAssetType.Panel, $"{folder}/PanelRole.asset"));
            Assert.IsInstanceOf<TextStyleRole>(GPUIThemeStudioAssetUtility.CreateRole(UiStyleAssetType.Text, $"{folder}/TextRole.asset"));
            Assert.IsInstanceOf<ImageStyleRole>(GPUIThemeStudioAssetUtility.CreateRole(UiStyleAssetType.Image, $"{folder}/ImageRole.asset"));
            Assert.IsInstanceOf<ButtonStyleRole>(GPUIThemeStudioAssetUtility.CreateRole(UiStyleAssetType.Button, $"{folder}/ButtonRole.asset"));
            Assert.IsInstanceOf<AutoLayoutStyleRole>(GPUIThemeStudioAssetUtility.CreateRole(UiStyleAssetType.AutoLayout, $"{folder}/AutoLayoutRole.asset"));
            Assert.IsInstanceOf<ToggleStyleRole>(GPUIThemeStudioAssetUtility.CreateRole(UiStyleAssetType.Toggle, $"{folder}/ToggleRole.asset"));
            Assert.IsInstanceOf<ProgressBarStyleRole>(GPUIThemeStudioAssetUtility.CreateRole(UiStyleAssetType.ProgressBar, $"{folder}/ProgressRole.asset"));
            Assert.IsInstanceOf<SliderStyleRole>(GPUIThemeStudioAssetUtility.CreateRole(UiStyleAssetType.Slider, $"{folder}/SliderRole.asset"));
            Assert.IsInstanceOf<InputFieldStyleRole>(GPUIThemeStudioAssetUtility.CreateRole(UiStyleAssetType.InputField, $"{folder}/InputRole.asset"));
            Assert.IsInstanceOf<DropdownStyleRole>(GPUIThemeStudioAssetUtility.CreateRole(UiStyleAssetType.Dropdown, $"{folder}/DropdownRole.asset"));

            AssetDatabase.DeleteAsset(folder);
        }

        [Test]
        public void ThemeStudioAssetUtility_ValidatesRoleTypeAgainstStyleType()
        {
            ButtonStyleRole buttonRole = ScriptableObject.CreateInstance<ButtonStyleRole>();
            PanelStyleRole panelRole = ScriptableObject.CreateInstance<PanelStyleRole>();

            Assert.True(GPUIThemeStudioAssetUtility.IsRoleCompatible(UiStyleAssetType.Button, buttonRole));
            Assert.False(GPUIThemeStudioAssetUtility.IsRoleCompatible(UiStyleAssetType.Button, panelRole));
            Assert.True(GPUIThemeStudioAssetUtility.IsRoleCompatible(UiStyleAssetType.Button, null));

            Object.DestroyImmediate(buttonRole);
            Object.DestroyImmediate(panelRole);
        }

        [Test]
        public void ThemeStudioAssetUtility_AddOrReplaceStyleInTheme_UsesRoleReplacement()
        {
            const string themePath = "Assets/GPUIThemeStudioStyleReplacementTest.asset";
            AssetDatabase.DeleteAsset(themePath);

            UiTheme theme = GPUIThemeStudioAssetUtility.CreateTheme(themePath);
            ButtonStyleRole role = ScriptableObject.CreateInstance<ButtonStyleRole>();
            ButtonUiStyle first = ScriptableObject.CreateInstance<ButtonUiStyle>();
            ButtonUiStyle second = ScriptableObject.CreateInstance<ButtonUiStyle>();
            first.Role = role;
            second.Role = role;

            GPUIThemeStudioAssetUtility.AddOrReplaceStyleInTheme(theme, first, themePath);
            GPUIThemeStudioAssetUtility.AddOrReplaceStyleInTheme(theme, second, themePath);

            Assert.AreEqual(1, theme.Styles.Count);
            Assert.AreSame(second, theme.Styles[0]);

            AssetDatabase.DeleteAsset(themePath);
            Object.DestroyImmediate(role);
        }

        [Test]
        public void ThemeStudioAssetUtility_CreatesAndMutatesTokenMappings()
        {
            const string themePath = "Assets/GPUIThemeStudioTokenThemeTest.asset";
            const string colorPath = "Assets/GPUIThemeStudioColorTokenTest.asset";
            const string spacingPath = "Assets/GPUIThemeStudioSpacingTokenTest.asset";
            AssetDatabase.DeleteAsset(themePath);
            AssetDatabase.DeleteAsset(colorPath);
            AssetDatabase.DeleteAsset(spacingPath);

            UiTheme theme = GPUIThemeStudioAssetUtility.CreateTheme(themePath);
            UiColorToken colorToken = GPUIThemeStudioAssetUtility.CreateToken<UiColorToken>(colorPath);
            UiSpacingToken spacingToken = GPUIThemeStudioAssetUtility.CreateToken<UiSpacingToken>(spacingPath);

            GPUIThemeStudioAssetUtility.SetToken(theme, colorToken, Color.magenta);
            GPUIThemeStudioAssetUtility.SetToken(theme, spacingToken, 18f);

            Assert.True(theme.TryResolve(colorToken, out Color color));
            Assert.True(theme.TryResolve(spacingToken, out float spacing));
            Assert.AreEqual(Color.magenta, color);
            Assert.AreEqual(18f, spacing);

            Assert.True(GPUIThemeStudioAssetUtility.RemoveToken(theme, colorToken));
            Assert.True(GPUIThemeStudioAssetUtility.RemoveToken(theme, spacingToken));
            Assert.False(theme.TryResolve(colorToken, out _));
            Assert.False(theme.TryResolve(spacingToken, out _));

            AssetDatabase.DeleteAsset(themePath);
            AssetDatabase.DeleteAsset(colorPath);
            AssetDatabase.DeleteAsset(spacingPath);
        }

        [Test]
        public void PrefabTemplateUtility_CreatesEditablePrefabsWithoutMissingScripts()
        {
            const string folder = "Assets/GPUIEditorTemplateTest";
            AssetDatabase.DeleteAsset(folder);

            var prefabs = GPUIPrefabTemplateUtility.CreateTemplatePrefabs(folder);
            AssetDatabase.SaveAssets();

            Assert.AreEqual(GPUIPrefabTemplateUtility.TemplateFileNames.Length, prefabs.Count);
            foreach (GameObject prefab in prefabs)
            {
                Assert.NotNull(prefab);
                Assert.AreEqual(0, GPUIEditorCompatibility.CountMissingScripts(prefab));
                if (prefab.TryGetComponent(out UiDropdown dropdown))
                    AssertDropdownTemplate(dropdown);
            }

            AssetDatabase.DeleteAsset(folder);
        }

        [Test]
        public void EnsureEventSystem_UsesInputSystemAndPreservesExistingHost()
        {
            EventSystem existing = GPUIEditorCompatibility.FindEventSystem();
            if (existing != null)
            {
                BaseInputModule[] before = existing.GetComponents<BaseInputModule>();
                InputSystemUIInputModule module = existing.GetComponent<InputSystemUIInputModule>();
                if (module == null || !module.enabled)
                    LogAssert.Expect(LogType.Warning, "GPUI requires an enabled Input System UI Input Module on the existing EventSystem. Configure it explicitly; GPUI will not replace your scene's input mappings.");
                Assert.AreSame(existing, GPUIEditorCompatibility.EnsureEventSystem());
                CollectionAssert.AreEqual(before, existing.GetComponents<BaseInputModule>());
                return;
            }

            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            try
            {
                EventSystem created = GPUIEditorCompatibility.EnsureEventSystem();
                Assert.NotNull(created);
                Assert.IsInstanceOf<InputSystemUIInputModule>(created.GetComponent<BaseInputModule>());
                Assert.AreEqual(1, created.GetComponents<BaseInputModule>().Length);
                Assert.AreSame(created, GPUIEditorCompatibility.EnsureEventSystem());
            }
            finally
            {
                Undo.RevertAllDownToGroup(group);
            }
        }

        [Test]
        public void ObjectMenus_CreateExpectedComponentTypes()
        {
            Scene previous = SceneManager.GetActiveScene();
            Object selection = Selection.activeObject;
            Scene scene = EditorSceneManager.NewPreviewScene();
            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();
            try
            {
                GameObject canvas = EditorUtility.CreateGameObjectWithHideFlags("GPUI Test Canvas",
                    HideFlags.HideAndDontSave, typeof(RectTransform));
                SceneManager.MoveGameObjectToScene(canvas, scene);
                canvas.hideFlags = HideFlags.None;
                canvas.AddComponent<Canvas>();
                Assert.AreEqual(scene, canvas.scene);
                AssertMenuCreates<UiPanel>(GPUIObjectMenus.CreatePanel, canvas);
                AssertMenuCreates<UiText>(GPUIObjectMenus.CreateText, canvas);
                AssertMenuCreates<UiImage>(GPUIObjectMenus.CreateImage, canvas);
                AssertMenuCreates<UiButton>(GPUIObjectMenus.CreateButton, canvas);
                AssertMenuCreates<UiAutoLayout>(GPUIObjectMenus.CreateAutoLayout, canvas);
                AssertMenuCreates<UiToggle>(GPUIObjectMenus.CreateToggle, canvas);
                AssertMenuCreates<UiProgressBar>(GPUIObjectMenus.CreateProgressBar, canvas);
                AssertMenuCreates<UiSlider>(GPUIObjectMenus.CreateSlider, canvas);
                AssertMenuCreates<UiInputField>(GPUIObjectMenus.CreateInputField, canvas);
                AssertMenuCreates<UiDropdown>(GPUIObjectMenus.CreateDropdown, canvas);
                AssertDropdownTemplate(Selection.activeGameObject.GetComponent<UiDropdown>());
            }
            finally
            {
                Undo.RevertAllDownToGroup(undoGroup);
                EditorSceneManager.ClosePreviewScene(scene);
                Selection.activeObject = selection;
                Assert.AreEqual(previous, SceneManager.GetActiveScene());
            }
        }

        private const string DropdownTestKey = "RedCorp.GPUI.Tests.GeneratedDropdown_OpensAndSelectsNativeOption";

        [UnityTest]
        public IEnumerator GeneratedDropdown_OpensAndSelectsNativeOption()
        {
            string folder = GPUIPlayModeTestAssets.Begin(DropdownTestKey, "GPUIDropdownPlayModeTest");
            GPUIPrefabTemplateUtility.CreateTemplatePrefabs(folder);
            AssetDatabase.SaveAssets();

            yield return new EnterPlayMode();

            folder = GPUIPlayModeTestAssets.Resume(DropdownTestKey);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{folder}/Dropdown.prefab");
            Assert.NotNull(prefab);
            EventSystem previous = EventSystem.current;
            GameObject canvasObject = new GameObject("GPUI Test Canvas", typeof(Canvas), typeof(GraphicRaycaster), typeof(UiThemeScope));
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            UiThemeScope scope = canvasObject.GetComponent<UiThemeScope>();
            EventSystem eventSystem = new GameObject("GPUI Test EventSystem", typeof(EventSystem)).GetComponent<EventSystem>();
            UiColorToken textToken = ScriptableObject.CreateInstance<UiColorToken>();
            UiColorToken backgroundToken = ScriptableObject.CreateInstance<UiColorToken>();
            UiTheme first = ScriptableObject.CreateInstance<UiTheme>();
            UiTheme second = ScriptableObject.CreateInstance<UiTheme>();
            UiTheme withoutSheet = ScriptableObject.CreateInstance<UiTheme>();
            TMPro.TMP_StyleSheet authoredSheet = ScriptableObject.CreateInstance<TMPro.TMP_StyleSheet>();
            TMPro.TMP_StyleSheet firstSheet = ScriptableObject.CreateInstance<TMPro.TMP_StyleSheet>();
            TMPro.TMP_StyleSheet secondSheet = ScriptableObject.CreateInstance<TMPro.TMP_StyleSheet>();
            try
            {
                EventSystem.current = eventSystem;
                first.SetToken(textToken, Color.red);
                first.SetToken(backgroundToken, Color.blue);
                second.SetToken(textToken, Color.green);
                second.SetToken(backgroundToken, Color.yellow);
                withoutSheet.SetToken(textToken, Color.green);
                withoutSheet.SetToken(backgroundToken, Color.yellow);
                SetThemeSheet(first, firstSheet);
                SetThemeSheet(second, secondSheet);

                GameObject instance = Object.Instantiate(prefab, canvasObject.transform);
                UiDropdown dropdown = instance.GetComponent<UiDropdown>();
                dropdown.itemText.styleSheet = authoredSheet;
                scope.SetTheme(first);
                ConfigurePopupStyle(dropdown, textToken, backgroundToken);

                dropdown.OnPointerClick(new PointerEventData(eventSystem));
                yield return null;
                UnityEngine.UI.Toggle[] options = AssertPopupAppearance(dropdown, Color.red, Color.blue);
                AssertPopupSheet(options, firstSheet);
                Assert.AreEqual(0, dropdown.value);
                GameObject selectedBefore = eventSystem.currentSelectedGameObject;
                Assert.AreSame(options[0].gameObject, selectedBefore);
                Assert.AreSame(options[1], options[0].navigation.selectOnDown);

                // Theme switches must update the visible native clones in
                // place, retaining option identities, navigation and selection.
                scope.SetTheme(second);
                CollectionAssert.AreEqual(options, AssertPopupAppearance(dropdown, Color.green, Color.yellow));
                Assert.AreSame(selectedBefore, eventSystem.currentSelectedGameObject);
                Assert.AreSame(options[1], options[0].navigation.selectOnDown);
                AssertPopupSheet(options, secondSheet);
                scope.SetTheme(withoutSheet);
                CollectionAssert.AreEqual(options, AssertPopupAppearance(dropdown, Color.green, Color.yellow));
                AssertPopupSheet(options, authoredSheet);
                Assert.AreSame(authoredSheet, dropdown.itemText.styleSheet);
                Assert.AreSame(selectedBefore, eventSystem.currentSelectedGameObject);
                scope.SetTheme(second);
                AssertPopupSheet(options, secondSheet);
                Assert.AreEqual(0, dropdown.value);
                options[1].isOn = true;
                Assert.AreEqual(1, dropdown.value);
                Assert.AreEqual("Option B", dropdown.captionText.text);

                // Retire the native popup before deferred destruction; a host
                // can be disabled and re-enabled in the same player frame.
                instance.SetActive(false);
                instance.SetActive(true);
                dropdown.Show();
                AssertPopupAppearance(dropdown, Color.green, Color.yellow);
                foreach (UnityEngine.UI.Toggle oldOption in options)
                    Assert.True(oldOption == null || !oldOption.gameObject.activeInHierarchy);
                yield return null;
                AssertPopupAppearance(dropdown, Color.green, Color.yellow);
                Assert.AreEqual(1, dropdown.value);
                instance.SetActive(false);

                // An authored UiText option label is also a legitimate native
                // template slot. Its standalone local style must not override
                // the dropdown's current owned style on the cloned option.
                UiDropdown custom = Object.Instantiate(prefab, canvasObject.transform).GetComponent<UiDropdown>();
                GameObject oldLabel = custom.itemText.gameObject;
                GameObject customLabelObject = new GameObject("Authored GPUI option", typeof(RectTransform), typeof(UiText));
                customLabelObject.transform.SetParent(oldLabel.transform.parent, false);
                UiText customLabel = customLabelObject.GetComponent<UiText>();
                customLabel.LocalStyle.color = UiColorReference.Literal(Color.magenta);
                oldLabel.SetActive(false);
                custom.itemText = customLabel;
                ConfigurePopupStyle(custom, textToken, backgroundToken);
                custom.Show();
                yield return null;
                UnityEngine.UI.Toggle[] customOptions = AssertPopupAppearance(custom, Color.green, Color.yellow);
                Assert.NotNull(customOptions[0].GetComponentInChildren<UiText>());
                scope.SetTheme(first);
                CollectionAssert.AreEqual(customOptions, AssertPopupAppearance(custom, Color.red, Color.blue));
                customOptions[1].isOn = true;
                Assert.AreEqual(1, custom.value);
            }
            finally
            {
                canvasObject.SetActive(false);
                eventSystem.gameObject.SetActive(false);
                if (previous != null)
                    EventSystem.current = previous;
                Object.Destroy(canvasObject);
                Object.Destroy(eventSystem.gameObject);
                Object.Destroy(first);
                Object.Destroy(second);
                Object.Destroy(withoutSheet);
                Object.Destroy(authoredSheet);
                Object.Destroy(firstSheet);
                Object.Destroy(secondSheet);
                Object.Destroy(textToken);
                Object.Destroy(backgroundToken);
            }

            yield return new ExitPlayMode();
            GPUIPlayModeTestAssets.Cleanup(DropdownTestKey);
        }

        private static void SetThemeSheet(UiTheme theme, TMPro.TMP_StyleSheet sheet)
        {
            SerializedObject serialized = new SerializedObject(theme);
            serialized.FindProperty("styleSheet").objectReferenceValue = sheet;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            sheet.RefreshStyles();
        }

        private static void AssertPopupSheet(UnityEngine.UI.Toggle[] options, TMPro.TMP_StyleSheet sheet)
        {
            foreach (UnityEngine.UI.Toggle option in options)
                Assert.AreSame(sheet, option.GetComponentInChildren<TMPro.TMP_Text>().styleSheet);
        }

        private static void ConfigurePopupStyle(UiDropdown dropdown, UiColorToken textToken, UiColorToken backgroundToken)
        {
            dropdown.LocalStyle.itemText.color = new UiColorReference { useToken = true, token = textToken };
            dropdown.LocalStyle.itemBackground.fillColor = new UiColorReference { useToken = true, token = backgroundToken };
            dropdown.RefreshThemeScope();
            dropdown.RefreshStyle();
        }

        private static UnityEngine.UI.Toggle[] AssertPopupAppearance(UiDropdown dropdown, Color text, Color background)
        {
            Assert.IsTrue(dropdown.IsExpanded);
            UnityEngine.UI.Toggle[] options = dropdown.GetComponentsInChildren<UnityEngine.UI.Toggle>();
            Assert.AreEqual(2, options.Length);
            foreach (UnityEngine.UI.Toggle option in options)
            {
                TMPro.TMP_Text label = option.GetComponentInChildren<TMPro.TMP_Text>();
                UiRectShape shape = option.GetComponent<UiRectShape>();
                Assert.NotNull(label);
                Assert.NotNull(shape);
                Assert.AreEqual(text, label.color);
                Assert.AreEqual(background, shape.color);
            }

            return options;
        }

        [Test]
        public void RuntimeComponents_HaveMatchingScriptFiles()
        {
            string packageRoot = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(UiTheme).Assembly).resolvedPath;
            Type[] componentTypes =
            {
                typeof(UiPanel),
                typeof(UiText),
                typeof(UiImage),
                typeof(UiButton),
                typeof(UiToggle),
                typeof(UiProgressBar),
                typeof(UiSlider),
                typeof(UiInputField),
                typeof(UiDropdown),
                typeof(UiRectShape),
                typeof(UiShadow),
                typeof(UiAutoLayout),
                typeof(UiThemeScope),
                typeof(UiThemeHierarchyWatcher),
                typeof(UiTweenRunner),
                typeof(UiVisibilityController)
            };

            List<string> missingFiles = new List<string>();
            for (int i = 0; i < componentTypes.Length; i++)
            {
                string expectedFileName = componentTypes[i].Name + ".cs";
                if (Directory.GetFiles(packageRoot, expectedFileName, SearchOption.AllDirectories).Length == 0)
                    missingFiles.Add(expectedFileName);
            }

            Assert.That(missingFiles, Is.Empty);
        }

        [Test]
        public void EditorCompatibility_RefreshOpenSceneStyledElements_AppliesStylesInEditMode()
        {
            GameObject go = new GameObject("GPUI Editor Styled Panel", typeof(RectTransform), typeof(UiRectShape), typeof(UiPanel));
            UiRectShape shape = go.GetComponent<UiRectShape>();
            UiPanel panel = go.GetComponent<UiPanel>();
            UiTheme theme = ScriptableObject.CreateInstance<UiTheme>();
            PanelStyleRole role = ScriptableObject.CreateInstance<PanelStyleRole>();
            PanelUiStyle style = ScriptableObject.CreateInstance<PanelUiStyle>();
            style.Role = role;
            style.Data.fillColor = UiColorReference.Literal(Color.green);
            theme.SetStyle(style);

            SerializedObject serializedPanel = new SerializedObject(panel);
            serializedPanel.FindProperty("authoredStyle").objectReferenceValue = style;
            serializedPanel.FindProperty("background").objectReferenceValue = shape;
            serializedPanel.ApplyModifiedPropertiesWithoutUndo();

            GPUIEditorCompatibility.RefreshOpenSceneStyledElements();

            Assert.AreEqual(Color.green, shape.color);
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(theme);
            Object.DestroyImmediate(role);
            Object.DestroyImmediate(style);
        }

        [UnityTest]
        public IEnumerator PanelValidation_DefersShadowCreationAndRefreshesAfterEditorTick()
        {
            GameObject go = new GameObject("GPUI Deferred Preview", typeof(RectTransform), typeof(UiRectShape), typeof(UiPanel));
            UiRectShape shape = go.GetComponent<UiRectShape>();
            try
            {
                Assert.IsNull(shape.Shadow);
                SerializedObject serializedPanel = new SerializedObject(go.GetComponent<UiPanel>());
                serializedPanel.FindProperty("localStyle").FindPropertyRelative("shadow").FindPropertyRelative("color").colorValue = Color.black;
                serializedPanel.ApplyModifiedProperties();

                yield return null;
                yield return null;

                Assert.NotNull(shape.Shadow);
                Assert.False(shape.Shadow.raycastTarget);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [UnityTest]
        public IEnumerator Panel_ReparentResolvesNearestTheme()
        {
            GameObject left = new GameObject("GPUI Left Scope", typeof(UiThemeScope));
            GameObject right = new GameObject("GPUI Right Scope", typeof(UiThemeScope));
            GameObject child = new GameObject("GPUI Styled Child", typeof(RectTransform), typeof(UiRectShape), typeof(UiPanel));
            UiTheme first = ScriptableObject.CreateInstance<UiTheme>();
            UiTheme second = ScriptableObject.CreateInstance<UiTheme>();
            UiColorToken token = ScriptableObject.CreateInstance<UiColorToken>();
            try
            {
                first.SetToken(token, Color.red);
                second.SetToken(token, Color.blue);
                left.GetComponent<UiThemeScope>().SetTheme(first);
                right.GetComponent<UiThemeScope>().SetTheme(second);
                UiPanel panel = child.GetComponent<UiPanel>();
                panel.LocalStyle.fillColor = new UiColorReference { useToken = true, token = token };

                child.transform.SetParent(left.transform, false);
                yield return null;
                yield return null;
                Assert.AreEqual(Color.red, child.GetComponent<UiRectShape>().color);

                child.transform.SetParent(right.transform, false);
                yield return null;
                yield return null;
                Assert.AreEqual(Color.blue, child.GetComponent<UiRectShape>().color);
            }
            finally
            {
                Object.DestroyImmediate(child);
                Object.DestroyImmediate(left);
                Object.DestroyImmediate(right);
                Object.DestroyImmediate(first);
                Object.DestroyImmediate(second);
                Object.DestroyImmediate(token);
            }
        }

        [Test]
        public void Source_DoesNotUseKnownObsoleteOrForbiddenApiText()
        {
            string packageRoot = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(UiTheme).Assembly).resolvedPath;
            // Native Selectable.currentSelectionState is protected and supported by uGUI 6000.5 and 6000.7.
            // Derived controls should use that API rather than a parallel state cache.
            string[] banned =
            {
                "FindObject" + "OfType",
                "FindObjects" + "OfType",
                "Resources.FindObjects" + "OfTypeAll",
                "GetInstance" + "ID",
                "Instance" + "ID",
                "Instance" + "Id",
                "instance" + "Id",
                "GetEntity" + "Id",
                "Entity" + "Id",
                "entity" + "Id"
            };

            List<string> violations = new List<string>();
            foreach (string file in Directory.GetFiles(packageRoot, "*.cs", SearchOption.AllDirectories))
            {
                if (Path.GetFileName(file) == "GPUIEditorTests.cs")
                    continue;

                string text = File.ReadAllText(file);
                foreach (string token in banned)
                {
                    if (text.Contains(token))
                        violations.Add($"{file}: {token}");
                }
            }

            Assert.That(violations, Is.Empty);
        }

        private static void AssertMenuCreates<TComponent>(System.Action create, GameObject canvas)
            where TComponent : Component
        {
            Selection.activeGameObject = canvas;
            Assert.AreSame(canvas, Selection.activeGameObject, "Preview Canvas selection must succeed before creating menu objects.");

            create();

            GameObject created = Selection.activeGameObject;
            Assert.NotNull(created);
            Assert.NotNull(created.GetComponent<TComponent>(), $"Expected menu to create {typeof(TComponent).Name}.");
            Assert.AreEqual(canvas.scene, created.scene);
            Assert.IsTrue(created.transform.IsChildOf(canvas.transform));
        }

        private static void AssertDropdownTemplate(UiDropdown dropdown)
        {
            Assert.NotNull(dropdown);
            Assert.NotNull(dropdown.targetGraphic);
            Assert.NotNull(dropdown.captionText);
            Assert.NotNull(dropdown.template);
            Assert.False(dropdown.template.gameObject.activeSelf);
            UnityEngine.UI.Toggle item = dropdown.template.GetComponentInChildren<UnityEngine.UI.Toggle>(true);
            Assert.NotNull(item);
            Assert.NotNull(item.targetGraphic);
            Assert.NotNull(dropdown.itemText);
            Assert.True(dropdown.itemText.transform.IsChildOf(item.transform));
            Assert.AreEqual(2, dropdown.options.Count);
            ScrollRect scroll = dropdown.template.GetComponent<ScrollRect>();
            Assert.NotNull(scroll);
            Assert.NotNull(scroll.viewport);
            Assert.NotNull(scroll.content);
            Assert.True(item.transform.IsChildOf(scroll.content));
        }
    }
}
