using UnityEngine;

namespace RedCorp.GPUI
{
    [AddComponentMenu("GPUI/Shapes/Progress Ring")]
    public sealed class GPUIProgressRing : MonoBehaviour
    {
        [SerializeField] private GPUIShapeSector sector;
        [Range(0f, 1f)]
        [SerializeField] private float value = 1f;

        public float Value
        {
            get => value;
            set
            {
                this.value = Mathf.Clamp01(value);
                Apply();
            }
        }

        private void Reset()
        {
            sector = GetComponent<GPUIShapeSector>();
        }

        private void OnEnable()
        {
            Apply();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            value = Mathf.Clamp01(value);
            Apply();
        }
#endif

        private void Apply()
        {
            if (sector != null)
                sector.Progress = value;
        }
    }
}
