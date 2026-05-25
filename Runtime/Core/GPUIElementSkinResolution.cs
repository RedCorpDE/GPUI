namespace RedCorp.GPUI
{
    public enum GPUIElementSkinSource
    {
        LocalAppearance,
        ExplicitSkin,
        PaletteReplacementSkin,
        PaletteDefaultSkin
    }

    public readonly struct GPUIElementSkinResolution
    {
        public GPUIElementSkinResolution(GPUIElementSkinSource source, GPUISkin skin)
        {
            Source = source;
            Skin = skin;
        }

        public GPUIElementSkinSource Source { get; }
        public GPUISkin Skin { get; }
        public bool HasSkin => Skin != null;
        public bool UsesLocalAppearance => Source == GPUIElementSkinSource.LocalAppearance;
    }
}
