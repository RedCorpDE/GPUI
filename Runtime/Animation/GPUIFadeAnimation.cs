using System.Collections;
using UnityEngine;

namespace RedCorp.GPUI
{
    [AddComponentMenu("GPUI/Animation/Fade Animation")]
    public sealed class GPUIFadeAnimation : GPUIAnimation
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private float from;
        [SerializeField] private float to = 1f;

        private void Reset()
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }

        protected override IEnumerator PlayRoutine()
        {
            if (canvasGroup == null)
                yield break;

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);
                canvasGroup.alpha = Mathf.Lerp(from, to, t);
                yield return null;
            }

            canvasGroup.alpha = to;
        }
    }
}
