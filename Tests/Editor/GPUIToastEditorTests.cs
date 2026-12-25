using NUnit.Framework;
using RedCorp.GPUI.Editor;
using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

namespace RedCorp.GPUI.Tests.Editor
{
    public sealed class GPUIToastEditorTests
    {
        [Test]
        public void GeneratedToastHost_PrefabKeepsEditableInactiveTemplateAndNoInputInfrastructure()
        {
            string folder = AssetDatabase.GenerateUniqueAssetPath("Assets/GPUIToastTemplateTest");
            try
            {
                GPUIPrefabTemplateUtility.CreateTemplatePrefabs(folder);
                string path = $"{folder}/Toast Host.prefab";
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.NotNull(prefab);
                UiToastHost host = prefab.GetComponent<UiToastHost>();
                Assert.True(host.HasValidConfiguration);
                Assert.False(host.Template.gameObject.activeSelf);
                Assert.AreEqual(0, host.VisibleCount);
                Assert.AreEqual(0, host.QueuedCount);
                Assert.AreEqual(0, prefab.GetComponentsInChildren<EventSystem>(true).Length);
                Assert.AreEqual(0, GPUIEditorCompatibility.CountMissingScripts(prefab));

                string guid = AssetDatabase.AssetPathToGUID(path);
                GPUIPrefabTemplateUtility.CreateTemplatePrefabs(folder);
                Assert.AreEqual(guid, AssetDatabase.AssetPathToGUID(path));
            }
            finally
            {
                AssetDatabase.DeleteAsset(folder);
            }
        }
    }
}
