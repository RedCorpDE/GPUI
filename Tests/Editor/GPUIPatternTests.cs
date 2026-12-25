using System.Collections;
using NUnit.Framework;
using RedCorp.GPUI.Editor;
using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace RedCorp.GPUI.Tests.Editor
{
    public sealed class GPUIPatternTests
    {
        [Test]
        public void GeneratedTemplates_PersistExplicitCardAndToolbarRegions()
        {
            string folder = AssetDatabase.GenerateUniqueAssetPath("Assets/GPUICompositionTemplateTest");
            try
            {
                GPUIPrefabTemplateUtility.CreateTemplatePrefabs(folder);
                string cardPath = $"{folder}/Card.prefab";
                string toolbarPath = $"{folder}/Toolbar.prefab";
                AssetDatabase.ImportAsset(cardPath, ImportAssetOptions.ForceUpdate);
                AssetDatabase.ImportAsset(toolbarPath, ImportAssetOptions.ForceUpdate);
                UiCard card = AssetDatabase.LoadAssetAtPath<GameObject>(cardPath).GetComponent<UiCard>();
                UiToolbar toolbar = AssetDatabase.LoadAssetAtPath<GameObject>(toolbarPath).GetComponent<UiToolbar>();
                Assert.True(card.HasValidRegions);
                Assert.True(card.FooterBottom);
                Assert.False(card.Footer.gameObject.activeSelf);
                Assert.True(toolbar.HasValidRegions);
                Assert.AreEqual(1f, toolbar.Spacer.GetComponent<LayoutElement>().flexibleWidth);
                Assert.AreEqual(0, GPUIEditorCompatibility.CountMissingScripts(card.gameObject));
                Assert.AreEqual(0, GPUIEditorCompatibility.CountMissingScripts(toolbar.gameObject));

                // Regeneration never overwrites the existing project-owned assets.
                string guid = AssetDatabase.AssetPathToGUID(cardPath);
                GPUIPrefabTemplateUtility.CreateTemplatePrefabs(folder);
                Assert.AreEqual(guid, AssetDatabase.AssetPathToGUID(cardPath));
                Assert.True(AssetDatabase.LoadAssetAtPath<GameObject>(cardPath).GetComponent<UiCard>().HasValidRegions);
            }
            finally
            {
                AssetDatabase.DeleteAsset(folder);
            }
        }

        [UnityTearDown]
        public IEnumerator CleanupPlayModeFixture()
        {
            if (string.IsNullOrEmpty(SessionState.GetString("RedCorp.GPUI.Tests.SettingsReference_PersistsRealThemeActionsAndPreviewValue", string.Empty)))
                yield break;
            if (EditorApplication.isPlaying)
                yield return new ExitPlayMode();
            GPUIPlayModeTestAssets.Cleanup("RedCorp.GPUI.Tests.SettingsReference_PersistsRealThemeActionsAndPreviewValue");
        }

        [UnityTest]
        public IEnumerator SettingsReference_PersistsRealThemeActionsAndPreviewValue()
        {
            string folder = GPUIPlayModeTestAssets.Begin("RedCorp.GPUI.Tests.SettingsReference_PersistsRealThemeActionsAndPreviewValue", "GPUISettingsReferenceTest");
            GPUIStarterKitAssets kit = GPUIStarterKit.GetOrCreate(folder);
            string prefabPath = $"{folder}/Settings Reference.prefab";
            GameObject source = GPUIPatternTemplateUtility.CreateSettingsPanelObject(kit, folder);
            try
            {
                GPUIEditorCompatibility.SavePrefab(source, prefabPath);
                AssetDatabase.SaveAssets();
            }
            finally
            {
                Object.DestroyImmediate(source);
            }

            yield return new EnterPlayMode();
            folder = GPUIPlayModeTestAssets.Resume("RedCorp.GPUI.Tests.SettingsReference_PersistsRealThemeActionsAndPreviewValue");
            prefabPath = $"{folder}/Settings Reference.prefab";
            GameObject canvas = new GameObject("Settings Reference Test Canvas", typeof(Canvas), typeof(GraphicRaycaster));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            GameObject playPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            Assert.NotNull(playPrefab);
            GameObject reference = Object.Instantiate(playPrefab, canvas.transform);
            UiCard card = reference.GetComponent<UiCard>();
            UiToolbar toolbar = reference.GetComponentInChildren<UiToolbar>();
            UiThemeScope scope = reference.GetComponent<UiThemeScope>();
            UiSlider slider = reference.GetComponentInChildren<UiSlider>();
            UiProgressBar meter = reference.GetComponentInChildren<UiProgressBar>();
            UiButton light = toolbar.Leading.GetComponentInChildren<UiButton>();
            UiButton dark = toolbar.Trailing.GetComponentInChildren<UiButton>();
            Assert.True(card.HasValidRegions);
            Assert.True(toolbar.HasValidRegions);
            Assert.AreSame(dark, light.navigation.selectOnRight);
            Assert.AreSame(light, dark.navigation.selectOnLeft);
            Assert.AreSame(slider, dark.navigation.selectOnUp);
            Assert.AreEqual("Light", scope.Theme.name);
            dark.onClick.Invoke();
            Assert.AreEqual("Dark", scope.Theme.name);
            light.onClick.Invoke();
            Assert.AreEqual("Light", scope.Theme.name);
            slider.value = 0.8f;
            Assert.AreEqual(0.8f, meter.Value, 0.001f);
            Assert.AreEqual(0, reference.GetComponentsInChildren<UnityEngine.EventSystems.EventSystem>(true).Length);
            Object.Destroy(canvas);
            yield return new ExitPlayMode();
            GPUIPlayModeTestAssets.Cleanup("RedCorp.GPUI.Tests.SettingsReference_PersistsRealThemeActionsAndPreviewValue");
        }
    }
}
