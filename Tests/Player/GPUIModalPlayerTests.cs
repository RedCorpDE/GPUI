using System.Collections;
using NUnit.Framework;
using RedCorp.GPUI.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace RedCorp.GPUI.Tests.Player
{
    public sealed class GPUIModalPlayerTests
    {
        [UnityTest]
        public IEnumerator Modal_BlocksOwnedBackgroundConfinesFocusAndRestoresSelection()
        {
            EventSystem events = EventSystem.current;
            GameObject temporaryEvents = null;
            if (events == null)
            {
                temporaryEvents = new GameObject("Modal Test Events", typeof(EventSystem));
                events = temporaryEvents.GetComponent<EventSystem>();
            }
            GameObject prior = events.currentSelectedGameObject;
            GameObject host = new GameObject("Modal Test Host", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster), typeof(UiModal));
            GameObject external = new GameObject("Unrelated Test Control", typeof(RectTransform), typeof(Button));
            try
            {
                UiModal modal = host.GetComponent<UiModal>();
                CanvasGroup background = Child(host.transform, "Background").gameObject.AddComponent<CanvasGroup>();
                UiButton opener = ButtonIn(background.transform, "Open");
                RectTransform overlay = Child(host.transform, "Overlay");
                overlay.gameObject.AddComponent<CanvasGroup>();
                overlay.gameObject.AddComponent<Image>();
                UiButton closer = ButtonIn(overlay, "Close");
                overlay.gameObject.SetActive(false);

                Assert.True(modal.TryConfigure(background, overlay, closer, opener));
                UiModalCancel cancel = closer.gameObject.AddComponent<UiModalCancel>();
                Assert.True(cancel.TryConfigure(modal));
                events.SetSelectedGameObject(opener.gameObject);
                int openCount = 0;
                int closeCount = 0;
                modal.OnOpened.AddListener(() => openCount++);
                modal.OnClosed.AddListener(() => closeCount++);

                Assert.True(modal.TryOpen());
                Assert.True(modal.TryOpen());
                Assert.AreEqual(1, openCount);
                Assert.False(background.interactable);
                Assert.False(background.blocksRaycasts);
                Assert.False(opener.IsInteractable());
                Assert.AreSame(closer.gameObject, events.currentSelectedGameObject);

                events.SetSelectedGameObject(external);
                yield return null;
                yield return null;
                Assert.AreSame(closer.gameObject, events.currentSelectedGameObject);
                cancel.OnCancel(new BaseEventData(events));
                Assert.False(modal.IsOpen);
                Assert.AreEqual(1, closeCount);
                Assert.False(overlay.gameObject.activeSelf);
                Assert.True(background.interactable);
                Assert.True(background.blocksRaycasts);
                Assert.AreSame(opener.gameObject, events.currentSelectedGameObject);

                // An initially non-raycastable background remains so after
                // disable teardown; duplicate Close does not emit again.
                background.blocksRaycasts = false;
                Assert.True(modal.TryOpen());
                modal.enabled = false;
                Assert.False(modal.IsOpen);
                Assert.True(background.interactable);
                Assert.False(background.blocksRaycasts);
                modal.Close();
                Assert.AreEqual(2, closeCount);
            }
            finally
            {
                host.SetActive(false);
                external.SetActive(false);
                if (events != null)
                    events.SetSelectedGameObject(prior);
                Object.Destroy(host);
                Object.Destroy(external);
                if (temporaryEvents != null)
                {
                    temporaryEvents.SetActive(false);
                    Object.Destroy(temporaryEvents);
                }
            }
        }

        [UnityTest]
        public IEnumerator Modal_ReentrantGroupCallbacksAndFocusHandoffStayAtomic()
        {
            EventSystem events = EventSystem.current;
            GameObject temporaryEvents = null;
            if (events == null)
            {
                temporaryEvents = new GameObject("Modal Reentrant Events", typeof(EventSystem));
                events = temporaryEvents.GetComponent<EventSystem>();
            }
            GameObject prior = events.currentSelectedGameObject;
            GameObject host = new GameObject("Modal Reentrant Host", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster), typeof(UiModal));
            GameObject external = new GameObject("External Selection", typeof(RectTransform), typeof(Button));
            try
            {
                UiModal modal = host.GetComponent<UiModal>();
                CanvasGroup background = Child(host.transform, "Background").gameObject.AddComponent<CanvasGroup>();
                UiButton opener = ButtonIn(background.transform, "Open");
                RectTransform overlay = Child(host.transform, "Overlay");
                overlay.gameObject.AddComponent<CanvasGroup>();
                overlay.gameObject.AddComponent<Image>();
                UiButton closer = ButtonIn(overlay, "Close");
                var backgroundProbe = opener.gameObject.AddComponent<GPUIReentrantLifecycleProbe>();
                var overlayProbe = closer.gameObject.AddComponent<GPUIReentrantLifecycleProbe>();
                overlay.gameObject.SetActive(false);
                Assert.True(modal.TryConfigure(background, overlay, closer, opener));
                events.SetSelectedGameObject(opener.gameObject);
                int openCount = 0;
                int closeCount = 0;
                modal.OnOpened.AddListener(() => openCount++);
                modal.OnClosed.AddListener(() => closeCount++);

                bool cancelled = false;
                backgroundProbe.GroupChanged = () =>
                {
                    if (cancelled || background.interactable)
                        return;
                    cancelled = true;
                    modal.Close();
                };
                Assert.False(modal.TryOpen());
                Assert.True(cancelled, "The native CanvasGroup callback must exercise the opening boundary.");
                Assert.False(modal.IsOpen);
                Assert.False(overlay.gameObject.activeSelf);
                Assert.True(background.interactable);
                Assert.True(background.blocksRaycasts);
                Assert.AreEqual(0, openCount);
                Assert.AreEqual(0, closeCount);

                backgroundProbe.GroupChanged = null;
                Assert.True(modal.TryOpen());
                bool attemptedReopen = false;
                bool reopened = true;
                backgroundProbe.GroupChanged = () =>
                {
                    if (attemptedReopen || !background.interactable)
                        return;
                    attemptedReopen = true;
                    reopened = modal.TryOpen();
                };
                modal.Close();
                Assert.True(attemptedReopen);
                Assert.False(reopened);
                Assert.False(modal.IsOpen);
                Assert.False(overlay.gameObject.activeSelf);
                Assert.True(background.interactable);
                Assert.True(background.blocksRaycasts);
                Assert.AreEqual(1, openCount);
                Assert.AreEqual(1, closeCount);

                backgroundProbe.GroupChanged = null;
                Assert.True(modal.TryOpen());
                // A user callback may intentionally assign focus as the
                // overlay is deactivated. The old opener must not steal it.
                overlayProbe.Disabled = () => events.SetSelectedGameObject(external);
                modal.Close();
                Assert.AreSame(external, events.currentSelectedGameObject);
                overlayProbe.Disabled = null;
                events.SetSelectedGameObject(opener.gameObject);

                Assert.True(modal.TryOpen());
                host.GetComponent<GraphicRaycaster>().enabled = false;
                yield return null;
                yield return null;
                Assert.False(modal.IsOpen);
                Assert.False(overlay.gameObject.activeSelf);
                Assert.True(background.interactable);
                Assert.True(background.blocksRaycasts);
                Assert.AreEqual(3, openCount);
                Assert.AreEqual(3, closeCount);
            }
            finally
            {
                host.SetActive(false);
                external.SetActive(false);
                if (events != null)
                    events.SetSelectedGameObject(prior);
                Object.Destroy(host);
                Object.Destroy(external);
                if (temporaryEvents != null)
                {
                    temporaryEvents.SetActive(false);
                    Object.Destroy(temporaryEvents);
                }
            }
        }

        [UnityTest]
        public IEnumerator Modal_RejectsActiveNativeSortingBoundaryAndClosesIfItAppears()
        {
            EventSystem events = EventSystem.current;
            GameObject temporaryEvents = null;
            if (events == null)
            {
                temporaryEvents = new GameObject("Modal Sorting Test Events", typeof(EventSystem));
                events = temporaryEvents.GetComponent<EventSystem>();
            }
            GameObject prior = events.currentSelectedGameObject;
            GameObject host = new GameObject("Modal Sorting Host", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster), typeof(UiModal));
            GameObject unrelated = new GameObject("Unrelated Canvas", typeof(RectTransform), typeof(Canvas));
            try
            {
                Canvas unrelatedSorting = Child(unrelated.transform, "Independent Child Canvas").gameObject.AddComponent<Canvas>();
                unrelatedSorting.overrideSorting = true;
                UiModal modal = host.GetComponent<UiModal>();
                CanvasGroup background = Child(host.transform, "Background").gameObject.AddComponent<CanvasGroup>();
                UiButton opener = ButtonIn(background.transform, "Open");
                GameObject nested = Child(background.transform, "Native Nested Canvas").gameObject;
                Canvas sortingCanvas = nested.AddComponent<Canvas>();
                nested.AddComponent<GraphicRaycaster>();
                Image nativeGraphic = Child(nested.transform, "Raycast Target").gameObject.AddComponent<Image>();
                RectTransform overlay = Child(host.transform, "Overlay");
                overlay.gameObject.AddComponent<CanvasGroup>();
                overlay.gameObject.AddComponent<Image>();
                UiButton closer = ButtonIn(overlay, "Close");
                overlay.gameObject.SetActive(false);

                Assert.True(modal.TryConfigure(background, overlay, closer, opener));
                events.SetSelectedGameObject(opener.gameObject);
                int opened = 0;
                int closed = 0;
                modal.OnOpened.AddListener(() => opened++);
                modal.OnClosed.AddListener(() => closed++);

                // Real native Graphic.Raycast demonstrates that changing
                // overrideSorting stops ancestor CanvasGroup raycast filters.
                background.blocksRaycasts = false;
                Assert.False(nativeGraphic.Raycast(Vector2.zero, null));
                sortingCanvas.overrideSorting = true;
                Assert.True(nativeGraphic.Raycast(Vector2.zero, null));
                background.blocksRaycasts = true;

                Assert.False(modal.HasSupportedBackground);
                sortingCanvas.enabled = false;
                Assert.False(modal.HasSupportedBackground, "A disabled Canvas component still supplies a raycast traversal boundary on an active object.");
                Assert.False(modal.TryOpen());
                sortingCanvas.enabled = true;
                Assert.False(modal.IsOpen);
                Assert.False(overlay.gameObject.activeSelf);
                Assert.True(background.interactable);
                Assert.True(background.blocksRaycasts);
                Assert.AreEqual(0, opened);
                Assert.AreEqual(0, closed);

                // A native TMP dropdown retains an inactive, override-sorted
                // template after closing. Its presence must not prevent Open.
                nested.SetActive(false);
                Assert.True(modal.HasSupportedBackground);
                Assert.True(modal.TryOpen());
                Assert.False(background.interactable);
                Assert.False(background.blocksRaycasts);
                Assert.AreEqual(1, opened);
                nested.SetActive(true);
                yield return null;
                yield return null;
                Assert.False(modal.IsOpen);
                Assert.False(overlay.gameObject.activeSelf);
                Assert.True(background.interactable);
                Assert.True(background.blocksRaycasts);
                Assert.True(nested.activeSelf);
                Assert.True(sortingCanvas.overrideSorting);
                Assert.AreSame(opener.gameObject, events.currentSelectedGameObject);
                Assert.AreEqual(1, closed);

                // Ordinary nested canvases inherit native group filtering.
                sortingCanvas.overrideSorting = false;
                Assert.True(modal.TryOpen());
                Assert.False(nativeGraphic.Raycast(Vector2.zero, null));
                modal.Close();
                Assert.AreEqual(2, opened);
                Assert.AreEqual(2, closed);

                // A user callback may change the sorting boundary while
                // opening. Revalidate before publishing the opened event.
                var probe = opener.gameObject.AddComponent<GPUIReentrantLifecycleProbe>();
                probe.GroupChanged = () =>
                {
                    if (!background.interactable)
                        sortingCanvas.overrideSorting = true;
                };
                Assert.False(modal.TryOpen());
                Assert.True(sortingCanvas.overrideSorting);
                Assert.False(modal.IsOpen);
                Assert.False(overlay.gameObject.activeSelf);
                Assert.True(background.interactable);
                Assert.True(background.blocksRaycasts);
                Assert.AreEqual(2, opened);
                Assert.AreEqual(2, closed);
                Assert.True(unrelatedSorting.overrideSorting);
            }
            finally
            {
                host.SetActive(false);
                unrelated.SetActive(false);
                if (events != null)
                    events.SetSelectedGameObject(prior);
                Object.Destroy(host);
                Object.Destroy(unrelated);
                if (temporaryEvents != null)
                {
                    temporaryEvents.SetActive(false);
                    Object.Destroy(temporaryEvents);
                }
            }
        }

        [Test]
        public void Modal_NativeButtonCancelUsesExistingSelectable()
        {
            EventSystem events = EventSystem.current;
            GameObject temporaryEvents = null;
            if (events == null)
            {
                temporaryEvents = new GameObject("Modal Native Button Events", typeof(EventSystem));
                events = temporaryEvents.GetComponent<EventSystem>();
            }
            GameObject prior = events.currentSelectedGameObject;
            GameObject host = new GameObject("Native Modal Host", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster), typeof(UiModal));
            try
            {
                UiModal modal = host.GetComponent<UiModal>();
                CanvasGroup background = Child(host.transform, "Background").gameObject.AddComponent<CanvasGroup>();
                UiButton opener = ButtonIn(background.transform, "Open");
                RectTransform overlay = Child(host.transform, "Overlay");
                overlay.gameObject.AddComponent<CanvasGroup>();
                overlay.gameObject.AddComponent<Image>();
                GameObject native = Child(overlay, "Native Close").gameObject;
                native.AddComponent<Image>();
                Button closer = native.AddComponent<Button>();
                UiModalCancel cancel = native.AddComponent<UiModalCancel>();
                Assert.NotNull(cancel);
                Assert.AreEqual(1, native.GetComponents<Selectable>().Length);
                overlay.gameObject.SetActive(false);

                Assert.True(modal.TryConfigure(background, overlay, closer, opener));
                Assert.True(cancel.TryConfigure(modal));
                events.SetSelectedGameObject(opener.gameObject);
                Assert.True(modal.TryOpen());
                Assert.AreSame(native, events.currentSelectedGameObject);
                BaseEventData eventData = new BaseEventData(events);
                Assert.True(ExecuteEvents.Execute(native, eventData, ExecuteEvents.cancelHandler));
                Assert.True(eventData.used);
                Assert.False(modal.IsOpen);
                Assert.AreSame(opener.gameObject, events.currentSelectedGameObject);
            }
            finally
            {
                host.SetActive(false);
                if (events != null)
                    events.SetSelectedGameObject(prior);
                Object.Destroy(host);
                if (temporaryEvents != null)
                {
                    temporaryEvents.SetActive(false);
                    Object.Destroy(temporaryEvents);
                }
            }
        }

        [Test]
        public void Modal_RejectsUnsafeBackgroundAndInvalidRegionsWithoutMutation()
        {
            GameObject host = new GameObject("Modal Test Host", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster), typeof(UiModal));
            try
            {
                UiModal modal = host.GetComponent<UiModal>();
                CanvasGroup background = Child(host.transform, "Background").gameObject.AddComponent<CanvasGroup>();
                UiButton opener = ButtonIn(background.transform, "Open");
                RectTransform overlay = Child(host.transform, "Overlay");
                overlay.gameObject.AddComponent<CanvasGroup>();
                overlay.gameObject.AddComponent<Image>();
                UiButton closer = ButtonIn(overlay, "Close");
                overlay.gameObject.SetActive(false);
                Assert.False(modal.TryConfigure(background, overlay, opener, opener));
                Assert.True(modal.TryConfigure(background, overlay, closer, opener));
                CanvasGroup bypass = Child(background.transform, "Bypass").gameObject.AddComponent<CanvasGroup>();
                bypass.ignoreParentGroups = true;
                Assert.False(modal.TryOpen());
                Assert.False(modal.IsOpen);
                Assert.True(background.interactable);
                Assert.True(background.blocksRaycasts);
                Assert.False(overlay.gameObject.activeSelf);
            }
            finally
            {
                host.SetActive(false);
                Object.Destroy(host);
            }
        }

        private static RectTransform Child(Transform parent, string name)
        {
            GameObject child = new GameObject(name, typeof(RectTransform));
            child.transform.SetParent(parent, false);
            RectTransform rect = child.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return rect;
        }

        private static UiButton ButtonIn(Transform parent, string name)
        {
            GameObject button = new GameObject(name, typeof(RectTransform), typeof(UiRectShape), typeof(UiButton));
            button.transform.SetParent(parent, false);
            return button.GetComponent<UiButton>();
        }
    }
}
