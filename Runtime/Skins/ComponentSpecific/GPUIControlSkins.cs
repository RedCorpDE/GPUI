using UnityEngine;

namespace RedCorp.GPUI
{
    [CreateAssetMenu(menuName = "GPUI/Skins/Button Skin", fileName = "GPUIButtonSkin")]
    public sealed class GPUIButtonSkin : GPUISelectableSkin
    {
    }

    [CreateAssetMenu(menuName = "GPUI/Skins/Toggle Skin", fileName = "GPUIToggleSkin")]
    public sealed class GPUIToggleSkin : GPUISelectableSkin
    {
        [SerializeField] private GPUIVisualAppearanceData checkmark;
        [SerializeField] private GPUIVisualAppearanceData switchTrack;
        [SerializeField] private GPUIVisualAppearanceData switchThumb;

        public GPUIVisualAppearanceData Checkmark
        {
            get => checkmark;
            set => checkmark = value;
        }

        public GPUIVisualAppearanceData SwitchTrack
        {
            get => switchTrack;
            set => switchTrack = value;
        }

        public GPUIVisualAppearanceData SwitchThumb
        {
            get => switchThumb;
            set => switchThumb = value;
        }
    }

    [CreateAssetMenu(menuName = "GPUI/Skins/Input Skin", fileName = "GPUIInputSkin")]
    public sealed class GPUIInputSkin : GPUISelectableSkin
    {
        [SerializeField] private GPUIDetailAppearance valueText;
        [SerializeField] private GPUIDetailAppearance placeholder;
        [SerializeField] private GPUIDetailAppearance helper;
        [SerializeField] private GPUIDetailAppearance error;

        public GPUIDetailAppearance ValueText
        {
            get => valueText;
            set => valueText = value;
        }

        public GPUIDetailAppearance Placeholder
        {
            get => placeholder;
            set => placeholder = value;
        }

        public GPUIDetailAppearance Helper
        {
            get => helper;
            set => helper = value;
        }

        public GPUIDetailAppearance Error
        {
            get => error;
            set => error = value;
        }
    }

    [CreateAssetMenu(menuName = "GPUI/Skins/Dropdown Skin", fileName = "GPUIDropdownSkin")]
    public sealed class GPUIDropdownSkin : GPUISelectableSkin
    {
        [SerializeField] private GPUIDetailAppearance caption;
        [SerializeField] private GPUIDetailAppearance arrow;
        [SerializeField] private GPUIVisualAppearanceData listRow;

        public GPUIDetailAppearance Caption
        {
            get => caption;
            set => caption = value;
        }

        public GPUIDetailAppearance Arrow
        {
            get => arrow;
            set => arrow = value;
        }

        public GPUIVisualAppearanceData ListRow
        {
            get => listRow;
            set => listRow = value;
        }
    }

    [CreateAssetMenu(menuName = "GPUI/Skins/Slider Skin", fileName = "GPUISliderSkin")]
    public sealed class GPUISliderSkin : GPUISelectableSkin
    {
        [SerializeField] private GPUIVisualAppearanceData track;
        [SerializeField] private GPUIVisualAppearanceData fill;
        [SerializeField] private GPUIVisualAppearanceData handle;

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

        public GPUIVisualAppearanceData Handle
        {
            get => handle;
            set => handle = value;
        }
    }
}
