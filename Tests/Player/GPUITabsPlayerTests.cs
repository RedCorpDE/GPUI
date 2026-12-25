using NUnit.Framework;
using RedCorp.GPUI.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RedCorp.GPUI.Tests.Player
{
    public sealed class GPUITabsPlayerTests
    {
        [TestCase(false)]
        [TestCase(true)]
        public void Tabs_StableSelectionMarkerNativeFocusAndListenerLifecycle(bool mixedNativeButtons)
        {
            EventSystem events = EventSystem.current;
            GameObject temporaryEvents = null;
            if (events == null)
            {
                temporaryEvents = new GameObject("Tab Test Events", typeof(EventSystem));
                events = temporaryEvents.GetComponent<EventSystem>();
            }
            GameObject previous = events.currentSelectedGameObject;
            GameObject root = new GameObject("Tabs", typeof(RectTransform), typeof(UiTabs));
            try
            {
                UiTabs tabs = root.GetComponent<UiTabs>();
                RectTransform bar = Child(root.transform, "Bar");
                RectTransform panels = Child(root.transform, "Panels");
                RectTransform firstPanel = Child(panels, "First Panel");
                RectTransform secondPanel = Child(panels, "Second Panel");
                UiButton panelControl = ButtonIn(firstPanel, "Panel Control");
                UiTab first = AddTab(bar, firstPanel, "first");
                UiTab second = AddTab(bar, secondPanel, "second", mixedNativeButtons);
                Assert.AreEqual(1, second.GetComponents<Selectable>().Length);

                Assert.True(tabs.TryConfigure(bar, panels, new[] { first, second }, first));
                Assert.False(tabs.TryConfigure(bar, panels, new[] { first, first }, first));
                Assert.AreEqual("first", tabs.SelectedKey);
                Assert.True(first.Panel.gameObject.activeSelf);
                Assert.True(first.SelectedIndicator.gameObject.activeSelf);
                Assert.False(second.Panel.gameObject.activeSelf);
                Assert.False(second.SelectedIndicator.gameObject.activeSelf);

                int changes = 0;
                string lastKey = null;
                tabs.OnSelectionChanged.AddListener(key => { changes++; lastKey = key; });
                events.SetSelectedGameObject(panelControl.gameObject);
                if (mixedNativeButtons)
                    ExecuteEvents.Execute(second.gameObject, new BaseEventData(events), ExecuteEvents.submitHandler);
                else
                    second.Button.onClick.Invoke();

                Assert.AreEqual("second", lastKey);
                Assert.AreEqual(1, changes);
                Assert.True(second.IsSelected);
                Assert.False(first.IsSelected);
                Assert.AreSame(second.Button.gameObject, events.currentSelectedGameObject);
                Assert.False(firstPanel.gameObject.activeSelf);
                Assert.True(secondPanel.gameObject.activeSelf);
                Assert.False(first.SelectedIndicator.gameObject.activeSelf);
                Assert.True(second.SelectedIndicator.gameObject.activeSelf);

                // Repeated selection and disabled or unknown targets cannot
                // create a logical change or an extra callback.
                second.Button.onClick.Invoke();
                Assert.AreEqual(1, changes);
                first.Button.interactable = false;
                Assert.False(tabs.TrySelect("first"));
                Assert.False(tabs.TrySelect("missing"));
                Assert.AreEqual("second", tabs.SelectedKey);
                first.Button.interactable = true;

                tabs.enabled = false;
                first.Button.onClick.Invoke();
                Assert.AreEqual("second", tabs.SelectedKey);
                tabs.enabled = true;
                first.Button.onClick.Invoke();
                Assert.AreEqual("first", tabs.SelectedKey);
                Assert.AreEqual(2, changes);
                Assert.True(firstPanel.gameObject.activeSelf);
                Assert.NotNull(panelControl);
            }
            finally
            {
                root.SetActive(false);
                if (events != null)
                    events.SetSelectedGameObject(previous);
                Object.Destroy(root);
                if (temporaryEvents != null)
                {
                    temporaryEvents.SetActive(false);
                    Object.Destroy(temporaryEvents);
                }
            }
        }

        [Test]
        public void Tabs_RejectsForeignAndDuplicateKeysWithoutMutatingConfiguredSelection()
        {
            GameObject root = new GameObject("Tabs", typeof(RectTransform), typeof(UiTabs));
            GameObject foreign = new GameObject("Foreign", typeof(RectTransform));
            try
            {
                UiTabs tabs = root.GetComponent<UiTabs>();
                RectTransform bar = Child(root.transform, "Bar");
                RectTransform panels = Child(root.transform, "Panels");
                UiTab first = AddTab(bar, Child(panels, "First"), "same");
                UiTab second = AddTab(bar, Child(panels, "Second"), "same");
                Assert.False(tabs.TryConfigure(bar, panels, new[] { first, second }, first));
                Assert.IsNull(tabs.SelectedTab);
                Assert.True(first.Panel.gameObject.activeSelf);
                Assert.True(second.Panel.gameObject.activeSelf);

                Assert.True(second.TryConfigure("different", second.Panel, second.SelectedIndicator));
                Assert.True(tabs.TryConfigure(bar, panels, new[] { first, second }, first));
                Assert.False(tabs.TryConfigure(bar, foreign.GetComponent<RectTransform>(), new[] { first, second }, second));
                Assert.AreSame(first, tabs.SelectedTab);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
                Object.Destroy(foreign);
            }
        }

        private static RectTransform Child(Transform parent, string name)
        {
            GameObject child = new GameObject(name, typeof(RectTransform));
            child.transform.SetParent(parent, false);
            return child.GetComponent<RectTransform>();
        }

        private static UiButton ButtonIn(Transform parent, string name)
        {
            GameObject child = new GameObject(name, typeof(RectTransform), typeof(UiRectShape), typeof(UiButton));
            child.transform.SetParent(parent, false);
            return child.GetComponent<UiButton>();
        }

        private static UiTab AddTab(Transform bar, RectTransform panel, string key, bool nativeButton = false)
        {
            Button button;
            if (nativeButton)
            {
                GameObject child = new GameObject(key, typeof(RectTransform), typeof(Image), typeof(Button));
                child.transform.SetParent(bar, false);
                button = child.GetComponent<Button>();
            }
            else
                button = ButtonIn(bar, key);
            UiRectShape indicator = Child(button.transform, "Indicator").gameObject.AddComponent<UiRectShape>();
            indicator.raycastTarget = false;
            UiTab tab = button.gameObject.AddComponent<UiTab>();
            Assert.True(tab.TryConfigure(key, panel, indicator));
            return tab;
        }
    }
}
