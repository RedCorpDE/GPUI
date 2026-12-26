using System;
using RedCorp.GPUI.Runtime;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace RedCorp.GPUI.Editor
{
    /// <summary>
    /// An actual native two-tab settings reference. The displayed values
    /// are demo state, not persisted game or application preferences.
    /// </summary>
    public static class GPUITabsReferenceUtility
    {
        [MenuItem("GameObject/UI/Red Corp/Modular General Purpose UI Framework/Patterns/Settings Tabs Reference", false, 47)]
        public static void AddTabsToScene()
        {
            if (GPUIObjectMenus.TryInstantiateTemplate("Settings Tabs Reference.prefab"))
                return;

            try
            {
                GPUIStarterKitAssets kit = GPUIStarterKit.GetOrCreate(GPUIStarterKit.DefaultFolder);
                GPUIPatternTemplateUtility.AddToScene(() => CreateSettingsTabsReference(kit, GPUIStarterKit.DefaultFolder));
            }
            catch (Exception exception)
            {
                EditorUtility.DisplayDialog("GPUI Settings Tabs Reference", exception.Message, "OK");
            }
        }

        [MenuItem("Red Corp/Modular General Purpose UI Framework/Create Settings Tabs Reference Prefab")]
        public static void CreateReferencePrefab()
        {
            try
            {
                GPUIStarterKitAssets kit = GPUIStarterKit.GetOrCreate(GPUIStarterKit.DefaultFolder);
                GameObject prefab = CreateSettingsTabsPrefab(kit, GPUIStarterKit.DefaultFolder, GPUIPrefabTemplateUtility.GeneratedTemplateFolder);
                Selection.activeObject = prefab;
                EditorGUIUtility.PingObject(prefab);
            }
            catch (Exception exception)
            {
                EditorUtility.DisplayDialog("GPUI Settings Tabs Reference", exception.Message, "OK");
            }
        }

        public static GameObject CreateSettingsTabsPrefab(GPUIStarterKitAssets kit, string kitFolder, string targetFolder)
        {
            if (string.IsNullOrEmpty(targetFolder) || !targetFolder.StartsWith("Assets/", StringComparison.Ordinal) ||
                targetFolder.EndsWith("/", StringComparison.Ordinal) || targetFolder.Contains("..") || targetFolder.Contains("\\"))
                throw new ArgumentException("Choose a project-owned folder under Assets.", nameof(targetFolder));
            if (PrefabStageUtility.GetCurrentPrefabStage() != null)
                throw new InvalidOperationException("Create reference prefabs from a regular scene, outside Prefab Stage.");

            GPUIPrefabTemplateUtility.EnsureFolder(targetFolder);
            UnityEngine.Object previousSelection = Selection.activeObject;
            Scene temporary = EditorSceneManager.NewPreviewScene();
            try
            {
                if (!temporary.IsValid())
                    throw new InvalidOperationException("Could not create the temporary reference preview scene.");
                GameObject prefab = GPUIPrefabTemplateUtility.SavePrefab(
                    CreateSettingsTabsReference(kit, kitFolder, temporary), $"{targetFolder}/Settings Tabs Reference.prefab");
                if (prefab == null)
                    throw new InvalidOperationException("Could not save the Settings Tabs Reference prefab.");
                return prefab;
            }
            finally
            {
                if (temporary.IsValid())
                    EditorSceneManager.ClosePreviewScene(temporary);
                Selection.activeObject = previousSelection;
            }
        }

        public static GameObject CreateSettingsTabsReference(GPUIStarterKitAssets kit, string kitFolder) =>
            CreateSettingsTabsReference(kit, kitFolder, default);

        private static GameObject CreateSettingsTabsReference(GPUIStarterKitAssets kit, string kitFolder, Scene scene)
        {
            if (kit == null || kit.Light == null || kit.Dark == null)
                throw new ArgumentException("Create a complete GPUI Starter Kit first.", nameof(kit));

            GameObject root = GPUIPatternTemplateUtility.CreateCardObject(scene);
            try
            {
                root.name = "GPUI Settings Tabs Reference";
                root.GetComponent<RectTransform>().sizeDelta = new Vector2(560f, 340f);
                UiCard card = root.GetComponent<UiCard>();
                UiThemeScope scope = root.AddComponent<UiThemeScope>();
                scope.SetTheme(kit.Light);
                PanelUiStyle panelStyle = GPUIPatternTemplateUtility.RequireStyle<PanelUiStyle>(kit.Light, kitFolder, UiStyleAssetType.Panel);
                TextUiStyle textStyle = GPUIPatternTemplateUtility.RequireStyle<TextUiStyle>(kit.Light, kitFolder, UiStyleAssetType.Text);
                AutoLayoutUiStyle layoutStyle = GPUIPatternTemplateUtility.RequireStyle<AutoLayoutUiStyle>(kit.Light, kitFolder, UiStyleAssetType.AutoLayout);
                ButtonUiStyle buttonStyle = GPUIPatternTemplateUtility.RequireStyle<ButtonUiStyle>(kit.Light, kitFolder, UiStyleAssetType.Button);
                SliderUiStyle sliderStyle = GPUIPatternTemplateUtility.RequireStyle<SliderUiStyle>(kit.Light, kitFolder, UiStyleAssetType.Slider);
                ProgressBarUiStyle meterStyle = GPUIPatternTemplateUtility.RequireStyle<ProgressBarUiStyle>(kit.Light, kitFolder, UiStyleAssetType.ProgressBar);

                GPUIPatternTemplateUtility.AssignStyle(root.GetComponent<UiPanel>(), panelStyle);
                GPUIPatternTemplateUtility.AddText(card.Header, "Settings tabs", textStyle.Data.color, 24f, FontStyles.Bold, 32f);
                RectTransform host = GPUIPatternTemplateUtility.CreateRegion(card.Content, "Tabs", UiAutoLayoutDirection.Vertical, true);
                host.GetComponent<LayoutElement>().flexibleHeight = 1f;
                UiTabs controller = host.gameObject.AddComponent<UiTabs>();

                GameObject barObject = GPUIPatternTemplateUtility.CreateToolbarObject(root.scene);
                barObject.name = "Tab Bar";
                barObject.transform.SetParent(host, false);
                barObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
                UiToolbar bar = barObject.GetComponent<UiToolbar>();
                RectTransform panels = GPUIPatternTemplateUtility.CreateRegion(host, "Panels", UiAutoLayoutDirection.Vertical, true);
                panels.GetComponent<LayoutElement>().flexibleHeight = 1f;
                RectTransform appearance = GPUIPatternTemplateUtility.CreateRegion(panels, "Appearance Panel", UiAutoLayoutDirection.Vertical, true);
                RectTransform preview = GPUIPatternTemplateUtility.CreateRegion(panels, "Preview Panel", UiAutoLayoutDirection.Vertical, true);

                UiTab appearanceTab = AddTab(bar.Leading, "appearance", "Appearance", appearance, buttonStyle);
                UiTab previewTab = AddTab(bar.Leading, "preview-level", "Preview level", preview, buttonStyle);
                if (!bar.ConfigureNavigation(new[] { appearanceTab.Button, previewTab.Button }))
                    throw new InvalidOperationException("The generated tab bar navigation is invalid.");

                GPUIPatternTemplateUtility.AddText(appearance, "Choose theme preview", textStyle.Data.color, 18f, FontStyles.Normal, 30f);
                GameObject themeToolbarObject = GPUIPatternTemplateUtility.CreateToolbarObject(root.scene);
                themeToolbarObject.transform.SetParent(appearance, false);
                themeToolbarObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
                UiToolbar themeToolbar = themeToolbarObject.GetComponent<UiToolbar>();
                UiButton light = GPUIPatternTemplateUtility.AddButton(themeToolbar.Leading, "Light", buttonStyle);
                UiButton dark = GPUIPatternTemplateUtility.AddButton(themeToolbar.Trailing, "Dark", buttonStyle);
                UnityEventTools.AddObjectPersistentListener(light.onClick, scope.SetTheme, kit.Light);
                UnityEventTools.AddObjectPersistentListener(dark.onClick, scope.SetTheme, kit.Dark);
                if (!themeToolbar.ConfigureNavigation(new[] { light, dark }))
                    throw new InvalidOperationException("The generated theme toolbar navigation is invalid.");

                GPUIPatternTemplateUtility.AddText(preview, "Preview level", textStyle.Data.color, 18f, FontStyles.Normal, 30f);
                UiSlider slider = GPUIPatternTemplateUtility.AddControl(preview, UiStyleAssetType.Slider, sliderStyle, 36f).GetComponent<UiSlider>();
                UiProgressBar meter = GPUIPatternTemplateUtility.AddControl(preview, UiStyleAssetType.ProgressBar, meterStyle, 28f).GetComponent<UiProgressBar>();
                UnityEventTools.AddPersistentListener(slider.onValueChanged, meter.SetValue);
                slider.value = 0.5f;
                meter.SetValue(0.5f);

                GPUIPatternTemplateUtility.SetVerticalNavigation(appearanceTab.Button, null, light);
                GPUIPatternTemplateUtility.SetVerticalNavigation(previewTab.Button, null, slider);
                GPUIPatternTemplateUtility.SetVerticalNavigation(light, appearanceTab.Button, appearanceTab.Button);
                GPUIPatternTemplateUtility.SetVerticalNavigation(dark, appearanceTab.Button, appearanceTab.Button);
                GPUIPatternTemplateUtility.SetVerticalNavigation(slider, previewTab.Button, previewTab.Button);

                if (!controller.TryConfigure(barObject.GetComponent<RectTransform>(), panels, new[] { appearanceTab, previewTab }, appearanceTab))
                    throw new InvalidOperationException("The generated tab set is invalid.");

                foreach (UiAutoLayout layout in root.GetComponentsInChildren<UiAutoLayout>(true))
                {
                    layout.LocalStyle.gap = layoutStyle.Data.gap;
                    layout.RefreshThemeScope();
                    layout.RefreshStyle();
                }

                LayoutRebuilder.ForceRebuildLayoutImmediate(root.GetComponent<RectTransform>());
                return root;
            }
            catch
            {
                UnityEngine.Object.DestroyImmediate(root);
                throw;
            }
        }

        /// <summary>
        /// Add a clean new tab to a toolbar-based authored host. The operation
        /// preserves the existing selected panel and native exits, and never
        /// duplicates a user button's persistent command or panel contents.
        /// </summary>
        public static bool TryAddEmptyTab(UiTabs controller, string key, string label, out string error)
        {
            error = null;
            key = key?.Trim();
            label = label?.Trim();
            if (Application.isPlaying || controller == null || !controller.HasValidConfiguration ||
                controller.SelectedTab == null || string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(label))
            {
                error = "Choose a valid authored tabs host, a unique key and a visible label.";
                return false;
            }

            UiToolbar toolbar = controller.TabBar.GetComponent<UiToolbar>();
            if (toolbar == null || !toolbar.HasValidRegions || toolbar.Actions == null ||
                toolbar.Actions.Count != controller.Tabs.Count)
            {
                error = "This command requires a toolbar whose configured actions are exactly the tab buttons. Add custom tabs manually for other layouts.";
                return false;
            }

            int count = controller.Tabs.Count;
            UiTab[] items = new UiTab[count + 1];
            Button[] actions = new Button[count + 1];
            for (int i = 0; i < count; i++)
            {
                items[i] = controller.Tabs[i];
                actions[i] = items[i].Button;
                if (string.Equals(items[i].Key, key, StringComparison.Ordinal))
                {
                    error = "A tab already uses this key.";
                    return false;
                }
                if (toolbar.Actions[i] != actions[i] || !actions[i].transform.IsChildOf(toolbar.Leading))
                {
                    error = "The toolbar must contain its registered tab buttons in the Leading group and in the same order. Correct the layout/order or add the tab manually.";
                    return false;
                }
            }

            Selectable leftExit = toolbar.LeftExit;
            Selectable rightExit = toolbar.RightExit;
            UiTab selected = controller.SelectedTab;
            if (!(selected.Button is UiButton styledButton))
            {
                error = "Add Empty Tab uses the GPUI-authored reference. Register native Button tabs manually.";
                return false;
            }
            ButtonUiStyle style = new SerializedObject(styledButton).FindProperty("authoredStyle")?.objectReferenceValue as ButtonUiStyle;

            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Add GPUI Tab");
            Transform[] hierarchy = controller.GetComponentsInChildren<Transform>(true);
            var modified = new System.Collections.Generic.List<UnityEngine.Object> { controller, toolbar };
            foreach (Transform child in hierarchy)
                modified.Add(child.gameObject);
            for (int i = 0; i < count; i++)
                modified.Add(actions[i]);
            Undo.RegisterCompleteObjectUndo(modified.ToArray(), "Add GPUI Tab");

            try
            {
                RectTransform panel = GPUIPatternTemplateUtility.CreateRegion(controller.PanelHost, label + " Panel", UiAutoLayoutDirection.Vertical, true);
                Undo.RegisterCreatedObjectUndo(panel.gameObject, "Create GPUI Tab Panel");
                UiAutoLayout referenceLayout = selected.Panel.GetComponent<UiAutoLayout>();
                if (referenceLayout != null)
                {
                    UiAutoLayout layout = panel.GetComponent<UiAutoLayout>();
                    layout.LocalStyle.gap = referenceLayout.LocalStyle.gap;
                    layout.RefreshThemeScope();
                    layout.RefreshStyle();
                }

                UiTab tab = AddTab(toolbar.Leading, key, label, panel, style);
                Undo.RegisterCreatedObjectUndo(tab.gameObject, "Create GPUI Tab Button");
                items[count] = tab;
                actions[count] = tab.Button;
                if (!controller.TryConfigure(controller.TabBar, controller.PanelHost, items, selected) ||
                    !toolbar.ConfigureNavigation(actions, leftExit, rightExit))
                    throw new InvalidOperationException("The tab regions or button navigation could not be configured.");

                foreach (UnityEngine.Object item in modified)
                    PrefabUtility.RecordPrefabInstancePropertyModifications(item);
                Undo.CollapseUndoOperations(group);
                return true;
            }
            catch (Exception exception)
            {
                Undo.RevertAllDownToGroup(group);
                error = exception.Message;
                return false;
            }
        }

        private static UiTab AddTab(RectTransform parent, string key, string label, RectTransform panel, ButtonUiStyle style)
        {
            UiButton button = GPUIPatternTemplateUtility.AddButton(parent, label, style);
            try
            {
                LayoutElement sizing = button.GetComponent<LayoutElement>();
                sizing.minWidth = sizing.preferredWidth = 180f;
                // The marker is deliberately separate from Selectable's highlighted,
                // focused or pressed style. Its color uses the existing label token.
                GameObject indicator = GPUIPrefabTemplateUtility.CreateRectObject("Selected Indicator", button.gameObject.scene);
                indicator.AddComponent<UiRectShape>();
                indicator.AddComponent<UiPanel>();
                indicator.transform.SetParent(button.transform, false);
                RectTransform rect = indicator.GetComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.right;
                rect.offsetMin = new Vector2(12f, 3f);
                rect.offsetMax = new Vector2(-12f, 6f);
                UiRectShape shape = indicator.GetComponent<UiRectShape>();
                shape.raycastTarget = false;
                indicator.AddComponent<LayoutElement>().ignoreLayout = true;
                UiPanel marker = indicator.GetComponent<UiPanel>();
                marker.LocalStyle.fillColor = style != null ? style.Data.normal.label.color : button.LocalStyle.normal.label.color;
                marker.LocalStyle.cornerRadius = Vector4.zero;
                marker.RefreshThemeScope();
                marker.RefreshStyle();
                UiTab tab = button.gameObject.AddComponent<UiTab>();
                if (!tab.TryConfigure(key, panel, shape))
                    throw new InvalidOperationException("The generated tab indicator or panel is invalid.");
                return tab;
            }
            catch
            {
                UnityEngine.Object.DestroyImmediate(button.gameObject);
                throw;
            }
        }
    }
}
