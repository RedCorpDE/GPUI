using UnityEngine;

namespace RedCorp.GPUI
{
    [CreateAssetMenu(menuName = "GPUI/Skins/Skin Palette", fileName = "GPUISkinPalette")]
    public sealed class GPUISkinPalette : ScriptableObject
    {
        public GPUIColorTokenSet colors;
        public GPUITypographySet typography;
        public GPUIShapeStyle defaultShape;
        public GPUIButtonSkin defaultButton;
        public GPUITextSkin defaultText;
        public GPUIInputSkin defaultInput;
        public GPUIWindowSkin defaultWindow;
    }
}
