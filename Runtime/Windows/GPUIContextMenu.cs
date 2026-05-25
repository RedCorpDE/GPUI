using System.Collections.Generic;
using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GPUIShapeRect))]
    [AddComponentMenu("GPUI/Windows/Context Menu")]
    public sealed class GPUIContextMenu : GPUIPopover
    {
        [SerializeField] private List<GPUIListItem> items = new List<GPUIListItem>();
        [SerializeField] private int selectedIndex = -1;

        public int SelectedIndex => selectedIndex;
        public IReadOnlyList<GPUIListItem> Items => items;

        public void Register(GPUIListItem item)
        {
            if (item == null || items.Contains(item))
                return;

            items.Add(item);
        }

        public void Unregister(GPUIListItem item)
        {
            if (item == null)
                return;

            int index = items.IndexOf(item);
            if (index < 0)
                return;

            items.RemoveAt(index);
            if (selectedIndex == index)
                selectedIndex = -1;
            else if (selectedIndex > index)
                selectedIndex--;
        }

        public void SelectIndex(int index)
        {
            if (index < 0 || index >= items.Count)
                return;

            selectedIndex = index;
            for (int i = 0; i < items.Count; i++)
                items[i]?.SetSelected(i == selectedIndex);
        }
    }
}
