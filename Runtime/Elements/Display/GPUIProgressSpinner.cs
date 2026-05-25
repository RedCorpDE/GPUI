using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GPUIProgressRing))]
    [AddComponentMenu("GPUI/Feedback/Progress Spinner")]
    public sealed class GPUIProgressSpinner : MonoBehaviour
    {
        [SerializeField] private float degreesPerSecond = 180f;
        [SerializeField] private bool playOnEnable = true;
        [SerializeField] private bool spinning;

        public float DegreesPerSecond
        {
            get => degreesPerSecond;
            set => degreesPerSecond = value;
        }

        public bool Spinning
        {
            get => spinning;
            set => spinning = value;
        }

        private void OnEnable()
        {
            if (playOnEnable)
                spinning = true;
        }

        private void Update()
        {
            if (!spinning || Mathf.Approximately(degreesPerSecond, 0f))
                return;

            transform.Rotate(0f, 0f, -degreesPerSecond * Time.unscaledDeltaTime);
        }
    }
}
