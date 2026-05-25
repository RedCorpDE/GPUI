using UnityEngine;

namespace RedCorp.GPUI
{
    [AddComponentMenu("GPUI/Controls/Tab")]
    public sealed class GPUTab : GPUIListItem
    {
        [SerializeField] private GPUTabGroup group;

        public GPUTabGroup Group
        {
            get => group;
            set => group = value;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            onClick.AddListener(SelectInGroup);
            group?.Register(this);
        }

        protected override void OnDisable()
        {
            group?.Unregister(this);
            onClick.RemoveListener(SelectInGroup);
            base.OnDisable();
        }

        private void SelectInGroup()
        {
            group?.Select(this);
        }
    }
}
