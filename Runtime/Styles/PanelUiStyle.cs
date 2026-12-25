using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [CreateAssetMenu(menuName = "RedCorp GPUI/Styles/Panel Style")]
    public sealed class PanelUiStyle : UiBaseStyle
    {
        [SerializeField] private UiPanelStyleData data = new UiPanelStyleData();
        public UiPanelStyleData Data => data ?? (data = new UiPanelStyleData());
        public void SetData(UiPanelStyleData nextData) => data = nextData ?? new UiPanelStyleData();
    }
}
