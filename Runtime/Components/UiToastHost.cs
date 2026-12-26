using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    /// <summary>
    /// Local, bounded FIFO notifications. No singleton, input polling, global
    /// overlay, or domain command. Pending messages begin timing when visible.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform), typeof(UiAutoLayout))]
    [AddComponentMenu("Red Corp/Modular General Purpose UI Framework/Feedback/Toast Host")]
    public sealed class UiToastHost : MonoBehaviour
    {
        public const int MaximumVisibleLimit = 8;
        public const int MaximumQueueLimit = 64;
        public const int MaximumTitleLength = 256;
        public const int MaximumDescriptionLength = 1024;

        [SerializeField] private UiToastView template;
        [SerializeField, Range(1, MaximumVisibleLimit)] private int visibleLimit = 3;
        [SerializeField, Range(0, MaximumQueueLimit)] private int queueLimit = 12;
        [SerializeField, Min(0.1f)] private float defaultDuration = 5f;
        [SerializeField] private Selectable focusReturn;
        [SerializeField, Min(0f)] private float entranceFade = 0f;

        private readonly List<ActiveToast> active = new List<ActiveToast>();
        private readonly Queue<ToastRequest> pending = new Queue<ToastRequest>();
        private long nextId;
        private Coroutine expiryLoop;
        private Coroutine focusHandoff;
        private Coroutine deferredPump;
        private bool clearing;
        private bool pumping;
        private bool mutating;

        public UiToastView Template => template;
        public int VisibleCount => active.Count;
        public int QueuedCount => pending.Count;
        public bool HasValidConfiguration => ValidConfiguration(template, visibleLimit, queueLimit, defaultDuration, focusReturn, entranceFade);

        public bool TryConfigure(UiToastView viewTemplate, int maxVisible, int maxQueued, float duration,
            Selectable returnFocus = null, float fadeSeconds = 0f)
        {
            if (active.Count != 0 || pending.Count != 0 || clearing ||
                !ValidConfiguration(viewTemplate, maxVisible, maxQueued, duration, returnFocus, fadeSeconds))
                return false;

            template = viewTemplate;
            visibleLimit = maxVisible;
            queueLimit = maxQueued;
            defaultDuration = duration;
            focusReturn = returnFocus;
            entranceFade = fadeSeconds;
            return true;
        }

        // Convenient native Button UnityEvent targets; callers provide text.
        public void ShowInfo(string message) => TryShow(message, null, UiToastTone.Info, defaultDuration, true, out _);
        public void ShowSuccess(string message) => TryShow(message, null, UiToastTone.Success, defaultDuration, true, out _);
        public void ShowWarning(string message) => TryShow(message, null, UiToastTone.Warning, defaultDuration, true, out _);
        public void ShowDanger(string message) => TryShow(message, null, UiToastTone.Danger, defaultDuration, true, out _);

        /// <summary>
        /// Returns true if accepted, either visible or queued. False leaves
        /// existing notifications untouched; id zero means no acceptance.
        /// Duration is unscaled seconds, zero means dismissible sticky.
        /// </summary>
        public bool TryShow(string title, string description, UiToastTone tone, float durationSeconds, bool dismissible, out long id)
        {
            id = 0;
            if (!Application.IsPlaying(gameObject) || !isActiveAndEnabled || clearing || pumping || mutating || !HasValidConfiguration ||
                string.IsNullOrWhiteSpace(title) || title.Length > MaximumTitleLength ||
                (description != null && description.Length > MaximumDescriptionLength) ||
                (uint)tone > (uint)UiToastTone.Danger || !FiniteNonNegative(durationSeconds) ||
                (durationSeconds == 0f && !dismissible) || nextId == long.MaxValue)
                return false;

            if ((active.Count >= visibleLimit || pending.Count > 0) && pending.Count >= queueLimit)
                return false;

            var request = new ToastRequest(++nextId, title, description, tone, durationSeconds, dismissible);
            if (active.Count < visibleLimit && pending.Count == 0)
            {
                if (!ShowNow(request))
                    return false;
            }
            else
            {
                pending.Enqueue(request);
                Pump();
            }

            id = request.Id;
            EnsureExpiry();
            return true;
        }

        public bool Dismiss(long id)
        {
            if (id <= 0 || clearing || mutating || pumping)
                return false;

            for (int i = 0; i < active.Count; i++)
            {
                if (active[i].Request.Id != id)
                    continue;

                RemoveAt(i, true);
                Pump();
                EnsureExpiry();
                return true;
            }

            bool removed = false;
            int count = pending.Count;
            for (int i = 0; i < count; i++)
            {
                ToastRequest request = pending.Dequeue();
                if (request.Id == id)
                    removed = true;
                else
                    pending.Enqueue(request);
            }
            return removed;
        }

        public void Clear()
        {
            if (clearing)
                return;
            clearing = true;
            try
            {
                pending.Clear();
                StopDeferredPump();
                while (active.Count > 0)
                    RemoveAt(active.Count - 1, true);
                StopExpiry();
            }
            finally
            {
                clearing = false;
            }
        }

        internal void NotifyViewDestroyed(long id, UiToastView view)
        {
            if (clearing)
                return;

            for (int i = 0; i < active.Count; i++)
            {
                if (active[i].Request.Id != id || !object.ReferenceEquals(active[i].View, view))
                    continue;

                active.RemoveAt(i);
                // This notification runs from a view's OnDestroy. Do not
                // instantiate other views synchronously in a destruction
                // callback (including during scene teardown). Replenish only
                // if the local host survives into the next frame.
                if (Application.IsPlaying(gameObject) && isActiveAndEnabled && pending.Count > 0 && deferredPump == null)
                    deferredPump = StartCoroutine(PumpAfterViewDestroyed());
                return;
            }
        }

        private IEnumerator PumpAfterViewDestroyed()
        {
            yield return null;
            deferredPump = null;
            if (isActiveAndEnabled && !clearing && !mutating && !pumping)
            {
                Pump();
                EnsureExpiry();
            }
        }

        private void StopDeferredPump()
        {
            if (deferredPump == null)
                return;
            StopCoroutine(deferredPump);
            deferredPump = null;
        }

        private bool ShowNow(ToastRequest request)
        {
            if (!isActiveAndEnabled || !HasValidConfiguration)
                return false;

            bool previousMutation = mutating;
            mutating = true;
            try
            {
                return InstantiateView(request);
            }
            finally
            {
                mutating = previousMutation;
            }
        }

        private bool InstantiateView(ToastRequest request)
        {
            UiToastView view = Instantiate(template, transform, false);
            if (view == null)
                return false;
            if (!view.Bind(this, request.Id, request.Title, request.Description, request.Tone, request.Dismissible))
            {
                Destroy(view.gameObject);
                return false;
            }

            view.gameObject.name = "GPUI Toast";
            var toast = new ActiveToast(request, view);
            active.Add(toast);
            CanvasGroup group = view.GetComponent<CanvasGroup>();
            float targetAlpha = group != null ? group.alpha : 1f;
            if (group != null && entranceFade > 0f)
                group.alpha = 0f;
            view.gameObject.SetActive(true);
            if (!active.Contains(toast))
                return false;

            if (group != null && entranceFade > 0f)
                UiTweenRunner.PlayAlpha(group, targetAlpha, entranceFade, null);
            return true;
        }

        private void Pump()
        {
            if (pumping || clearing || !isActiveAndEnabled)
                return;

            pumping = true;
            try
            {
                while (pending.Count > 0 && active.Count < visibleLimit)
                {
                    if (!HasValidConfiguration)
                        break;
                    ToastRequest next = pending.Peek();
                    if (!ShowNow(next))
                        break;
                    // A child lifecycle callback may have cleared the host.
                    // Never dequeue a different request after activation.
                    if (pending.Count == 0 || pending.Peek().Id != next.Id)
                        break;
                    pending.Dequeue();
                }
            }
            finally
            {
                pumping = false;
            }
        }

        private void EnsureExpiry()
        {
            if (expiryLoop == null && isActiveAndEnabled && HasTimedToast())
                expiryLoop = StartCoroutine(Expire());
        }

        private IEnumerator Expire()
        {
            while (HasTimedToast())
            {
                yield return null;
                if (!isActiveAndEnabled)
                    yield break;

                float delta = Time.unscaledDeltaTime;
                for (int i = active.Count - 1; i >= 0; i--)
                {
                    if (i >= active.Count)
                        continue; // An owned view callback can disable/clear the host.
                    ActiveToast toast = active[i];
                    if (toast.View == null)
                    {
                        active.RemoveAt(i);
                        continue;
                    }

                    if (toast.Request.Duration <= 0f || ContainsFocus(toast.View, EventSystem.current))
                        continue;
                    toast.Remaining -= delta;
                    if (toast.Remaining <= 0f)
                        RemoveAt(i, true);
                }
                Pump();
            }
            expiryLoop = null;
        }

        private bool HasTimedToast()
        {
            for (int i = 0; i < active.Count; i++)
                if (active[i].Request.Duration > 0f)
                    return true;
            return false;
        }

        private void StopExpiry()
        {
            if (expiryLoop == null)
                return;
            StopCoroutine(expiryLoop);
            expiryLoop = null;
        }

        private void RemoveAt(int index, bool restoreFocus)
        {
            UiToastView view = active[index].View;
            active.RemoveAt(index);
            if (view == null)
                return;

            EventSystem events = EventSystem.current;
            GameObject previous = events != null ? events.currentSelectedGameObject : null;
            bool focused = restoreFocus && ContainsFocus(view, events);
            bool previousMutation = mutating;
            mutating = true;
            try
            {
                view.Unbind();
                view.gameObject.SetActive(false);
                Destroy(view.gameObject);
            }
            finally
            {
                mutating = previousMutation;
            }

            if (!focused || events == null || EventSystem.current != events)
                return;
            if (!events.alreadySelecting)
                RestoreFocus(events, previous);
            else if (isActiveAndEnabled && focusHandoff == null)
                focusHandoff = StartCoroutine(RestoreFocusLater(events, previous));
        }

        private IEnumerator RestoreFocusLater(EventSystem events, GameObject previous)
        {
            yield return null;
            focusHandoff = null;
            if (events != null && EventSystem.current == events && !events.alreadySelecting)
                RestoreFocus(events, previous);
        }

        private void RestoreFocus(EventSystem events, GameObject previous)
        {
            GameObject current = events.currentSelectedGameObject;
            if (current != null && current != previous)
                return;
            GameObject destination = focusReturn != null && focusReturn.isActiveAndEnabled && focusReturn.IsInteractable() &&
                !focusReturn.transform.IsChildOf(transform) ? focusReturn.gameObject : null;
            events.SetSelectedGameObject(destination);
        }

        private static bool ContainsFocus(UiToastView view, EventSystem events) =>
            view != null && events != null && events.currentSelectedGameObject != null &&
            events.currentSelectedGameObject.transform.IsChildOf(view.transform);

        private void OnDisable()
        {
            if (focusHandoff != null)
            {
                StopCoroutine(focusHandoff);
                focusHandoff = null;
            }
            Clear();
        }

        private bool ValidConfiguration(UiToastView view, int maxVisible, int maxQueued, float duration,
            Selectable returnFocus, float fadeSeconds) =>
            view != null && view.transform.parent == transform && !view.gameObject.activeSelf && view.HasValidConfiguration &&
            maxVisible >= 1 && maxVisible <= MaximumVisibleLimit && maxQueued >= 0 && maxQueued <= MaximumQueueLimit &&
            FiniteNonNegative(duration) && duration > 0f && FiniteNonNegative(fadeSeconds) &&
            (fadeSeconds == 0f || view.GetComponent<CanvasGroup>() != null) &&
            (returnFocus == null || !returnFocus.transform.IsChildOf(transform));

        private static bool FiniteNonNegative(float value) => value >= 0f && !float.IsInfinity(value) && !float.IsNaN(value);

        private readonly struct ToastRequest
        {
            public readonly long Id;
            public readonly string Title, Description;
            public readonly UiToastTone Tone;
            public readonly float Duration;
            public readonly bool Dismissible;

            public ToastRequest(long id, string title, string description, UiToastTone tone, float duration, bool dismissible)
            {
                Id = id;
                Title = title;
                Description = description;
                Tone = tone;
                Duration = duration;
                Dismissible = dismissible;
            }
        }

        private sealed class ActiveToast
        {
            public readonly ToastRequest Request;
            public readonly UiToastView View;
            public double Remaining;

            public ActiveToast(ToastRequest request, UiToastView view)
            {
                Request = request;
                View = view;
                Remaining = request.Duration;
            }
        }
    }
}
