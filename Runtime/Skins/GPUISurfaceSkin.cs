using UnityEngine;

namespace RedCorp.GPUI
{
    public class GPUISurfaceSkin : GPUISkin
    {
        [SerializeField] private GPUIVisualAppearanceData appearance;

        public GPUIVisualAppearanceData Appearance
        {
            get => appearance;
            set => appearance = value;
        }
    }
}
