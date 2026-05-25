using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GPUIShapeRect))]
    [AddComponentMenu("GPUI/Windows/Popover")]
    public class GPUIPopover : MonoBehaviour, IGPUIElement, IGPUIBackHandler
    {
        [SerializeField] private GPUISkin skin;
        [SerializeField] private bool usePaletteDefaultSkinWhenUnset = true;
        [SerializeField] private GPUIVisualAppearanceData localAppearance;
        [SerializeField] private GPUIShapeRect background;
        [SerializeField] private bool visible;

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
        public bool Visible => visible;
        public bool CanHandleBack => visible;

        public void Show()
        {
            visible = true;
            gameObject.SetActive(true);
            GPUIManager.Instance?.RegisterBackHandler(this);
            RefreshAppearance(CurrentPalette());
        }

        public void Hide()
        {
            visible = false;
            GPUIManager.Instance?.UnregisterBackHandler(this);
            gameObject.SetActive(false);
        }

        public bool HandleBack()
        {
            if (!CanHandleBack)
                return false;

            Hide();
            return true;
        }

        public void RefreshAppearance(GPUIPalette palette)
        {
            EnsureTargets();
            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(palette, this);

            GPUIVisualAppearanceData appearance = localAppearance;
            if (resolution.Skin is GPUISurfaceSkin surfaceSkin)
                appearance = surfaceSkin.Appearance;

            background?.ApplyAppearance(appearance, palette);
        }

        protected virtual void OnEnable()
        {
            EnsureTargets();
            visible = true;
            GPUIElementLifecycle.RegisterOrRefresh(this);
            GPUIManager.Instance?.RegisterBackHandler(this);
        }

        protected virtual void OnDisable()
        {
            GPUIElementLifecycle.Unregister(this);
            GPUIManager.Instance?.UnregisterBackHandler(this);
        }

        protected void EnsureTargets()
        {
            if (background == null)
                background = GetComponent<GPUIShapeRect>();
        }

        protected static GPUIPalette CurrentPalette()
        {
            GPUIManager manager = GPUIManager.Instance;
            return manager != null ? manager.ActivePalette : null;
        }
    }
}
