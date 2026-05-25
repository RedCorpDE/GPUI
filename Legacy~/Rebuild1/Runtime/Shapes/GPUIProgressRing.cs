using UnityEngine;

namespace RedCorp.GPUI
{
    [AddComponentMenu("GPUI/Shapes/Progress Ring")]
    public sealed class GPUIProgressRing : GPUIComponent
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

        protected override void OnEnable()
        {
            base.OnEnable();
            Apply();
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            value = Mathf.Clamp01(value);
            Apply();
        }
#endif

        private void Apply()
        {
            if (sector != null)
                sector.Progress = value;
        }

        public override void ApplySkin()
        {
            GPUIComponentSkin skin = SkinAsset as GPUIComponentSkin;
            if (sector != null && skin != null)
            {
                GPUIShapeStyle shape = skin.ResolveBackgroundShape();
                if (shape != null)
                    sector.FillColor = shape.GetFillColor(GPUIState.Selected);
            }
            Apply();
        }

        public override bool ValidateReferences()
        {
            if (sector != null)
                return true;

            LogMissingReference(nameof(sector));
            return false;
        }
    }
}
