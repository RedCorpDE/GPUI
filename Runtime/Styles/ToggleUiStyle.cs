using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Styles/Toggle Style")]
    public sealed class ToggleUiStyle : UiBaseStyle
    {
        [SerializeField] private UiToggleStyleData data = new UiToggleStyleData();
        public UiToggleStyleData Data => data ?? (data = new UiToggleStyleData());
        public void SetData(UiToggleStyleData nextData) => data = nextData ?? new UiToggleStyleData();
    }
}
