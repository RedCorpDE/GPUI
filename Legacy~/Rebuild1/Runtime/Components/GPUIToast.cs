using System.Collections;
using TMPro;
using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Toast")]
    public sealed class GPUIToast : GPUIPanel
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TextMeshProUGUI label;
        [Min(0f)]
        [SerializeField] private float defaultDuration = 3f;

        private Coroutine routine;

        private void Reset()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            label = GetComponentInChildren<TextMeshProUGUI>();
        }

        public void Show(string message)
        {
            Show(message, defaultDuration);
        }

        public void Show(string message, float duration)
        {
            if (label != null)
                label.text = message;

            SetVisible(true);
            if (routine != null)
                StopCoroutine(routine);
            if (duration > 0f)
                routine = StartCoroutine(HideAfter(duration));
        }

        public override void ApplySkin()
        {
            base.ApplySkin();
            GPUIComponentSkin resolved = SkinAsset as GPUIComponentSkin;
            if (label != null && resolved != null)
                label.color = resolved.GetContentColor(State);
        }

        public override bool ValidateReferences()
        {
            bool valid = true;
            if (canvasGroup == null)
            {
                LogMissingReference(nameof(canvasGroup));
                valid = false;
            }
            if (label == null)
            {
                LogMissingReference(nameof(label));
                valid = false;
            }
            return valid;
        }

        public void Hide()
        {
            SetVisible(false);
        }

        private IEnumerator HideAfter(float duration)
        {
            yield return new WaitForSecondsRealtime(duration);
            Hide();
            routine = null;
        }

        private void SetVisible(bool visible)
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = visible ? 1f : 0f;
                canvasGroup.interactable = visible;
                canvasGroup.blocksRaycasts = visible;
            }
            else
            {
                gameObject.SetActive(visible);
            }
        }
    }
}
