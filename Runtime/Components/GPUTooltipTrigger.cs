using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Tooltip Trigger")]
    public sealed class GPUTooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private GPUTooltip tooltip;
        [TextArea]
        [SerializeField] private string text;
        [Min(0f)]
        [SerializeField] private float showDelay = 0.25f;

        private Coroutine showRoutine;

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (tooltip == null)
                return;

            if (showRoutine != null)
                StopCoroutine(showRoutine);
            showRoutine = showDelay > 0f ? StartCoroutine(ShowAfterDelay()) : null;
            if (showDelay <= 0f)
                tooltip.Show(text);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (showRoutine != null)
            {
                StopCoroutine(showRoutine);
                showRoutine = null;
            }

            if (tooltip != null)
                tooltip.Hide();
        }

        private IEnumerator ShowAfterDelay()
        {
            yield return new WaitForSecondsRealtime(showDelay);
            showRoutine = null;
            if (tooltip != null)
                tooltip.Show(text);
        }
    }
}
