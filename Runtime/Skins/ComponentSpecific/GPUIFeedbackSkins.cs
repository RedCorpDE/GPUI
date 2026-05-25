using UnityEngine;

namespace RedCorp.GPUI
{
    [CreateAssetMenu(menuName = "GPUI/Skins/Scroll View Skin", fileName = "GPUIScrollViewSkin")]
    public sealed class GPUIScrollViewSkin : GPUISurfaceSkin
    {
        [SerializeField] private GPUIVisualAppearanceData viewport;
        [SerializeField] private GPUIVisualAppearanceData scrollbar;
        [SerializeField] private GPUIVisualAppearanceData handle;

        public GPUIVisualAppearanceData Viewport
        {
            get => viewport;
            set => viewport = value;
        }

        public GPUIVisualAppearanceData Scrollbar
        {
            get => scrollbar;
            set => scrollbar = value;
        }

        public GPUIVisualAppearanceData Handle
        {
            get => handle;
            set => handle = value;
        }
    }

    [CreateAssetMenu(menuName = "GPUI/Skins/Window Skin", fileName = "GPUIWindowSkin")]
    public sealed class GPUIWindowSkin : GPUISurfaceSkin
    {
        [SerializeField] private GPUIDetailAppearance title;
        [SerializeField] private GPUIVisualAppearanceData content;
        [SerializeField] private GPUIVisualAppearanceData modalScrim;

        public GPUIDetailAppearance Title
        {
            get => title;
            set => title = value;
        }

        public GPUIVisualAppearanceData Content
        {
            get => content;
            set => content = value;
        }

        public GPUIVisualAppearanceData ModalScrim
        {
            get => modalScrim;
            set => modalScrim = value;
        }
    }

    [CreateAssetMenu(menuName = "GPUI/Skins/Tooltip Skin", fileName = "GPUITooltipSkin")]
    public sealed class GPUITooltipSkin : GPUISurfaceSkin
    {
    }

    [CreateAssetMenu(menuName = "GPUI/Skins/Toast Skin", fileName = "GPUIToastSkin")]
    public sealed class GPUIToastSkin : GPUISurfaceSkin
    {
    }

    [CreateAssetMenu(menuName = "GPUI/Skins/Badge Skin", fileName = "GPUIBadgeSkin")]
    public sealed class GPUIBadgeSkin : GPUISurfaceSkin
    {
    }

    [CreateAssetMenu(menuName = "GPUI/Skins/Progress Skin", fileName = "GPUIProgressSkin")]
    public sealed class GPUIProgressSkin : GPUISurfaceSkin
    {
        [SerializeField] private GPUIVisualAppearanceData track;
        [SerializeField] private GPUIVisualAppearanceData fill;

        public GPUIVisualAppearanceData Track
        {
            get => track;
            set => track = value;
        }

        public GPUIVisualAppearanceData Fill
        {
            get => fill;
            set => fill = value;
        }
    }
}
