namespace RedCorp.GPUI
{
    public static class GPUIElementResolver
    {
        public static GPUIElementSkinResolution ResolveSkin(
            GPUIPalette palette,
            GPUISkin explicitSkin,
            bool usePaletteDefaultSkinWhenUnset,
            string defaultSkinId)
        {
            if (explicitSkin != null)
            {
                GPUISkinKey key = explicitSkin.SkinKey;
                if (key != null && GPUIPaletteResolver.TryResolveReplacementSkin(palette, key, out GPUISkin replacement))
                    return new GPUIElementSkinResolution(GPUIElementSkinSource.PaletteReplacementSkin, replacement);

                return new GPUIElementSkinResolution(GPUIElementSkinSource.ExplicitSkin, explicitSkin);
            }

            if (usePaletteDefaultSkinWhenUnset &&
                !string.IsNullOrEmpty(defaultSkinId) &&
                GPUIPaletteResolver.TryResolveDefaultSkin(palette, defaultSkinId, out GPUISkin defaultSkin))
            {
                return new GPUIElementSkinResolution(GPUIElementSkinSource.PaletteDefaultSkin, defaultSkin);
            }

            return new GPUIElementSkinResolution(GPUIElementSkinSource.LocalAppearance, null);
        }

        public static GPUIElementSkinResolution ResolveSkin(GPUIPalette palette, IGPUIElement element)
        {
            if (element == null)
                return new GPUIElementSkinResolution(GPUIElementSkinSource.LocalAppearance, null);

            return ResolveSkin(
                palette,
                element.Skin,
                element.UsePaletteDefaultSkinWhenUnset,
                element.PaletteDefaultSkinId);
        }
    }
}
