using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    /// <summary>
    /// An authored tab button and its associated content and selected marker.
    /// The containing UiTabs owns selection and panel activation.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    [AddComponentMenu("Red Corp/Modular General Purpose UI Framework/Controls/Tab")]
    public sealed class UiTab : MonoBehaviour
    {
        [SerializeField] private string key;
        [SerializeField] private RectTransform panel;
        [SerializeField] private Graphic selectedIndicator;
        private UiTabs owner;

        public string Key => key;
        public RectTransform Panel => panel;
        public Graphic SelectedIndicator => selectedIndicator;
        public Button Button => GetComponent<Button>();
        public bool IsSelected
        {
            get
            {
                UiTabs tabs = owner != null ? owner : GetComponentInParent<UiTabs>(true);
                return tabs != null && tabs.SelectedTab == this;
            }
        }

        public bool HasValidConfiguration => ValidConfiguration(key, panel, selectedIndicator);

        public bool TryConfigure(string tabKey, RectTransform contentPanel, Graphic indicator)
        {
            tabKey = tabKey?.Trim();
            if (owner != null || !ValidConfiguration(tabKey, contentPanel, indicator))
                return false;

            key = tabKey;
            panel = contentPanel;
            selectedIndicator = indicator;
            return true;
        }

        internal bool CanBind(UiTabs tabs) => owner == null || owner == tabs;

        internal void Bind(UiTabs tabs)
        {
            if (owner == tabs)
                return;
            owner = tabs;
            Button.onClick.AddListener(Select);
        }

        internal void Unbind(UiTabs tabs)
        {
            if (owner != tabs)
                return;
            Button button = Button;
            if (button != null)
                button.onClick.RemoveListener(Select);
            owner = null;
        }

        internal void SetSelectedVisual(bool selected)
        {
            if (selectedIndicator != null)
                selectedIndicator.gameObject.SetActive(selected);
        }

        private void Select()
        {
            if (owner != null)
                owner.TrySelect(this);
        }

        private bool ValidConfiguration(string tabKey, RectTransform contentPanel, Graphic indicator) =>
            !string.IsNullOrWhiteSpace(tabKey) && tabKey == tabKey.Trim() && contentPanel != null && indicator != null &&
            indicator.enabled && !indicator.raycastTarget &&
            indicator.transform != transform && indicator.transform.IsChildOf(transform) &&
            indicator.GetComponentInChildren<Selectable>(true) == null && Button != null;
    }
}
