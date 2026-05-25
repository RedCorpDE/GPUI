using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    [CreateAssetMenu(menuName = "GPUI/Layout/Layout Preset", fileName = "GPUILayoutPreset")]
    public sealed class GPUILayoutPreset : ScriptableObject
    {
        public GPUIFlexDirection direction = GPUIFlexDirection.Row;
        public GPUIFlexWrap wrap = GPUIFlexWrap.NoWrap;
        public float mainGap = 8f;
        public float crossGap = 8f;
        public RectOffset padding = new RectOffset();
        public GPUIMainAlignment mainAlignment = GPUIMainAlignment.Start;
        public GPUICrossAlignment crossAlignment = GPUICrossAlignment.Center;
        public GPUICrossAlignment lineAlignment = GPUICrossAlignment.Start;
        public GPUIChildSizeMode childWidthMode = GPUIChildSizeMode.Control;
        public GPUIChildSizeMode childHeightMode = GPUIChildSizeMode.Control;
        public bool reverseOrder;
    }
}
