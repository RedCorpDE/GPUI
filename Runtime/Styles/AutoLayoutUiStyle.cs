using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Styles/Auto Layout Style")]
    public sealed class AutoLayoutUiStyle : UiBaseStyle
    {
        [SerializeField] private UiAutoLayoutStyleData data = new UiAutoLayoutStyleData();
        public UiAutoLayoutStyleData Data => data ?? (data = new UiAutoLayoutStyleData());
        public void SetData(UiAutoLayoutStyleData nextData) => data = nextData ?? new UiAutoLayoutStyleData();
    }
}
