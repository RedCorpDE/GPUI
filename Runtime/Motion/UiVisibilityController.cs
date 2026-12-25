using UnityEngine;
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

        public bool Hidden => hidden;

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
            hidden = false;
            SetLayoutIgnored(false);
            CanvasGroup group = EnsureCanvasGroup();
            group.interactable = true;
            group.blocksRaycasts = true;
            UiTweenRunner.PlayAlpha(group, 1f, duration, curve);
        }

        public void Hide()
        {
            hidden = true;
            CanvasGroup group = EnsureCanvasGroup();
            group.interactable = false;
            group.blocksRaycasts = false;
            UiTweenRunner.PlayAlpha(group, 0f, duration, curve);
            SetLayoutIgnored(collapseLayoutWhenHidden);
        }

        public void ApplyInstant()
        {
            CanvasGroup group = EnsureCanvasGroup();
            UiTweenRunner.CancelAlpha(group);
            group.alpha = hidden ? 0f : 1f;
            group.interactable = !hidden;
            group.blocksRaycasts = !hidden;
            SetLayoutIgnored(hidden && collapseLayoutWhenHidden);
        }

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
            LayoutElement element = GetComponent<LayoutElement>();
            if (element == null && ignored)
                element = gameObject.AddComponent<LayoutElement>();
            if (element != null)
                element.ignoreLayout = ignored;
        }
    }
}
