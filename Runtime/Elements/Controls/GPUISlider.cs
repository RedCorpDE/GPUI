using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    [AddComponentMenu("GPUI/Controls/Slider")]
    public sealed class GPUISlider : Slider, IGPUIElement
    {
        [SerializeField] private GPUISkin skin;
        [SerializeField] private bool usePaletteDefaultSkinWhenUnset = true;
        [SerializeField] private GPUIVisualAppearanceData localTrackAppearance;
        [SerializeField] private GPUIVisualAppearanceData localFillAppearance;
        [SerializeField] private GPUIVisualAppearanceData localHandleAppearance;
        [SerializeField] private GPUIShapeRect track;
        [SerializeField] private GPUIShapeRect fill;
        [SerializeField] private GPUIShapeRect handle;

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

        public string PaletteDefaultSkinId => GPUIDefaultSkinIds.Slider;

        public GPUIShapeRect Track
        {
            get => track;
            set
            {
                track = value;
                RefreshAppearance(CurrentPalette());
            }
        }

        public GPUIShapeRect Fill
        {
            get => fill;
            set
            {
                fill = value;
                RefreshAppearance(CurrentPalette());
            }
        }

        public GPUIShapeRect Handle
        {
            get => handle;
            set
            {
                handle = value;
                if (handle != null)
                    targetGraphic = handle;
                RefreshAppearance(CurrentPalette());
            }
        }

        public void RefreshAppearance(GPUIPalette palette)
        {
            EnsureTargets();
            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(palette, this);

            GPUIVisualAppearanceData trackAppearance = localTrackAppearance;
            GPUIVisualAppearanceData fillAppearance = localFillAppearance;
            GPUIVisualAppearanceData handleAppearance = localHandleAppearance;

            if (resolution.Skin is GPUISliderSkin sliderSkin)
            {
                trackAppearance = sliderSkin.Track;
                fillAppearance = sliderSkin.Fill;
                handleAppearance = sliderSkin.Handle;
            }
            else if (resolution.Skin is GPUISurfaceSkin surfaceSkin)
            {
                trackAppearance = surfaceSkin.Appearance;
            }

            track?.ApplyAppearance(trackAppearance, palette);
            fill?.ApplyAppearance(fillAppearance, palette);
            handle?.ApplyAppearance(handleAppearance, palette);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            EnsureTargets();
            onValueChanged.AddListener(OnSliderValueChanged);
            GPUIElementLifecycle.RegisterOrRefresh(this);
        }

        protected override void OnDisable()
        {
            GPUIElementLifecycle.Unregister(this);
            onValueChanged.RemoveListener(OnSliderValueChanged);
            base.OnDisable();
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            EnsureTargets();
            if (isActiveAndEnabled)
                RefreshAppearance(CurrentPalette());
        }
#endif

        private void EnsureTargets()
        {
            if (fill == null && fillRect != null)
                fill = fillRect.GetComponent<GPUIShapeRect>();

            if (handle == null && handleRect != null)
                handle = handleRect.GetComponent<GPUIShapeRect>();

            if (handle != null && targetGraphic == null)
                targetGraphic = handle;
        }

        private void OnSliderValueChanged(float value)
        {
            GPUIElementExtensions.DispatchValueChanged(this, value);
        }

        private static GPUIPalette CurrentPalette()
        {
            GPUIManager manager = GPUIManager.Instance;
            return manager != null ? manager.ActivePalette : null;
        }
    }
}
