using TMPro;
using UnityEngine;

namespace RedCorp.GPUI
{
    [AddComponentMenu("GPUI/Display/Text")]
    public class GPUIText : TextMeshProUGUI, IGPUIElement
    {
        [SerializeField] private GPUISkin skin;
        [SerializeField] private bool usePaletteDefaultSkinWhenUnset = true;
        [SerializeField] private GPUIDetailAppearance localAppearance;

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

        public string PaletteDefaultSkinId => GPUIDefaultSkinIds.Text;
        public GPUIDetailAppearance LocalAppearance => localAppearance;

        public void RefreshAppearance(GPUIPalette palette)
        {
            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(palette, this);
            if (resolution.Skin is GPUITextSkin textSkin)
            {
                GPUIElementAppearanceApplier.ApplyText(this, textSkin.Details, palette);
                return;
            }

            if (resolution.Skin is GPUISurfaceSkin surfaceSkin)
            {
                GPUIElementAppearanceApplier.ApplyText(this, surfaceSkin.Appearance.Details, palette);
                return;
            }

            GPUIElementAppearanceApplier.ApplyText(this, localAppearance, palette);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            GPUIElementLifecycle.RegisterOrRefresh(this);
        }

        protected override void OnDisable()
        {
            GPUIElementLifecycle.Unregister(this);
            base.OnDisable();
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            if (isActiveAndEnabled)
                RefreshAppearance(CurrentPalette());
        }
#endif

        private static GPUIPalette CurrentPalette()
        {
            GPUIManager manager = GPUIManager.Instance;
            return manager != null ? manager.ActivePalette : null;
        }
    }
}
