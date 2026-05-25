using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GPUIShapeRect))]
    [AddComponentMenu("GPUI/Display/Divider")]
    public sealed class GPUIDivider : MonoBehaviour, IGPUIElement
    {
        [SerializeField] private GPUISkin skin;
        [SerializeField] private bool usePaletteDefaultSkinWhenUnset = true;
        [SerializeField] private GPUIVisualAppearanceData localAppearance;
        [SerializeField] private GPUIShapeRect target;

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

        public string PaletteDefaultSkinId => GPUIDefaultSkinIds.Surface;
        public GPUIVisualAppearanceData LocalAppearance => localAppearance;

        public void RefreshAppearance(GPUIPalette palette)
        {
            EnsureTarget();
            if (target == null)
                return;

            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(palette, this);
            if (resolution.Skin is GPUISurfaceSkin surfaceSkin)
            {
                target.ApplyAppearance(surfaceSkin.Appearance, palette);
                return;
            }

            target.ApplyAppearance(localAppearance, palette);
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
            EnsureTarget();
            if (isActiveAndEnabled)
                RefreshAppearance(CurrentPalette());
        }
#endif

        private void EnsureTarget()
        {
            if (target == null)
                target = GetComponent<GPUIShapeRect>();
        }

        private static GPUIPalette CurrentPalette()
        {
            GPUIManager manager = GPUIManager.Instance;
            return manager != null ? manager.ActivePalette : null;
        }
    }
}
