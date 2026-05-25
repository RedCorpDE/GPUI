using System.Collections.Generic;
using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Controls/Tab Group")]
    public sealed class GPUTabGroup : MonoBehaviour
    {
        [SerializeField] private List<GPUTab> tabs = new List<GPUTab>();
        [SerializeField] private int selectedIndex = -1;

        public int SelectedIndex => selectedIndex;
        public IReadOnlyList<GPUTab> Tabs => tabs;

        public void Register(GPUTab tab)
        {
            if (tab == null || tabs.Contains(tab))
                return;

            tabs.Add(tab);
            if (selectedIndex < 0)
                Select(tab);
            else
                tab.SetSelected(tabs.IndexOf(tab) == selectedIndex);
        }

        public void Unregister(GPUTab tab)
        {
            if (tab == null)
                return;

            int index = tabs.IndexOf(tab);
            if (index < 0)
                return;

            tabs.RemoveAt(index);
            if (selectedIndex == index)
                selectedIndex = -1;
            else if (selectedIndex > index)
                selectedIndex--;
        }

        public void Select(GPUTab tab)
        {
            int index = tabs.IndexOf(tab);
            if (index >= 0)
                SelectIndex(index);
        }

        public void SelectIndex(int index)
        {
            if (index < 0 || index >= tabs.Count)
                return;

            selectedIndex = index;
            for (int i = 0; i < tabs.Count; i++)
                tabs[i]?.SetSelected(i == selectedIndex);
        }
    }
}
