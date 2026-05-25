using UnityEngine;

namespace RedCorp.GPUI
{
    [AddComponentMenu("GPUI/Display/Icon")]
    public sealed class GPUIIcon : GPUIImage
    {
        [SerializeField] private GPUIDetailAppearance localIconAppearance;

        public override string PaletteDefaultSkinId => GPUIDefaultSkinIds.Icon;

        public override void RefreshAppearance(GPUIPalette palette)
        {
            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(
                palette,
                Skin,
                UsePaletteDefaultSkinWhenUnset,
                GPUIDefaultSkinIds.Icon);

            if (resolution.Skin is GPUIIconSkin iconSkin)
            {
                GPUIElementAppearanceApplier.ApplyIcon(this, iconSkin.Details, palette);
                return;
            }

            base.RefreshAppearance(palette);
            GPUIElementAppearanceApplier.ApplyIcon(this, localIconAppearance, palette);
        }
    }
}
