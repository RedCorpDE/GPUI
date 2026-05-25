using TMPro;
using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GPUIShapeRect))]
    [AddComponentMenu("GPUI/Feedback/Badge")]
    public sealed class GPUIBadge : MonoBehaviour, IGPUIElement
    {
        [SerializeField] private GPUISkin skin;
        [SerializeField] private bool usePaletteDefaultSkinWhenUnset = true;
        [SerializeField] private GPUIVisualAppearanceData localAppearance;
        [SerializeField] private GPUIShapeRect background;
        [SerializeField] private TMP_Text label;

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

        public string PaletteDefaultSkinId => GPUIDefaultSkinIds.Badge;

        public TMP_Text Label
        {
            get => label;
            set
            {
                label = value;
                RefreshAppearance(CurrentPalette());
            }
        }

        public void RefreshAppearance(GPUIPalette palette)
        {
            EnsureTargets();
            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(palette, this);

            GPUIVisualAppearanceData appearance = localAppearance;
            if (resolution.Skin is GPUISurfaceSkin surfaceSkin)
                appearance = surfaceSkin.Appearance;

            background?.ApplyAppearance(appearance, palette);
            GPUIElementAppearanceApplier.ApplyText(label, appearance.Details, palette);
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
            EnsureTargets();
            if (isActiveAndEnabled)
                RefreshAppearance(CurrentPalette());
        }
#endif

        private void EnsureTargets()
        {
            if (background == null)
                background = GetComponent<GPUIShapeRect>();
        }

        private static GPUIPalette CurrentPalette()
        {
            GPUIManager manager = GPUIManager.Instance;
            return manager != null ? manager.ActivePalette : null;
        }
    }
}
