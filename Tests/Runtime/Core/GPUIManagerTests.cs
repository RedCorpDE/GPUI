using NUnit.Framework;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUIManagerTests
    {
        [Test]
        public void Register_RefreshesElementWithActivePalette()
        {
            GameObject go = new GameObject("Manager");
            try
            {
                GPUIManager manager = go.AddComponent<GPUIManager>();
                GPUIPalette palette = ScriptableObject.CreateInstance<GPUIPalette>();
                TestElement element = new TestElement();

                manager.ActivePalette = palette;
                manager.Register(element);

                Assert.AreSame(palette, element.LastPalette);
                Assert.AreEqual(1, element.RefreshCount);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void SetPalette_RefreshesRegisteredElements()
        {
            GameObject go = new GameObject("Manager");
            try
            {
                GPUIManager manager = go.AddComponent<GPUIManager>();
                GPUIPalette first = ScriptableObject.CreateInstance<GPUIPalette>();
                GPUIPalette second = ScriptableObject.CreateInstance<GPUIPalette>();
                TestElement element = new TestElement();

                manager.ActivePalette = first;
                manager.Register(element);
                manager.ActivePalette = second;

                Assert.AreSame(second, element.LastPalette);
                Assert.AreEqual(2, element.RefreshCount);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void Unregister_StopsPaletteRefresh()
        {
            GameObject go = new GameObject("Manager");
            try
            {
                GPUIManager manager = go.AddComponent<GPUIManager>();
                GPUIPalette first = ScriptableObject.CreateInstance<GPUIPalette>();
                GPUIPalette second = ScriptableObject.CreateInstance<GPUIPalette>();
                TestElement element = new TestElement();

                manager.ActivePalette = first;
                manager.Register(element);
                manager.Unregister(element);
                manager.ActivePalette = second;

                Assert.AreSame(first, element.LastPalette);
                Assert.AreEqual(1, element.RefreshCount);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void DiscoverSceneElements_RegistersElementsAndBackHandlers()
        {
            GameObject managerObject = new GameObject("Manager");
            GameObject imageObject = new GameObject("Image", typeof(RectTransform));
            GameObject windowObject = new GameObject("Window", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                GPUIManager manager = managerObject.AddComponent<GPUIManager>();
                imageObject.AddComponent<GPUIImage>();
                GPUIWindow window = windowObject.AddComponent<GPUIWindow>();

                manager.DiscoverSceneElements();

                Assert.GreaterOrEqual(manager.RegisteredElementCount, 2);
                Assert.GreaterOrEqual(manager.RegisteredBackHandlerCount, 1);
                Assert.IsTrue(window.CanHandleBack);
            }
            finally
            {
                Object.DestroyImmediate(managerObject);
                Object.DestroyImmediate(imageObject);
                Object.DestroyImmediate(windowObject);
            }
        }

        [Test]
        public void ApplyCursor_StoresRequestedCursorToken()
        {
            GameObject go = new GameObject("Manager");
            try
            {
                GPUIManager manager = go.AddComponent<GPUIManager>();

                Assert.IsFalse(manager.ApplyCursor(GPUICursorToken.Interactable));
                Assert.AreEqual(GPUICursorToken.Interactable, manager.ActiveCursorToken);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        private sealed class TestElement : IGPUIElement
        {
            public GPUIPalette LastPalette;
            public int RefreshCount;

            public GPUISkin Skin => null;
            public bool UsePaletteDefaultSkinWhenUnset => false;
            public string PaletteDefaultSkinId => null;

            public void RefreshAppearance(GPUIPalette palette)
            {
                LastPalette = palette;
                RefreshCount++;
            }
        }
    }
}
