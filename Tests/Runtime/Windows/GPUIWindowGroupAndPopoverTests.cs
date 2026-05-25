using NUnit.Framework;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUIWindowGroupAndPopoverTests
    {
        [Test]
        public void WindowGroup_ShowIndexShowsOnlySelectedWindow()
        {
            GameObject groupObject = new GameObject("Group");
            GameObject firstObject = WindowObject("First", out GPUIWindow first);
            GameObject secondObject = WindowObject("Second", out GPUIWindow second);
            try
            {
                GPUIWindowGroup group = groupObject.AddComponent<GPUIWindowGroup>();
                group.Register(first);
                group.Register(second);

                group.ShowIndex(1);

                Assert.IsFalse(firstObject.activeSelf);
                Assert.IsTrue(secondObject.activeSelf);
                Assert.AreEqual(1, group.ActiveIndex);
            }
            finally
            {
                Object.DestroyImmediate(groupObject);
                Object.DestroyImmediate(firstObject);
                Object.DestroyImmediate(secondObject);
            }
        }

        [Test]
        public void WindowGroup_HandleBackRestoresPreviousWindow()
        {
            GameObject managerObject = new GameObject("Manager");
            GameObject groupObject = new GameObject("Group");
            GameObject firstObject = WindowObject("First", out GPUIWindow first);
            GameObject secondObject = WindowObject("Second", out GPUIWindow second);
            try
            {
                GPUIManager manager = managerObject.AddComponent<GPUIManager>();
                GPUIWindowGroup group = groupObject.AddComponent<GPUIWindowGroup>();
                group.Register(first);
                group.Register(second);

                group.ShowIndex(0);
                group.ShowIndex(1);

                Assert.IsTrue(manager.HandleBack());
                Assert.IsTrue(firstObject.activeSelf);
                Assert.IsFalse(secondObject.activeSelf);
                Assert.AreEqual(0, group.ActiveIndex);
            }
            finally
            {
                Object.DestroyImmediate(managerObject);
                Object.DestroyImmediate(groupObject);
                Object.DestroyImmediate(firstObject);
                Object.DestroyImmediate(secondObject);
            }
        }

        [Test]
        public void WindowGroup_DiscoverSceneWindowsRegistersChildWindows()
        {
            GameObject groupObject = new GameObject("Group");
            GameObject firstObject = WindowObject("First", out GPUIWindow first);
            GameObject secondObject = WindowObject("Second", out GPUIWindow second);
            try
            {
                firstObject.transform.SetParent(groupObject.transform);
                secondObject.transform.SetParent(groupObject.transform);
                GPUIWindowGroup group = groupObject.AddComponent<GPUIWindowGroup>();

                group.DiscoverSceneWindows();

                Assert.That(group.Windows, Contains.Item(first));
                Assert.That(group.Windows, Contains.Item(second));
            }
            finally
            {
                Object.DestroyImmediate(groupObject);
                Object.DestroyImmediate(firstObject);
                Object.DestroyImmediate(secondObject);
            }
        }

        [Test]
        public void Popover_BackClosesVisiblePopover()
        {
            GameObject managerObject = new GameObject("Manager");
            GameObject popoverObject = new GameObject("Popover", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                GPUIManager manager = managerObject.AddComponent<GPUIManager>();
                GPUIPopover popover = popoverObject.AddComponent<GPUIPopover>();

                popover.Show();

                Assert.IsTrue(manager.HandleBack());
                Assert.IsFalse(popover.Visible);
                Assert.IsFalse(popoverObject.activeSelf);
            }
            finally
            {
                Object.DestroyImmediate(managerObject);
                Object.DestroyImmediate(popoverObject);
            }
        }

        [Test]
        public void ContextMenu_SelectIndexSelectsOneItem()
        {
            GameObject menuObject = new GameObject("Menu", typeof(RectTransform), typeof(GPUIShapeRect));
            GameObject firstObject = new GameObject("First", typeof(RectTransform), typeof(GPUIShapeRect));
            GameObject secondObject = new GameObject("Second", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                GPUIContextMenu menu = menuObject.AddComponent<GPUIContextMenu>();
                GPUIListItem first = firstObject.AddComponent<GPUIListItem>();
                GPUIListItem second = secondObject.AddComponent<GPUIListItem>();

                menu.Register(first);
                menu.Register(second);
                menu.SelectIndex(1);

                Assert.IsFalse(first.IsSelected);
                Assert.IsTrue(second.IsSelected);
                Assert.AreEqual(1, menu.SelectedIndex);
            }
            finally
            {
                Object.DestroyImmediate(menuObject);
                Object.DestroyImmediate(firstObject);
                Object.DestroyImmediate(secondObject);
            }
        }

        private static GameObject WindowObject(string name, out GPUIWindow window)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(GPUIShapeRect));
            window = go.AddComponent<GPUIWindow>();
            return go;
        }
    }
}
