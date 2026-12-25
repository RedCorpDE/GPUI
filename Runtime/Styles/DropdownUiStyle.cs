using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [CreateAssetMenu(menuName = "RedCorp GPUI/Styles/Dropdown Style")]
    public sealed class DropdownUiStyle : UiBaseStyle
    {
        [SerializeField] private UiDropdownStyleData data = new UiDropdownStyleData();
        public UiDropdownStyleData Data => data ?? (data = new UiDropdownStyleData());
        public void SetData(UiDropdownStyleData nextData) => data = nextData ?? new UiDropdownStyleData();
    }
}
