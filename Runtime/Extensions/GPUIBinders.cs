using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Binders/Value To Text Binder")]
    public sealed class GPUIValueToTextBinder : MonoBehaviour, IGPUIValueChangedExtension
    {
        [SerializeField] private TMP_Text targetText;
        [SerializeField] private string format = "{0}";

        public void SetValue(float value) => Apply(value);
        public void SetValue(int value) => Apply(value);
        public void SetValue(string value) => Apply(value);
        public void SetText(string value) => Apply(value);
        public void OnValueChanged(IGPUIElement element, object value) => Apply(value);

        private void Reset()
        {
            targetText = GetComponent<TMP_Text>();
        }

        private void Apply(object value)
        {
            if (targetText == null)
                targetText = GetComponent<TMP_Text>();

            if (targetText != null)
                targetText.text = string.Format(format, value);
        }
    }

    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Binders/Interactable Binder")]
    public sealed class GPUIInteractableBinder : MonoBehaviour
    {
        [SerializeField] private Selectable target;

        public void SetInteractable(bool interactable)
        {
            EnsureTarget();

            if (target != null)
                target.interactable = interactable;
        }

        private void Reset()
        {
            target = GetComponent<Selectable>();
        }

        private void EnsureTarget()
        {
            if (target == null)
                target = GetComponent<Selectable>();
        }
    }

    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Binders/Progress Binder")]
    public sealed class GPUIProgressBinder : MonoBehaviour
    {
        [SerializeField] private GPUIProgressBar progressBar;
        [SerializeField] private GPUIProgressRing progressRing;
        [SerializeField] private Slider slider;

        public void SetNormalizedValue(float value)
        {
            EnsureTargets();
            float normalized = Mathf.Clamp01(value);
            if (progressBar != null)
                progressBar.Value = normalized;
            if (progressRing != null)
                progressRing.Value = normalized;
            if (slider != null)
                slider.normalizedValue = normalized;
        }

        public void SetValue(float value)
        {
            EnsureTargets();
            if (slider != null)
                slider.value = value;
            else
                SetNormalizedValue(value);
        }

        private void Reset()
        {
            progressBar = GetComponent<GPUIProgressBar>();
            progressRing = GetComponent<GPUIProgressRing>();
            slider = GetComponent<Slider>();
        }

        private void EnsureTargets()
        {
            if (progressBar == null)
                progressBar = GetComponent<GPUIProgressBar>();
            if (progressRing == null)
                progressRing = GetComponent<GPUIProgressRing>();
            if (slider == null)
                slider = GetComponent<Slider>();
        }
    }

    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Binders/Visibility Binder")]
    public sealed class GPUIVisibilityBinder : MonoBehaviour
    {
        [SerializeField] private GameObject targetObject;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private GPUIWindow window;
        [SerializeField] private GPUIVisibilityTransition transition;

        public void SetVisible(bool visible)
        {
            EnsureTargets();
            if (transition != null)
            {
                transition.SetVisible(visible);
                return;
            }

            if (window != null)
            {
                if (visible)
                    window.Show();
                else
                    window.Hide();
                return;
            }

            if (canvasGroup != null)
            {
                canvasGroup.alpha = visible ? 1f : 0f;
                canvasGroup.interactable = visible;
                canvasGroup.blocksRaycasts = visible;
            }

            if (targetObject != null)
                targetObject.SetActive(visible);
        }

        private void Reset()
        {
            targetObject = gameObject;
            canvasGroup = GetComponent<CanvasGroup>();
            window = GetComponent<GPUIWindow>();
            transition = GetComponent<GPUIVisibilityTransition>();
        }

        private void EnsureTargets()
        {
            if (targetObject == null)
                targetObject = gameObject;
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();
            if (window == null)
                window = GetComponent<GPUIWindow>();
            if (transition == null)
                transition = GetComponent<GPUIVisibilityTransition>();
        }
    }
}
