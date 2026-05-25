using UnityEngine;
using UnityEngine.Events;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Tabs")]
    public sealed class GPUTabs : MonoBehaviour
    {
        [SerializeField] private GPUTab[] tabs;
        [SerializeField] private int selectedIndex;
        [SerializeField] private UnityEvent<int> onTabChanged = new UnityEvent<int>();

        public int SelectedIndex => selectedIndex;
        public UnityEvent<int> OnTabChanged => onTabChanged;

        private void OnEnable()
        {
            Apply();
        }

        public void Select(int index)
        {
            if (tabs == null || index < 0 || index >= tabs.Length)
                return;

            selectedIndex = index;
            Apply();
            onTabChanged.Invoke(selectedIndex);
        }

        public void Select(GPUTab tab)
        {
            if (tabs == null || tab == null)
                return;

            for (int i = 0; i < tabs.Length; i++)
            {
                if (tabs[i] == tab)
                {
                    Select(i);
                    return;
                }
            }
        }

        private void Apply()
        {
            if (tabs == null)
                return;

            for (int i = 0; i < tabs.Length; i++)
            {
                if (tabs[i] != null)
                    tabs[i].SetSelected(i == selectedIndex);
            }
        }
    }
}
