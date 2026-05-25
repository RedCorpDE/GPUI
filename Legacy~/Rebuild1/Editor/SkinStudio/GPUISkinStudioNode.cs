using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    public enum GPUISkinStudioNodeType
    {
        Root,
        Palette,
        Group,
        Asset
    }

    public sealed class GPUISkinStudioNode
    {
        public GPUISkinStudioNode(
            int id,
            string displayName,
            GPUISkinStudioNodeType type,
            GPUISkinStudioAssetKind kind,
            GPUISkinStudioAssetIndex.PaletteRecord palette,
            GPUISkinStudioAssetIndex.AssetRecord asset,
            string folder)
        {
            Id = id;
            DisplayName = displayName;
            Type = type;
            Kind = kind;
            Palette = palette;
            Record = asset;
            Folder = folder;
        }

        public int Id { get; }
        public string DisplayName { get; }
        public GPUISkinStudioNodeType Type { get; }
        public GPUISkinStudioAssetKind Kind { get; }
        public GPUISkinStudioAssetIndex.PaletteRecord Palette { get; }
        public GPUISkinStudioAssetIndex.AssetRecord Record { get; }
        public string Folder { get; }
        public Object Asset => Record.Asset != null ? Record.Asset : Palette != null ? Palette.Palette : null;
        public bool HasPalette => Palette != null;
        public bool HasAsset => Record.Asset != null;
        public bool IsGroup => Type == GPUISkinStudioNodeType.Group;
    }
}
