using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Styles/Progress Bar Style")]
    public sealed class ProgressBarUiStyle : UiBaseStyle
    {
        [SerializeField] private UiProgressBarStyleData data = new UiProgressBarStyleData();
        public UiProgressBarStyleData Data => data ?? (data = new UiProgressBarStyleData());
        public void SetData(UiProgressBarStyleData nextData) => data = nextData ?? new UiProgressBarStyleData();
    }
}
