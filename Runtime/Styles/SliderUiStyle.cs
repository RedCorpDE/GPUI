using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Styles/Slider Style")]
    public sealed class SliderUiStyle : UiBaseStyle
    {
        [SerializeField] private UiSliderStyleData data = new UiSliderStyleData();
        public UiSliderStyleData Data => data ?? (data = new UiSliderStyleData());
        public void SetData(UiSliderStyleData nextData) => data = nextData ?? new UiSliderStyleData();
    }
}
