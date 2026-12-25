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
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEngine.TestTools;

using Object = UnityEngine.Object;

namespace RedCorp.GPUI.Tests.Editor
{
    public sealed class GPUIEditorTests
    {
        [Test]
        public void ThemeStudio_UxmlContainsRequiredSlots()
        {
            VisualTreeAsset tree = GPUIThemeStudioWindow.LoadVisualTree();
            Assert.NotNull(tree);

            VisualElement root = new VisualElement();
            tree.CloneTree(root);

            foreach (string slotName in GPUIThemeStudioWindow.RequiredSlotNames)
                Assert.NotNull(root.Q(slotName), $"Missing UXML slot '{slotName}'.");
        }

        [Test]
        public void ProjectSettingsProvider_CreatesSettingsAsset()
        {
            UiFrameworkProjectSettings settings = GPUIProjectSettingsProvider.GetOrCreateSettings();

            Assert.NotNull(settings);
            Assert.False(string.IsNullOrEmpty(AssetDatabase.GetAssetPath(settings)));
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
        public void ObjectMenus_CreateExpectedComponentTypes()
        {
            Scene previous = SceneManager.GetActiveScene();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            Object selection = Selection.activeObject;
            try
            {
                AssertMenuCreates<UiPanel>(GPUIObjectMenus.CreatePanel);
                AssertMenuCreates<UiText>(GPUIObjectMenus.CreateText);
                AssertMenuCreates<UiImage>(GPUIObjectMenus.CreateImage);
                AssertMenuCreates<UiButton>(GPUIObjectMenus.CreateButton);
                AssertMenuCreates<UiAutoLayout>(GPUIObjectMenus.CreateAutoLayout);
                AssertMenuCreates<UiToggle>(GPUIObjectMenus.CreateToggle);
                AssertMenuCreates<UiProgressBar>(GPUIObjectMenus.CreateProgressBar);
                AssertMenuCreates<UiSlider>(GPUIObjectMenus.CreateSlider);
                AssertMenuCreates<UiInputField>(GPUIObjectMenus.CreateInputField);
                AssertMenuCreates<UiDropdown>(GPUIObjectMenus.CreateDropdown);
                AssertDropdownTemplate(Selection.activeGameObject.GetComponent<UiDropdown>());
            }
            finally
            {
                SceneManager.SetActiveScene(previous);
                EditorSceneManager.CloseScene(scene, true);
                Selection.activeObject = selection;
            }
        }

        [UnityTest]
        public IEnumerator GeneratedDropdown_OpensAndSelectsNativeOption()
        {
            // Generated assets are project-local, not written to the UPM package.
            const string folder = "Assets/GPUIDropdownPlayModeTest";
            AssetDatabase.DeleteAsset(folder);
            GPUIPrefabTemplateUtility.CreateTemplatePrefabs(folder);
            AssetDatabase.SaveAssets();

            yield return new EnterPlayMode();

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{folder}/Dropdown.prefab");
            GameObject canvasObject = new GameObject("GPUI Test Canvas", typeof(Canvas), typeof(GraphicRaycaster));
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            EventSystem eventSystem = new GameObject("GPUI Test EventSystem", typeof(EventSystem)).GetComponent<EventSystem>();
            GameObject instance = Object.Instantiate(prefab, canvasObject.transform);
            UiDropdown dropdown = instance.GetComponent<UiDropdown>();
            dropdown.OnPointerClick(new PointerEventData(eventSystem));
            yield return null;

            Toggle[] options = dropdown.GetComponentsInChildren<Toggle>();
            Assert.AreEqual(2, options.Length);
            options[1].isOn = true;
            Assert.AreEqual(1, dropdown.value);
            Assert.AreEqual("Option B", dropdown.captionText.text);

            Object.Destroy(canvasObject);
            Object.Destroy(eventSystem.gameObject);
            yield return new ExitPlayMode();
            AssetDatabase.DeleteAsset(folder);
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
                "entity" + "Id",
                "currentSelection" + "State"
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

        private static void AssertMenuCreates<TComponent>(System.Action create)
            where TComponent : Component
        {
            Selection.activeGameObject = null;

            create();

            GameObject created = Selection.activeGameObject;
            Assert.NotNull(created);
            Assert.NotNull(created.GetComponent<TComponent>(), $"Expected menu to create {typeof(TComponent).Name}.");
        }

        private static void AssertDropdownTemplate(UiDropdown dropdown)
        {
            Assert.NotNull(dropdown);
            Assert.NotNull(dropdown.targetGraphic);
            Assert.NotNull(dropdown.captionText);
            Assert.NotNull(dropdown.template);
            Assert.False(dropdown.template.gameObject.activeSelf);
            Toggle item = dropdown.template.GetComponentInChildren<Toggle>(true);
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
