using TMPro;
using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Tooltip")]
    public sealed class GPUTooltip : GPUIPanel
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private bool followPointer = true;
        [SerializeField] private Vector2 pointerOffset = new Vector2(16f, -16f);

        private RectTransform rectTransform;

        private void Reset()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            label = GetComponentInChildren<TextMeshProUGUI>();
            rectTransform = transform as RectTransform;
        }

        private void Awake()
        {
            rectTransform = transform as RectTransform;
        }

        private void Update()
        {
            if (followPointer && canvasGroup != null && canvasGroup.alpha > 0f && rectTransform != null)
                rectTransform.position = (Vector2)Input.mousePosition + pointerOffset;
        }

        public void Show(string text)
        {
            if (label != null)
                label.text = text;
            SetVisible(true);
        }

        public void Hide()
        {
            SetVisible(false);
        }

        private void SetVisible(bool visible)
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = visible ? 1f : 0f;
                canvasGroup.blocksRaycasts = visible;
                canvasGroup.interactable = visible;
            }
            else
            {
                gameObject.SetActive(visible);
            }
        }
    }
}
