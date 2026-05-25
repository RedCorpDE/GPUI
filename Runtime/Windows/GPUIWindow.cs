using TMPro;
using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GPUIShapeRect))]
    [AddComponentMenu("GPUI/Windows/Window")]
    public class GPUIWindow : MonoBehaviour, IGPUIElement, IGPUIBackHandler
    {
        [SerializeField] private GPUISkin skin;
        [SerializeField] private bool usePaletteDefaultSkinWhenUnset = true;
        [SerializeField] private bool closeOnBack = true;
        [SerializeField] private GPUIVisualAppearanceData localAppearance;
        [SerializeField] private GPUIShapeRect background;
        [SerializeField] private TMP_Text title;
        [SerializeField] private bool visible = true;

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

        public virtual string PaletteDefaultSkinId => GPUIDefaultSkinIds.Window;
        public bool Visible => visible;
        public bool CanHandleBack => visible && closeOnBack;

        public TMP_Text Title
        {
            get => title;
            set
            {
                title = value;
                RefreshAppearance(CurrentPalette());
            }
        }

        public virtual void Show()
        {
            visible = true;
            gameObject.SetActive(true);
            GPUIManager.Instance?.RegisterBackHandler(this);
            RefreshAppearance(CurrentPalette());
        }

        public virtual void Hide()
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

        public virtual void RefreshAppearance(GPUIPalette palette)
        {
            EnsureTargets();
            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(palette, this);

            GPUIVisualAppearanceData appearance = localAppearance;
            GPUIDetailAppearance titleAppearance = localAppearance.Details;
            if (resolution.Skin is GPUIWindowSkin windowSkin)
            {
                appearance = windowSkin.Appearance;
                titleAppearance = windowSkin.Title;
            }
            else if (resolution.Skin is GPUISurfaceSkin surfaceSkin)
            {
                appearance = surfaceSkin.Appearance;
                titleAppearance = surfaceSkin.Appearance.Details;
            }

            background?.ApplyAppearance(appearance, palette);
            GPUIElementAppearanceApplier.ApplyText(title, titleAppearance, palette);
        }

        protected virtual void OnEnable()
        {
            EnsureTargets();
            visible = true;
            GPUIElementLifecycle.RegisterOrRefresh(this);
            if (closeOnBack)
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
