using System.Collections;
using NUnit.Framework;
using RedCorp.GPUI.Editor;
using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace RedCorp.GPUI.Tests.Editor
{
    public sealed class GPUIModalEditorTests
    {
        [UnityTearDown]
        public IEnumerator CleanupPlayModeFixture()
        {
            if (string.IsNullOrEmpty(SessionState.GetString("RedCorp.GPUI.Tests.ModalReference_PrefabPersistsRealOpenAndCloseActions", string.Empty)))
                yield break;
            if (EditorApplication.isPlaying)
                yield return new ExitPlayMode();
            GPUIPlayModeTestAssets.Cleanup("RedCorp.GPUI.Tests.ModalReference_PrefabPersistsRealOpenAndCloseActions");
        }

        [UnityTest]
        public IEnumerator ModalReference_PrefabPersistsRealOpenAndCloseActions()
        {
            string folder = GPUIPlayModeTestAssets.Begin("RedCorp.GPUI.Tests.ModalReference_PrefabPersistsRealOpenAndCloseActions", "GPUIModalReferenceTest");
            GPUIStarterKitAssets kit = GPUIStarterKit.GetOrCreate(folder);
            string prefabPath = $"{folder}/Modal Reference.prefab";
            GameObject source = GPUIModalReferenceUtility.CreateModalReferenceObject(kit, folder);
            try
            {
                UiModal authored = source.GetComponent<UiModal>();
                Assert.True(authored.HasValidConfiguration);
                Assert.False(authored.Overlay.gameObject.activeSelf);
                GPUIEditorCompatibility.SavePrefab(source, prefabPath);
                AssetDatabase.SaveAssets();
                AssetDatabase.ImportAsset(prefabPath, ImportAssetOptions.ForceUpdate);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                Assert.True(prefab.GetComponent<UiModal>().HasValidConfiguration);
                Assert.AreEqual(0, prefab.GetComponentsInChildren<EventSystem>(true).Length);
                Assert.AreEqual(0, GPUIEditorCompatibility.CountMissingScripts(prefab));
            }
            finally
            {
                Object.DestroyImmediate(source);
            }

            yield return new EnterPlayMode();
            folder = GPUIPlayModeTestAssets.Resume("RedCorp.GPUI.Tests.ModalReference_PrefabPersistsRealOpenAndCloseActions");
            prefabPath = $"{folder}/Modal Reference.prefab";
            EventSystem events = EventSystem.current;
            GameObject temporaryEvents = null;
            if (events == null)
            {
                temporaryEvents = new GameObject("Modal Reference Test Events", typeof(EventSystem));
                events = temporaryEvents.GetComponent<EventSystem>();
            }
            GameObject previous = events.currentSelectedGameObject;
            GameObject canvas = new GameObject("Modal Reference Test Canvas", typeof(Canvas), typeof(GraphicRaycaster));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            GameObject playPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            Assert.NotNull(playPrefab);
            GameObject instance = Object.Instantiate(playPrefab, canvas.transform);
            UiModal modal = instance.GetComponent<UiModal>();
            UiButton opener = modal.Background.GetComponentInChildren<UiButton>();
            UiButton closer = modal.Overlay.GetComponentInChildren<UiButton>(true);
            events.SetSelectedGameObject(opener.gameObject);
            opener.onClick.Invoke();
            Assert.True(modal.IsOpen);
            Assert.AreSame(closer.gameObject, events.currentSelectedGameObject);
            closer.onClick.Invoke();
            Assert.False(modal.IsOpen);
            Assert.AreSame(opener.gameObject, events.currentSelectedGameObject);
            events.SetSelectedGameObject(previous);
            Object.Destroy(canvas);
            if (temporaryEvents != null)
                Object.Destroy(temporaryEvents);
            yield return new ExitPlayMode();
            GPUIPlayModeTestAssets.Cleanup("RedCorp.GPUI.Tests.ModalReference_PrefabPersistsRealOpenAndCloseActions");
        }
    }
}
