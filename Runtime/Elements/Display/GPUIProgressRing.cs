using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GPUIShapeSector))]
    [AddComponentMenu("GPUI/Feedback/Progress Ring")]
    public sealed class GPUIProgressRing : MonoBehaviour, IGPUIElement
    {
        [SerializeField] private GPUISkin skin;
        [SerializeField] private bool usePaletteDefaultSkinWhenUnset = true;
        [SerializeField] private GPUIVisualAppearanceData localFillAppearance;
        [Range(0f, 1f)]
        [SerializeField] private float value = 1f;
        [Range(0f, 1f)]
        [SerializeField] private float innerRadius = 0.65f;
        [SerializeField] private GPUIShapeSector sector;

        public GPUISkin Skin
        {
            get => skin;
            set
            {
                skin = value;
                RefreshAppearance(CurrentPalette());
            }
        }

        public bool UsePaletteDefaultSkinWhenUnset
        {
            get => usePaletteDefaultSkinWhenUnset;
            set
            {
                usePaletteDefaultSkinWhenUnset = value;
                RefreshAppearance(CurrentPalette());
            }
        }

        public string PaletteDefaultSkinId => GPUIDefaultSkinIds.Progress;

        public float Value
        {
            get => value;
            set
            {
                this.value = Mathf.Clamp01(value);
                ApplyProgress();
                GPUIElementExtensions.DispatchValueChanged(this, this.value);
            }
        }

        public float InnerRadius
        {
            get => innerRadius;
            set
            {
                innerRadius = Mathf.Clamp01(value);
                ApplyProgress();
            }
        }

        public void RefreshAppearance(GPUIPalette palette)
        {
            EnsureTarget();
            if (sector == null)
                return;

            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(palette, this);
            GPUIVisualAppearanceData appearance = localFillAppearance;
            if (resolution.Skin is GPUIProgressSkin progressSkin)
                appearance = progressSkin.Fill;
            else if (resolution.Skin is GPUISurfaceSkin surfaceSkin)
                appearance = surfaceSkin.Appearance;

            sector.ApplyAppearance(appearance, palette);
            ApplyProgress();
        }

        private void OnEnable()
        {
            EnsureTarget();
            GPUIElementLifecycle.RegisterOrRefresh(this);
        }

        private void OnDisable()
        {
            GPUIElementLifecycle.Unregister(this);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            value = Mathf.Clamp01(value);
            innerRadius = Mathf.Clamp01(innerRadius);
            EnsureTarget();
            ApplyProgress();
            if (isActiveAndEnabled)
                RefreshAppearance(CurrentPalette());
        }
#endif

        private void EnsureTarget()
        {
            if (sector == null)
                sector = GetComponent<GPUIShapeSector>();
        }

        private void ApplyProgress()
        {
            if (sector == null)
                return;

            sector.InnerRadius = innerRadius;
            sector.Progress = value;
        }

        private static GPUIPalette CurrentPalette()
        {
            GPUIManager manager = GPUIManager.Instance;
            return manager != null ? manager.ActivePalette : null;
        }
    }
}
