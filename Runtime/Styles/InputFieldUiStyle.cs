using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [CreateAssetMenu(menuName = "RedCorp GPUI/Styles/Input Field Style")]
    public sealed class InputFieldUiStyle : UiBaseStyle
    {
        [SerializeField] private UiInputFieldStyleData data = new UiInputFieldStyleData();
        public UiInputFieldStyleData Data => data ?? (data = new UiInputFieldStyleData());
        public void SetData(UiInputFieldStyleData nextData) => data = nextData ?? new UiInputFieldStyleData();
    }
}
