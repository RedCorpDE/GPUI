using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Windows/Modal")]
    public sealed class GPUIModal : GPUIWindow
    {
        [SerializeField] private GPUIShapeRect scrim;

        public override string PaletteDefaultSkinId => GPUIDefaultSkinIds.Modal;

        public GPUIShapeRect Scrim
        {
            get => scrim;
            set
            {
                scrim = value;
                RefreshAppearance(CurrentPalette());
            }
        }

        public override void RefreshAppearance(GPUIPalette palette)
        {
            base.RefreshAppearance(palette);
            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(palette, this);
            if (scrim != null && resolution.Skin is GPUIWindowSkin windowSkin)
                scrim.ApplyAppearance(windowSkin.ModalScrim, palette);
        }
    }
}
