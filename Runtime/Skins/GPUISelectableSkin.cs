using UnityEngine;

namespace RedCorp.GPUI
{
    public class GPUISelectableSkin : GPUISurfaceSkin
    {
        [SerializeField] private GPUISelectableAppearanceData states;

        public GPUISelectableAppearanceData States
        {
            get => states;
            set => states = value;
        }
    }
}
