using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    [AddComponentMenu("GPUI/Display/Image")]
    public class GPUIImage : Image, IGPUIElement
    {
        [SerializeField] private GPUISkin skin;
        [SerializeField] private bool usePaletteDefaultSkinWhenUnset = true;
        [SerializeField] private GPUIBackgroundAppearance localAppearance;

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

        public virtual string PaletteDefaultSkinId => GPUIDefaultSkinIds.Image;
        public GPUIBackgroundAppearance LocalAppearance => localAppearance;

        public virtual void RefreshAppearance(GPUIPalette palette)
        {
            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(palette, this);

            if (resolution.Skin is GPUIImageSkin imageSkin)
            {
                GPUIElementAppearanceApplier.ApplyBackground(this, imageSkin.Image, palette);
                return;
            }

            if (resolution.Skin is GPUISurfaceSkin surfaceSkin)
            {
                GPUIElementAppearanceApplier.ApplyBackground(this, surfaceSkin.Appearance.Background, palette);
                return;
            }

            GPUIElementAppearanceApplier.ApplyBackground(this, localAppearance, palette);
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
