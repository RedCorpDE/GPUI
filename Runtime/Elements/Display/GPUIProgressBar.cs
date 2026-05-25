using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Feedback/Progress Bar")]
    public sealed class GPUIProgressBar : MonoBehaviour, IGPUIElement
    {
        [SerializeField] private GPUISkin skin;
        [SerializeField] private bool usePaletteDefaultSkinWhenUnset = true;
        [SerializeField] private GPUIVisualAppearanceData localTrackAppearance;
        [SerializeField] private GPUIVisualAppearanceData localFillAppearance;
        [Range(0f, 1f)]
        [SerializeField] private float value;
        [SerializeField] private GPUIShapeRect track;
        [SerializeField] private GPUIShapeRect fill;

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
                ApplyFillAmount();
                GPUIElementExtensions.DispatchValueChanged(this, this.value);
            }
        }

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

        public void RefreshAppearance(GPUIPalette palette)
        {
            EnsureTargets();
            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(palette, this);

            GPUIVisualAppearanceData trackAppearance = localTrackAppearance;
            GPUIVisualAppearanceData fillAppearance = localFillAppearance;

            if (resolution.Skin is GPUIProgressSkin progressSkin)
            {
                trackAppearance = progressSkin.Track;
                fillAppearance = progressSkin.Fill;
            }
            else if (resolution.Skin is GPUISurfaceSkin surfaceSkin)
            {
                trackAppearance = surfaceSkin.Appearance;
            }

            track?.ApplyAppearance(trackAppearance, palette);
            fill?.ApplyAppearance(fillAppearance, palette);
            ApplyFillAmount();
        }

        private void OnEnable()
        {
            EnsureTargets();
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
            EnsureTargets();
            ApplyFillAmount();
            if (isActiveAndEnabled)
                RefreshAppearance(CurrentPalette());
        }
#endif

        private void EnsureTargets()
        {
            if (track == null)
                track = GetComponent<GPUIShapeRect>();
        }

        private void ApplyFillAmount()
        {
            if (fill == null)
                return;

            RectTransform rect = fill.rectTransform;
            rect.anchorMin = new Vector2(0f, rect.anchorMin.y);
            rect.anchorMax = new Vector2(value, rect.anchorMax.y);
        }

        private static GPUIPalette CurrentPalette()
        {
            GPUIManager manager = GPUIManager.Instance;
            return manager != null ? manager.ActivePalette : null;
        }
    }
}
