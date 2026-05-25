using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Layout/Layout Item")]
    public sealed class GPUILayoutItem : MonoBehaviour
    {
        [SerializeField] private Vector2 preferredSize = new Vector2(100f, 40f);
        [SerializeField] private Vector2 minimumSize;
        [SerializeField] private bool ignoreLayout;

        public Vector2 PreferredSize
        {
            get => preferredSize;
            set => preferredSize = value;
        }

        public Vector2 MinimumSize
        {
            get => minimumSize;
            set => minimumSize = value;
        }

        public bool IgnoreLayout
        {
            get => ignoreLayout;
            set => ignoreLayout = value;
        }
    }
}
