using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    /// <summary>
    /// An explicitly owned, single-overlay uGUI modal. The host contains only
    /// a background CanvasGroup and a last-sibling overlay; product code owns
    /// commands, gameplay input, and any UI outside this host.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    [AddComponentMenu("Red Corp/Modular General Purpose UI Framework/Feedback/Modal")]
    public sealed class UiModal : MonoBehaviour
    {
        [SerializeField] private CanvasGroup background;
        [SerializeField] private RectTransform overlay;
        [SerializeField] private Selectable initialFocus;
        [SerializeField] private Selectable restoreFocusFallback;
        [SerializeField] private UnityEvent onOpened = new UnityEvent();
        [SerializeField] private UnityEvent onClosed = new UnityEvent();

        private EventSystem ownerEvents;
        private GameObject priorSelection;
        private bool open;
        private bool openedNotified;
        private bool transitioning;
        private bool closeRequested;
        private bool backgroundInteractable;
        private bool backgroundRaycasts;
        private Coroutine focusGuard;
        private Coroutine focusRestore;

        public bool IsOpen => open;
        public CanvasGroup Background => background;
        public RectTransform Overlay => overlay;
        public UnityEvent OnOpened => onOpened;
        public UnityEvent OnClosed => onClosed;

        public bool HasValidConfiguration => ValidConfiguration(background, overlay, initialFocus, restoreFocusFallback);

        /// <summary>
        /// Configure a closed host; does not create or reparent objects.
        /// The overlay must already be inactive, stretched and last sibling.
        /// </summary>
        public bool TryConfigure(CanvasGroup backgroundRegion, RectTransform overlayRegion,
            Selectable firstFocus, Selectable fallback = null)
        {
            if (transitioning || open || !ValidConfiguration(backgroundRegion, overlayRegion, firstFocus, fallback) ||
                overlayRegion.gameObject.activeSelf)
                return false;

            background = backgroundRegion;
            overlay = overlayRegion;
            initialFocus = firstFocus;
            restoreFocusFallback = fallback;
            return true;
        }

        // Void methods are directly usable from native Button UnityEvents.
        public void Open() => TryOpen();
        public void Close()
        {
            // CanvasGroup changes and SetActive invoke user lifecycle callbacks
            // synchronously. Finish the current mutation before accepting a
            // new open/configuration. An opening may still be cancelled.
            if (transitioning)
            {
                if (open)
                    closeRequested = true;
                return;
            }

            if (!open)
                return;

            bool notify = false;
            transitioning = true;
            try
            {
                notify = CloseCore();
            }
            finally
            {
                transitioning = false;
                closeRequested = false;
            }

            if (notify)
                onClosed?.Invoke();
        }

        public bool TryOpen()
        {
            if (transitioning)
                return false;
            if (open)
                return true;

            if (!Application.IsPlaying(gameObject) || !isActiveAndEnabled || !HasValidConfiguration || overlay.gameObject.activeSelf ||
                !background.isActiveAndEnabled || !background.interactable || !CanBlockBackground() || !HasActiveRaycaster())
                return false;

            EventSystem events = EventSystem.current;
            if (events == null || !events.isActiveAndEnabled || events.alreadySelecting)
                return false;

            if (focusRestore != null)
            {
                StopCoroutine(focusRestore);
                focusRestore = null;
            }

            ownerEvents = events;
            priorSelection = InBackground(events.currentSelectedGameObject) ? events.currentSelectedGameObject : null;
            backgroundInteractable = background.interactable;
            backgroundRaycasts = background.blocksRaycasts;

            transitioning = true;
            closeRequested = false;
            bool completed = false;
            try
            {
                // Both property setters can invoke OnCanvasGroupChanged.
                // Recheck after each callback boundary; a request to close
                // during these changes cancels rather than leaks the overlay.
                open = true;
                background.interactable = false;
                if (!OpeningStillValid())
                    return false;
                background.blocksRaycasts = false;
                if (!OpeningStillValid())
                    return false;
                overlay.gameObject.SetActive(true);

                if (!OpeningStillValid() || !overlay.gameObject.activeInHierarchy ||
                    background.interactable || background.blocksRaycasts || !CanSelect(initialFocus))
                    return false;

                ownerEvents.SetSelectedGameObject(initialFocus.gameObject);
                if (!OpeningStillValid() || !overlay.gameObject.activeInHierarchy ||
                    background.interactable || background.blocksRaycasts || !CanSelect(initialFocus))
                    return false;

                completed = true;
            }
            finally
            {
                try
                {
                    if (!completed)
                        CloseCore(); // A cancelled opening never emits a closed event.
                }
                finally
                {
                    transitioning = false;
                    closeRequested = false;
                }
            }

            openedNotified = true;
            focusGuard = StartCoroutine(GuardFocus());
            onOpened?.Invoke();
            return open;
        }

        private bool OpeningStillValid() => !closeRequested && isActiveAndEnabled &&
            ownerEvents != null && ownerEvents.isActiveAndEnabled && EventSystem.current == ownerEvents &&
            HasValidConfiguration && background.isActiveAndEnabled && HasActiveRaycaster();

        private IEnumerator GuardFocus()
        {
            while (open)
            {
                yield return null;
                if (!open)
                    yield break;

                if (ownerEvents == null || !ownerEvents.isActiveAndEnabled || EventSystem.current != ownerEvents ||
                    !HasValidConfiguration || !background.isActiveAndEnabled || !HasActiveRaycaster() ||
                    background.interactable || background.blocksRaycasts || !overlay.gameObject.activeInHierarchy)
                {
                    focusGuard = null;
                    Close();
                    yield break;
                }

                GameObject current = ownerEvents.currentSelectedGameObject;
                Selectable selected = current != null ? current.GetComponent<Selectable>() : null;
                if (InOverlay(current) && CanSelect(selected))
                    continue;

                if (ownerEvents.alreadySelecting)
                    continue;

                Selectable target = CanSelect(initialFocus) ? initialFocus : FindAvailableFocus();
                if (target == null)
                {
                    focusGuard = null;
                    Close();
                    yield break;
                }

                ownerEvents.SetSelectedGameObject(target.gameObject);
            }

            focusGuard = null;
        }

        private Selectable FindAvailableFocus()
        {
            if (overlay == null)
                return null;

            // This allocates only when focus is invalid and the initial
            // control is unavailable, rather than scanning every open frame.
            foreach (Selectable candidate in overlay.GetComponentsInChildren<Selectable>())
                if (CanSelect(candidate))
                    return candidate;

            return null;
        }

        private bool CloseCore()
        {
            if (!open)
                return false;

            open = false;
            bool wasNotified = openedNotified;
            openedNotified = false;
            if (focusGuard != null)
            {
                StopCoroutine(focusGuard);
                focusGuard = null;
            }

            EventSystem events = ownerEvents;
            GameObject previous = priorSelection;
            ownerEvents = null;
            priorSelection = null;

            GameObject selected = events != null ? events.currentSelectedGameObject : null;
            bool restore = events != null && EventSystem.current == events && (selected == null || InOverlay(selected));

            if (overlay != null && overlay.gameObject.activeSelf)
                overlay.gameObject.SetActive(false);
            RestoreBackground();

            // Overlay OnDisable and the host's group restoration may select
            // another control. Never overwrite that newly assigned external
            // focus merely because it was in the dialog before deactivation.
            if (restore && events != null && EventSystem.current == events &&
                (events.currentSelectedGameObject == null || InOverlay(events.currentSelectedGameObject)))
            {
                if (!events.alreadySelecting)
                    RestoreFocus(events, previous);
                else if (isActiveAndEnabled)
                    focusRestore = StartCoroutine(RestoreFocusWhenReady(events, previous));
            }

            return wasNotified;
        }

        private IEnumerator RestoreFocusWhenReady(EventSystem events, GameObject previous)
        {
            yield return null;
            focusRestore = null;
            if (!open && events != null && EventSystem.current == events && !events.alreadySelecting &&
                (events.currentSelectedGameObject == null || InOverlay(events.currentSelectedGameObject)))
                RestoreFocus(events, previous);
        }

        private void RestoreFocus(EventSystem events, GameObject previous)
        {
            Selectable candidate = previous != null ? previous.GetComponent<Selectable>() : null;
            if (!InBackground(previous) || !CanSelect(candidate))
                candidate = InBackground(restoreFocusFallback != null ? restoreFocusFallback.gameObject : null) &&
                    CanSelect(restoreFocusFallback) ? restoreFocusFallback : null;
            events.SetSelectedGameObject(candidate != null ? candidate.gameObject : null);
        }

        private void RestoreBackground()
        {
            if (background == null)
                return;
            background.interactable = backgroundInteractable;
            background.blocksRaycasts = backgroundRaycasts;
        }

        private void OnDisable()
        {
            if (focusRestore != null)
            {
                StopCoroutine(focusRestore);
                focusRestore = null;
            }
            Close();
        }

        private bool InOverlay(GameObject target) => target != null && overlay != null &&
            (target.transform == overlay || target.transform.IsChildOf(overlay));

        private bool InBackground(GameObject target) => target != null && background != null &&
            (target.transform == background.transform || target.transform.IsChildOf(background.transform));

        private static bool CanSelect(Selectable control) => control != null && control.isActiveAndEnabled && control.IsInteractable();

        private bool HasActiveRaycaster()
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            GraphicRaycaster raycaster = canvas != null ? canvas.GetComponent<GraphicRaycaster>() : null;
            return canvas != null && canvas.isActiveAndEnabled && raycaster != null && raycaster.isActiveAndEnabled;
        }

        private bool CanBlockBackground()
        {
            // A nested group ignoring its parent can bypass this modal's
            // owned CanvasGroup. Refuse such a host rather than claim modality.
            foreach (CanvasGroup group in background.GetComponentsInChildren<CanvasGroup>(true))
                if (group != background && group.ignoreParentGroups)
                    return false;
            return true;
        }

        private bool ValidConfiguration(CanvasGroup backgroundRegion, RectTransform overlayRegion,
            Selectable firstFocus, Selectable fallback)
        {
            if (backgroundRegion == null || overlayRegion == null || firstFocus == null ||
                backgroundRegion.transform.parent != transform || overlayRegion.parent != transform ||
                backgroundRegion.transform == overlayRegion || transform.childCount != 2 ||
                overlayRegion.GetSiblingIndex() != transform.childCount - 1 ||
                !firstFocus.transform.IsChildOf(overlayRegion) ||
                (fallback != null && !fallback.transform.IsChildOf(backgroundRegion.transform)))
                return false;

            Graphic blocker = overlayRegion.GetComponent<Graphic>();
            CanvasGroup overlayGroup = overlayRegion.GetComponent<CanvasGroup>();
            return blocker != null && blocker.enabled && blocker.raycastTarget && overlayGroup != null &&
                overlayGroup.enabled && overlayGroup.interactable && overlayGroup.blocksRaycasts && overlayGroup.alpha > 0f &&
                overlayRegion.anchorMin == Vector2.zero && overlayRegion.anchorMax == Vector2.one &&
                overlayRegion.offsetMin == Vector2.zero && overlayRegion.offsetMax == Vector2.zero;
        }
    }
}
