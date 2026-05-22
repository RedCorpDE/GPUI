#if GPUI_HAS_LOCALIZATION
using UnityEngine;
using UnityEngine.Localization;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GPUIText))]
    [AddComponentMenu("GPUI/Optional/Localized Text")]
    public sealed class GPUILocalizedText : MonoBehaviour
    {
        [SerializeField] private GPUIText text;
        [SerializeField] private LocalizedString localizedString;
        [SerializeField] private bool refreshOnEnable = true;

        private void Reset()
        {
            text = GetComponent<GPUIText>();
        }

        private void OnEnable()
        {
            localizedString.StringChanged += HandleStringChanged;
            if (refreshOnEnable)
                localizedString.RefreshString();
        }

        private void OnDisable()
        {
            localizedString.StringChanged -= HandleStringChanged;
        }

        private void HandleStringChanged(string value)
        {
            if (text == null)
                text = GetComponent<GPUIText>();
            if (text != null)
                text.Value = value;
        }
    }
}
#endif
