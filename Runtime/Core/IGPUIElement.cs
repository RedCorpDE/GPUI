namespace RedCorp.GPUI
{
    public interface IGPUIElement
    {
        GPUISkin Skin { get; }
        bool UsePaletteDefaultSkinWhenUnset { get; }
        string PaletteDefaultSkinId { get; }

        void RefreshAppearance(GPUIPalette palette);
    }
}
