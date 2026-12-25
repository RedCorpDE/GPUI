using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    [DisallowMultipleComponent]
    [AddComponentMenu("RedCorp GPUI/Feedback/Visibility")]
    public sealed class UiVisibilityController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private bool hidden;
        [SerializeField] private bool collapseLayoutWhenHidden = true;
        [SerializeField] private float duration = 0.12f;
        [SerializeField] private AnimationCurve curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField] private Selectable focusOnHide;
        private bool hasVisibleState;
        private bool visibleInteractable;
        private bool visibleBlocksRaycasts;
        private bool visibleIgnoreLayout;
        private LayoutElement layoutElement;
        private bool focusReleasePending;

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
            ApplyInstant();
        }

        public void Show()
        {
            CanvasGroup group = EnsureCanvasGroup();
            if (!hidden || !hasVisibleState)
                CaptureVisibleState(group);

            hidden = false;
            RestoreVisibleState(group);
            UiTweenRunner.PlayAlpha(group, 1f, duration, curve);
        }

        public void Hide()
        {
            CanvasGroup group = EnsureCanvasGroup();
            if (!hidden || !hasVisibleState)
                CaptureVisibleState(group);

            hidden = true;
            ApplyHiddenState(group);
            UiTweenRunner.PlayAlpha(group, 0f, duration, curve);
        }

        public void ApplyInstant()
        {
            CanvasGroup group = EnsureCanvasGroup();
            if (!hasVisibleState)
                CaptureVisibleState(group);

            UiTweenRunner.CancelAlpha(group);
            group.alpha = hidden ? 0f : 1f;
            if (hidden)
                ApplyHiddenState(group);
            else
                RestoreVisibleState(group);
        }

        private void CaptureVisibleState(CanvasGroup group)
        {
            visibleInteractable = group.interactable;
            visibleBlocksRaycasts = group.blocksRaycasts;
            layoutElement = GetComponent<LayoutElement>();
            visibleIgnoreLayout = layoutElement != null && layoutElement.ignoreLayout;
            hasVisibleState = true;
        }

        private void RestoreVisibleState(CanvasGroup group)
        {
            group.interactable = visibleInteractable;
            group.blocksRaycasts = visibleBlocksRaycasts;
            SetLayoutIgnored(visibleIgnoreLayout);
        }

        private void ApplyHiddenState(CanvasGroup group)
        {
            group.interactable = false;
            group.blocksRaycasts = false;
            SetLayoutIgnored(collapseLayoutWhenHidden || visibleIgnoreLayout);
            ReleaseHiddenFocus();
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
            if (hidden)
                ReleaseHiddenFocus();
        }

        private void OnDisable()
        {
            focusReleasePending = false;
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
            if (layoutElement != null)
                layoutElement.ignoreLayout = ignored;
        }
    }
}
