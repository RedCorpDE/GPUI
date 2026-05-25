using UnityEngine;

namespace RedCorp.GPUI
{
    [CreateAssetMenu(menuName = "GPUI/Skins/Text Skin", fileName = "GPUITextSkin")]
    public sealed class GPUITextSkin : GPUISkin
    {
        [SerializeField] private GPUIDetailAppearance details;

        public GPUIDetailAppearance Details
        {
            get => details;
            set => details = value;
        }
    }

    [CreateAssetMenu(menuName = "GPUI/Skins/Image Skin", fileName = "GPUIImageSkin")]
    public sealed class GPUIImageSkin : GPUISkin
    {
        [SerializeField] private GPUIBackgroundAppearance image;

        public GPUIBackgroundAppearance Image
        {
            get => image;
            set => image = value;
        }
    }

    [CreateAssetMenu(menuName = "GPUI/Skins/Icon Skin", fileName = "GPUIIconSkin")]
    public sealed class GPUIIconSkin : GPUISkin
    {
        [SerializeField] private GPUIDetailAppearance details;

        public GPUIDetailAppearance Details
        {
            get => details;
            set => details = value;
        }
    }
}
