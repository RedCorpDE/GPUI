using System.Collections;
using NUnit.Framework;
using RedCorp.GPUI.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace RedCorp.GPUI.Tests.Player
{
    public sealed class GPUIToastPlayerTests
    {
        [Test]
        public void ToastHost_BoundedFifoDismissAndDisableClearOwnedViewsOnly()
        {
            GameObject root = new GameObject("Toast Test Host", typeof(RectTransform), typeof(UiAutoLayout), typeof(UiToastHost));
            try
            {
                UiToastHost host = root.GetComponent<UiToastHost>();
                UiToastView template = CreateTemplate(root.transform);
                Assert.True(host.TryConfigure(template, 1, 2, 5f));
                Assert.True(host.TryShow("<b>First</b>", null, UiToastTone.Info, 0f, true, out long first));
                Assert.True(host.TryShow("Second", null, UiToastTone.Success, 1f, true, out long second));
                Assert.True(host.TryShow("Third", "Details", UiToastTone.Warning, 0f, true, out long third));
                Assert.False(host.TryShow("Overflow", null, UiToastTone.Danger, 1f, true, out long rejected));
                Assert.AreEqual(0, rejected);
                Assert.AreEqual(1, host.VisibleCount);
                Assert.AreEqual(2, host.QueuedCount);
                UiToastView firstView = Visible(root);
                Assert.AreEqual(first, firstView.Id);
                Assert.AreEqual("<b>First</b>", firstView.Title.text);
                Assert.False(firstView.Title.richText);
                Assert.False(firstView.Description.gameObject.activeSelf);
                Assert.True(host.Dismiss(second));
                Assert.False(host.Dismiss(second));
                Assert.AreEqual(1, host.QueuedCount);

                firstView.DismissButton.onClick.Invoke();
                UiToastView thirdView = Visible(root);
                Assert.AreEqual(third, thirdView.Id);
                Assert.AreEqual("Details", thirdView.Description.text);
                Assert.True(thirdView.Description.gameObject.activeSelf);
                Assert.AreEqual(0, host.QueuedCount);

                host.enabled = false;
                Assert.AreEqual(0, host.VisibleCount);
                Assert.AreEqual(0, host.QueuedCount);
                Assert.False(template.gameObject.activeSelf);
                Assert.False(host.TryShow("Disabled host", null, UiToastTone.Info, 1f, true, out _));
                host.enabled = true;
                Assert.True(host.TryShow("Re-enabled", null, UiToastTone.Success, 0f, true, out _));
                host.Clear();
                Assert.AreEqual(0, host.VisibleCount);
                Assert.False(template.gameObject.activeSelf);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
            }
        }

        [UnityTest]
        public IEnumerator ToastHost_UnscaledLifetimeStartsVisiblePausesFocusedAndRestoresFocus()
        {
            EventSystem events = EventSystem.current;
            GameObject temporaryEvents = null;
            if (events == null)
            {
                temporaryEvents = new GameObject("Toast Test Events", typeof(EventSystem));
                events = temporaryEvents.GetComponent<EventSystem>();
            }
            GameObject previous = events.currentSelectedGameObject;
            GameObject outside = new GameObject("Return Focus", typeof(RectTransform), typeof(Button));
            GameObject root = new GameObject("Toast Test Host", typeof(RectTransform), typeof(UiAutoLayout), typeof(UiToastHost));
            float oldScale = Time.timeScale;
            try
            {
                Time.timeScale = 0f;
                UiToastHost host = root.GetComponent<UiToastHost>();
                Assert.True(host.TryConfigure(CreateTemplate(root.transform), 1, 2, 0.05f, outside.GetComponent<Button>()));
                Assert.False(host.TryShow("Invalid duration", null, UiToastTone.Info, float.NaN, true, out _));
                Assert.False(host.TryShow("Invisible permanent", null, UiToastTone.Info, 0f, false, out _));
                Assert.True(host.TryShow("First", null, UiToastTone.Info, 0.05f, true, out long first));
                events.SetSelectedGameObject(Visible(root).DismissButton.gameObject);
                Assert.True(host.TryShow("Queued", null, UiToastTone.Info, 0.05f, true, out long second));
                yield return new WaitForSecondsRealtime(0.15f);
                Assert.AreEqual(first, Visible(root).Id);
                Assert.AreEqual(1, host.QueuedCount);

                // Explicit dismissal of the focused first view restores the
                // configured external control, never the freshly shown toast.
                Visible(root).DismissButton.onClick.Invoke();
                Assert.AreSame(outside, events.currentSelectedGameObject);
                Assert.AreEqual(second, Visible(root).Id);
                yield return new WaitForSecondsRealtime(0.2f);
                Assert.AreEqual(0, host.VisibleCount);
                Assert.AreEqual(0, host.QueuedCount);
                Assert.AreSame(outside, events.currentSelectedGameObject);
            }
            finally
            {
                Time.timeScale = oldScale;
                root.SetActive(false);
                if (events != null)
                    events.SetSelectedGameObject(previous);
                Object.Destroy(root);
                Object.Destroy(outside);
                if (temporaryEvents != null)
                {
                    temporaryEvents.SetActive(false);
                    Object.Destroy(temporaryEvents);
                }
            }
        }

        [UnityTest]
        public IEnumerator ToastHost_ExternalViewDestructionDefersReplacementAndDisableCancelsIt()
        {
            GameObject root = new GameObject("Toast Lifecycle Test", typeof(RectTransform), typeof(UiAutoLayout), typeof(UiToastHost));
            try
            {
                UiToastHost host = root.GetComponent<UiToastHost>();
                Assert.True(host.TryConfigure(CreateTemplate(root.transform), 1, 2, 5f));
                Assert.True(host.TryShow("First", null, UiToastTone.Info, 0f, true, out _));
                Assert.True(host.TryShow("Second", null, UiToastTone.Info, 0f, true, out long second));

                // Force the actual OnDestroy callback synchronously in this
                // controlled test. Replacement must not be instantiated from
                // that callback, which also runs during scene teardown.
                Object.DestroyImmediate(Visible(root).gameObject);
                Assert.AreEqual(0, host.VisibleCount);
                Assert.AreEqual(1, host.QueuedCount);
                yield return null;
                yield return null;
                Assert.AreEqual(second, Visible(root).Id);

                Assert.True(host.TryShow("Third", null, UiToastTone.Info, 0f, true, out _));
                Object.DestroyImmediate(Visible(root).gameObject);
                Assert.AreEqual(0, host.VisibleCount);
                Assert.AreEqual(1, host.QueuedCount);
                host.enabled = false;
                yield return null;
                yield return null;
                Assert.AreEqual(0, host.VisibleCount);
                Assert.AreEqual(0, host.QueuedCount);
                host.enabled = true;
                Assert.AreEqual(0, host.VisibleCount);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
            }
        }

        private static UiToastView Visible(GameObject host)
        {
            UiToastView[] views = host.GetComponentsInChildren<UiToastView>();
            Assert.AreEqual(1, views.Length);
            return views[0];
        }

        private static UiToastView CreateTemplate(Transform parent)
        {
            GameObject root = Child(parent, "Template");
            UiText title = Child(root.transform, "Title").AddComponent<UiText>();
            title.raycastTarget = false;
            UiText details = Child(root.transform, "Details").AddComponent<UiText>();
            details.raycastTarget = false;
            UiRectShape marker = Child(root.transform, "Marker").AddComponent<UiRectShape>();
            marker.raycastTarget = false;
            GameObject buttonObject = Child(root.transform, "Dismiss");
            buttonObject.AddComponent<UiRectShape>();
            UiButton dismiss = buttonObject.AddComponent<UiButton>();
            UiToastView template = root.AddComponent<UiToastView>();
            Assert.True(template.TryConfigure(title, details, marker, dismiss));
            root.SetActive(false);
            return template;
        }

        private static GameObject Child(Transform parent, string name)
        {
            GameObject child = new GameObject(name, typeof(RectTransform));
            child.transform.SetParent(parent, false);
            return child;
        }
    }
}
