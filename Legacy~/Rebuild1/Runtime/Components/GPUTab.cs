using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Tab")]
    public sealed class GPUTab : MonoBehaviour
    {
        [SerializeField] private GPUIButton button;
        [SerializeField] private GameObject panel;
        [SerializeField] private GPUTabs tabs;

        private void Reset()
        {
            button = GetComponent<GPUIButton>();
            tabs = GetComponentInParent<GPUTabs>();
        }

        private void OnEnable()
        {
            if (button != null)
                button.OnClick.AddListener(Select);
        }

        private void OnDisable()
        {
            if (button != null)
                button.OnClick.RemoveListener(Select);
        }

        public void Select()
        {
            if (tabs != null)
                tabs.Select(this);
        }

        public void SetSelected(bool selected)
        {
            if (panel != null)
                panel.SetActive(selected);
            if (button != null)
            {
                button.UsePreviewState = selected;
                button.PreviewState = selected ? GPUIState.Selected : GPUIState.Normal;
                button.ApplySkin();
            }
        }
    }
}
