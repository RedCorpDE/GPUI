using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    [AddComponentMenu("GPUI/Layout/Layout Element")]
    public sealed class GPUILayoutElement : LayoutElement
    {
        [SerializeField] private int order;
        [SerializeField] private GPUICrossAlignment alignSelf = GPUICrossAlignment.Auto;

        public int Order
        {
            get => order;
            set
            {
                if (order == value)
                    return;
                order = value;
                SetDirty();
            }
        }

        public GPUICrossAlignment AlignSelf
        {
            get => alignSelf;
            set
            {
                if (alignSelf == value)
                    return;
                alignSelf = value;
                SetDirty();
            }
        }

        protected override void OnValidate()
        {
            base.OnValidate();
            SetDirty();
        }
    }
}
