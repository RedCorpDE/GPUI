using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Styles/Image Style")]
    public sealed class ImageUiStyle : UiBaseStyle
    {
        [SerializeField] private UiImageStyleData data = new UiImageStyleData();
        public UiImageStyleData Data => data ?? (data = new UiImageStyleData());
        public void SetData(UiImageStyleData nextData) => data = nextData ?? new UiImageStyleData();
    }
}
