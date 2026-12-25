using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [CreateAssetMenu(menuName = "RedCorp GPUI/Styles/Button Style")]
    public sealed class ButtonUiStyle : UiBaseStyle
    {
        [SerializeField] private UiButtonStyleData data = new UiButtonStyleData();
        public UiButtonStyleData Data => data ?? (data = new UiButtonStyleData());
        public void SetData(UiButtonStyleData nextData) => data = nextData ?? new UiButtonStyleData();
    }
}
