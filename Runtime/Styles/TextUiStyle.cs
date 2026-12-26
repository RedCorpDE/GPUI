using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Styles/Text Style")]
    public sealed class TextUiStyle : UiBaseStyle
    {
        [SerializeField] private UiTextStyleData data = new UiTextStyleData();
        public UiTextStyleData Data => data ?? (data = new UiTextStyleData());
        public void SetData(UiTextStyleData nextData) => data = nextData ?? new UiTextStyleData();
    }
}
