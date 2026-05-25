using TMPro;
using UnityEngine;
using UnityEngine.Localization;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Optional/Localized Text")]
    public sealed class GPUILocalizedText : MonoBehaviour
    {
        [SerializeField] private LocalizedString text = new LocalizedString();
        [SerializeField] private TMP_Text target;
        [SerializeField] private bool refreshOnEnable = true;
        [SerializeField] private bool refreshAppearanceAfterTextChange = true;

        public LocalizedString Text
        {
            get => text;
            set
            {
                Unsubscribe();
                text = value ?? new LocalizedString();
                Subscribe();
                if (refreshOnEnable && isActiveAndEnabled)
                    RefreshString();
            }
        }

        public TMP_Text Target
        {
            get => target;
            set => target = value;
        }

        public bool RefreshOnEnable
        {
            get => refreshOnEnable;
            set => refreshOnEnable = value;
        }

        public bool RefreshAppearanceAfterTextChange
        {
            get => refreshAppearanceAfterTextChange;
            set => refreshAppearanceAfterTextChange = value;
        }

        public void RefreshString()
        {
            if (text != null)
                text.RefreshString();
        }

        public void ApplyLocalizedValue(string value)
        {
            TMP_Text resolvedTarget = ResolveTarget();
            if (resolvedTarget == null)
                return;

            resolvedTarget.text = value ?? string.Empty;
            if (refreshAppearanceAfterTextChange && resolvedTarget is IGPUIElement element)
                element.RefreshAppearance(CurrentPalette());
        }

        private void OnEnable()
        {
            ResolveTarget();
            Subscribe();
            if (refreshOnEnable)
                RefreshString();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private TMP_Text ResolveTarget()
        {
            if (target == null)
                target = GetComponent<TMP_Text>();

            return target;
        }

        private void Subscribe()
        {
            if (text == null)
                return;

            text.StringChanged -= ApplyLocalizedValue;
            text.StringChanged += ApplyLocalizedValue;
        }

        private void Unsubscribe()
        {
            if (text != null)
                text.StringChanged -= ApplyLocalizedValue;
        }

        private static GPUIPalette CurrentPalette()
        {
            GPUIManager manager = GPUIManager.Instance;
            return manager != null ? manager.ActivePalette : null;
        }
    }
}
