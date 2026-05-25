using UnityEngine;

namespace RedCorp.GPUI
{
    [AddComponentMenu("GPUI/Controls/List Item")]
    public class GPUIListItem : GPUIButton
    {
        [SerializeField] private bool selected;

        public bool IsSelected => selected;

        public void SetSelected(bool value)
        {
            if (selected == value)
                return;

            selected = value;
            ApplyVisualState(selected ? GPUISelectableVisualState.Selected : GPUISelectableVisualState.Normal, CurrentPalette());
        }

        public override void RefreshAppearance(GPUIPalette palette)
        {
            base.RefreshAppearance(palette);
            if (selected)
                ApplyVisualState(GPUISelectableVisualState.Selected, palette);
        }

        private static GPUIPalette CurrentPalette()
        {
            GPUIManager manager = GPUIManager.Instance;
            return manager != null ? manager.ActivePalette : null;
        }
    }
}
