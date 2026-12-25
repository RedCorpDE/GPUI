using System.Collections;
using NUnit.Framework;
using RedCorp.GPUI.Editor;
using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace RedCorp.GPUI.Tests.Editor
{
    public sealed class GPUITabsEditorTests
    {
        [UnityTearDown]
        public IEnumerator CleanupPlayModeFixture()
        {
            if (string.IsNullOrEmpty(SessionState.GetString("RedCorp.GPUI.Tests.SettingsTabsReference_PersistsNativeNavigationSelectionAndPanelState", string.Empty)))
                yield break;
            if (EditorApplication.isPlaying)
                yield return new ExitPlayMode();
            GPUIPlayModeTestAssets.Cleanup("RedCorp.GPUI.Tests.SettingsTabsReference_PersistsNativeNavigationSelectionAndPanelState");
        }

        [UnityTest]
        public IEnumerator SettingsTabsReference_PersistsNativeNavigationSelectionAndPanelState()
        {
            string folder = GPUIPlayModeTestAssets.Begin("RedCorp.GPUI.Tests.SettingsTabsReference_PersistsNativeNavigationSelectionAndPanelState", "GPUITabsReferenceTest");
            GPUIStarterKitAssets kit = GPUIStarterKit.GetOrCreate(folder);
            Scene before = SceneManager.GetActiveScene();
            int rootCount = before.rootCount;
            int sceneCount = SceneManager.sceneCount;
            GameObject prefab = GPUITabsReferenceUtility.CreateSettingsTabsPrefab(kit, folder, folder);
            string prefabPath = AssetDatabase.GetAssetPath(prefab);
            string guid = AssetDatabase.AssetPathToGUID(prefabPath);
            Assert.AreEqual(before, SceneManager.GetActiveScene());
            Assert.AreEqual(sceneCount, SceneManager.sceneCount);
            Assert.AreEqual(rootCount, before.rootCount);
            GameObject duplicate = GPUITabsReferenceUtility.CreateSettingsTabsPrefab(kit, folder, folder);
            Assert.AreNotEqual(prefabPath, AssetDatabase.GetAssetPath(duplicate));
            Assert.AreEqual(guid, AssetDatabase.AssetPathToGUID(prefabPath));
            AssetDatabase.ImportAsset(prefabPath, ImportAssetOptions.ForceUpdate);
            Assert.True(AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath).GetComponentInChildren<UiTabs>(true).HasValidConfiguration);
            Assert.AreEqual(0, GPUIEditorCompatibility.CountMissingScripts(prefab));

            GameObject editable = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            try
            {
                UiTabs editableTabs = editable.GetComponentInChildren<UiTabs>();
                UiTab selected = editableTabs.SelectedTab;
                Assert.True(GPUITabsReferenceUtility.TryAddEmptyTab(editableTabs, "extra", "Extra", out string error), error);
                Assert.AreEqual(3, editableTabs.Tabs.Count);
                Assert.AreSame(selected, editableTabs.SelectedTab);
                Assert.AreEqual(0, editableTabs.Tabs[2].Panel.childCount);
                Assert.AreEqual(3, editableTabs.TabBar.GetComponent<UiToolbar>().Actions.Count);
                Assert.False(GPUITabsReferenceUtility.TryAddEmptyTab(editableTabs, "extra", "Duplicate", out _));
                Assert.AreEqual(3, editableTabs.Tabs.Count);
                Undo.PerformUndo();
                Assert.True(editableTabs.HasValidConfiguration);
                Assert.AreEqual(2, editableTabs.Tabs.Count);
                Assert.AreEqual(2, AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath).GetComponentInChildren<UiTabs>(true).Tabs.Count);
            }
            finally
            {
                Object.DestroyImmediate(editable);
            }

            yield return new EnterPlayMode();
            folder = GPUIPlayModeTestAssets.Resume("RedCorp.GPUI.Tests.SettingsTabsReference_PersistsNativeNavigationSelectionAndPanelState");
            prefabPath = $"{folder}/Settings Tabs Reference.prefab";
            GameObject canvas = new GameObject("Settings Tabs Test Canvas", typeof(Canvas), typeof(GraphicRaycaster));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            GameObject playPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            Assert.NotNull(playPrefab);
            GameObject instance = Object.Instantiate(playPrefab, canvas.transform);
            UiTabs tabs = instance.GetComponentInChildren<UiTabs>();
            UiTab appearance = tabs.SelectedTab;
            UiTab preview = appearance.Button.navigation.selectOnRight.GetComponent<UiTab>();
            Assert.AreEqual("appearance", appearance.Key);
            Assert.AreEqual("preview-level", preview.Key);
            Assert.AreSame(appearance.Button, preview.Button.navigation.selectOnLeft);
            Assert.False(preview.Panel.gameObject.activeSelf);
            UiThemeScope scope = instance.GetComponent<UiThemeScope>();
            UiButton[] themeButtons = appearance.Panel.GetComponentsInChildren<UiButton>();
            themeButtons[1].onClick.Invoke();
            Assert.AreEqual("Dark", scope.Theme.name);

            preview.Button.onClick.Invoke();
            Assert.AreSame(preview, tabs.SelectedTab);
            Assert.True(preview.SelectedIndicator.gameObject.activeSelf);
            Assert.False(appearance.SelectedIndicator.gameObject.activeSelf);
            UiSlider slider = preview.Panel.GetComponentInChildren<UiSlider>();
            UiProgressBar meter = preview.Panel.GetComponentInChildren<UiProgressBar>();
            slider.value = 0.8f;
            Assert.AreEqual(0.8f, meter.Value, 0.001f);
            appearance.Button.onClick.Invoke();
            preview.Button.onClick.Invoke();
            Assert.AreEqual(0.8f, slider.value, 0.001f);
            Assert.AreEqual(0.8f, meter.Value, 0.001f);

            Object.Destroy(canvas);
            yield return new ExitPlayMode();
            GPUIPlayModeTestAssets.Cleanup("RedCorp.GPUI.Tests.SettingsTabsReference_PersistsNativeNavigationSelectionAndPanelState");
        }
    }
}
