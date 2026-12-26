using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Red Corp/Modular General Purpose UI Framework/Feedback/Visibility")]
    public sealed class UiVisibilityController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private bool hidden;
        [SerializeField] private bool collapseLayoutWhenHidden = true;
        [SerializeField] private float duration = 0.12f;
        [SerializeField] private AnimationCurve curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField] private Selectable focusOnHide;
        private bool hasVisibleState;
        private bool appliedHidden;
        private CanvasGroup visibleStateGroup;
        private bool visibleInteractable;
        private bool visibleBlocksRaycasts;
        private bool visibleIgnoreLayout;
        private LayoutElement layoutElement;
        private bool focusReleasePending;
        private bool applying;
        private bool applyingInstant;
        private bool pendingRequest;
        private bool pendingHidden;
        private bool pendingInstant;
        private Coroutine pendingApplication;

        public bool Hidden => hidden;
        public Selectable FocusOnHide
        {
            get => focusOnHide;
            set => focusOnHide = value;
        }

        private void Reset()
        {
            EnsureCanvasGroup();
        }

        private void OnEnable()
        {
            // A reentrant request deferred while disabled is the newest intent.
            RequestVisibility(pendingRequest ? pendingHidden : hidden, true);
        }

        public void Show() => RequestVisibility(false, false);

        public void Hide() => RequestVisibility(true, false);

        public void ApplyInstant() => RequestVisibility(hidden, true);

        private void RequestVisibility(bool nextHidden, bool instant)
        {
            // CanvasGroup changes and native focus handoff can synchronously
            // invoke user callbacks. Don't capture partially-written flags or
            // start the superseded transition's tween from inside a callback.
            if (applying)
            {
                if (!pendingRequest && nextHidden == hidden && (!instant || applyingInstant))
                    return;

                pendingRequest = true;
                pendingHidden = nextHidden;
                pendingInstant = instant;
                return;
            }

            if (pendingApplication != null)
            {
                StopCoroutine(pendingApplication);
                pendingApplication = null;
            }

            pendingRequest = false;
            applying = true;
            applyingInstant = instant;
            hidden = nextHidden;
            try
            {
                CanvasGroup group = EnsureCanvasGroup();
                if (group == null)
                    return;

                // Visible flags belong to the author until hiding. Capture
                // them again when re-enabled or explicitly refreshed while
                // visible, but never capture our own hidden overrides.
                if (!hasVisibleState || !appliedHidden || visibleStateGroup != group)
                    CaptureVisibleState(group);

                if (pendingRequest)
                {
                    nextHidden = pendingHidden;
                    instant = pendingInstant;
                }

                // Apply the original request and at most one synchronous
                // follow-up. A callback that keeps reversing the request
                // cannot recursively block the Unity main thread.
                for (int pass = 0; pass < 2; pass++)
                {
                    pendingRequest = false;
                    hidden = nextHidden;
                    applyingInstant = instant;
                    appliedHidden = nextHidden;
                    if (nextHidden)
                        ApplyHiddenInteraction(group);
                    else
                        RestoreVisibleState(group);

                    // A normal reentrant reversal cancels the stale tween and
                    // focus release. If callbacks keep reversing, finish this
                    // bounded pass coherently and defer the newest request.
                    bool lastPass = pass == 1;
                    if (!pendingRequest || lastPass)
                        ApplyAlpha(group, nextHidden, instant);
                    if (nextHidden && (!pendingRequest || lastPass))
                        ReleaseHiddenFocus();

                    if (!pendingRequest)
                        break;

                    nextHidden = pendingHidden;
                    instant = pendingInstant;
                }
            }
            finally
            {
                applying = false;
            }

            if (pendingRequest && Application.IsPlaying(gameObject) && isActiveAndEnabled)
                pendingApplication = StartCoroutine(ApplyPendingVisibility());
        }

        private IEnumerator ApplyPendingVisibility()
        {
            yield return null;
            pendingApplication = null;
            if (pendingRequest)
                RequestVisibility(pendingHidden, pendingInstant);
        }

        private void ApplyAlpha(CanvasGroup group, bool nextHidden, bool instant)
        {
            if (group == null)
                return;

            float alpha = nextHidden ? 0f : 1f;
            if (instant)
            {
                UiTweenRunner.CancelAlpha(group);
                group.alpha = alpha;
            }
            else
                UiTweenRunner.PlayAlpha(group, alpha, duration, curve);
        }

        private void CaptureVisibleState(CanvasGroup group)
        {
            visibleStateGroup = group;
            visibleInteractable = group.interactable;
            visibleBlocksRaycasts = group.blocksRaycasts;
            layoutElement = GetComponent<LayoutElement>();
            visibleIgnoreLayout = layoutElement != null && layoutElement.ignoreLayout;
            hasVisibleState = true;
        }

        private void RestoreVisibleState(CanvasGroup group)
        {
            if (group.interactable != visibleInteractable)
                group.interactable = visibleInteractable;
            if (group.blocksRaycasts != visibleBlocksRaycasts)
                group.blocksRaycasts = visibleBlocksRaycasts;
            SetLayoutIgnored(visibleIgnoreLayout);
        }

        private void ApplyHiddenInteraction(CanvasGroup group)
        {
            if (group.interactable)
                group.interactable = false;
            if (group.blocksRaycasts)
                group.blocksRaycasts = false;
            SetLayoutIgnored(collapseLayoutWhenHidden || visibleIgnoreLayout);
        }

        private void ReleaseHiddenFocus()
        {
            if (!Application.IsPlaying(gameObject))
                return;

            EventSystem events = EventSystem.current;
            if (events == null || events.currentSelectedGameObject == null ||
                !IsInSubtree(events.currentSelectedGameObject.transform))
                return;

            if (events.alreadySelecting)
            {
                if (!focusReleasePending && isActiveAndEnabled)
                {
                    focusReleasePending = true;
                    StartCoroutine(ReleaseFocusAfterSelection());
                }
                return;
            }

            // Do not steal focus from an unrelated control. A caller may
            // supply an explicit, active destination outside the hidden subtree.
            GameObject destination = null;
            if (focusOnHide != null && focusOnHide.isActiveAndEnabled && focusOnHide.IsInteractable() &&
                !IsInSubtree(focusOnHide.transform))
                destination = focusOnHide.gameObject;

            events.SetSelectedGameObject(destination);
        }

        private IEnumerator ReleaseFocusAfterSelection()
        {
            yield return null;
            focusReleasePending = false;
            if (hidden && (!pendingRequest || pendingHidden))
                ReleaseHiddenFocus();
        }

        private void OnDisable()
        {
            focusReleasePending = false;
            pendingApplication = null;
            StopAllCoroutines();
        }

        private bool IsInSubtree(Transform target) => target == transform || target.IsChildOf(transform);

        private CanvasGroup EnsureCanvasGroup()
        {
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            return canvasGroup;
        }

        private void SetLayoutIgnored(bool ignored)
        {
            if (layoutElement == null)
                layoutElement = GetComponent<LayoutElement>();
            if (layoutElement == null && ignored)
                layoutElement = gameObject.AddComponent<LayoutElement>();
            if (layoutElement != null && layoutElement.ignoreLayout != ignored)
                layoutElement.ignoreLayout = ignored;
        }
    }
}
