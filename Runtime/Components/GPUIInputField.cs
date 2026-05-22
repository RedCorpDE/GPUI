using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Input Field")]
    public sealed class GPUIInputField : GPUIComponent, ISelectHandler, IDeselectHandler
    {
        [Header("Skin")]
        [FormerlySerializedAs("skin")]
        [SerializeField, HideInInspector] private GPUIInputSkin inputSkin;

        [Header("Content")]
        [SerializeField] private TMP_InputField inputField;
        [SerializeField] private GPUIShapeRect background;
        [SerializeField] private TextMeshProUGUI text;
        [SerializeField] private TextMeshProUGUI placeholder;

        [Header("State Preview")]
        [SerializeField] private GPUIState previewState = GPUIState.Normal;
        [SerializeField] private bool usePreviewState;

        private bool hasFocus;
        private bool isError;
        private bool isLoading;

        public GPUIState CurrentState => usePreviewState ? previewState : ResolveState();

        public bool UsePreviewState
        {
            get => usePreviewState;
            set
            {
                usePreviewState = value;
                ApplySkin();
            }
        }

        public GPUIState PreviewState
        {
            get => previewState;
            set
            {
                previewState = value;
                ApplySkin();
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (inputField != null)
            {
                inputField.onSelect.AddListener(HandleSelected);
                inputField.onDeselect.AddListener(HandleDeselected);
            }
        }

        private void OnDisable()
        {
            if (inputField != null)
            {
                inputField.onSelect.RemoveListener(HandleSelected);
                inputField.onDeselect.RemoveListener(HandleDeselected);
            }
        }

        private void Reset()
        {
            inputField = GetComponent<TMP_InputField>();
            background = GetComponent<GPUIShapeRect>();
            if (inputField != null)
            {
                text = inputField.textComponent as TextMeshProUGUI;
                placeholder = inputField.placeholder as TextMeshProUGUI;
            }
        }

        public override void ApplySkin()
        {
            MigrateLegacySkin();
            GPUIComponentSkin resolved = SkinAsset as GPUIComponentSkin;
            if (resolved == null)
                return;

            if (background != null)
                background.ApplyStyle(resolved.ResolveBackgroundShape(), CurrentState);

            GPUIInputSkin inputResolved = resolved as GPUIInputSkin;
            if (inputResolved != null)
            {
                GPUITextSkin textSkin = inputResolved.ResolveTextSkin();
                ApplyTextSkin(text, textSkin, false, inputResolved.GetPlaceholderColor());
                ApplyTextSkin(placeholder, textSkin, true, inputResolved.GetPlaceholderColor());
            }
            else
            {
                if (text != null)
                    text.color = resolved.GetContentColor(CurrentState);
                if (placeholder != null)
                    placeholder.color = resolved.GetContentColor(GPUIState.Disabled);
            }
        }

        public override void ApplyPalette(ScriptableObject palette)
        {
            MigrateLegacySkin();
            if (SkinAsset == null && palette is GPUISkinPalette gpuiPalette && gpuiPalette.defaultInput != null)
                SkinAsset = gpuiPalette.defaultInput;
            ApplySkin();
        }

        public void SetError(bool value)
        {
            isError = value;
            ApplySkin();
        }

        public void SetLoading(bool value)
        {
            isLoading = value;
            ApplySkin();
        }

        public void OnSelect(BaseEventData eventData)
        {
            hasFocus = true;
            ApplySkin();
        }

        public void OnDeselect(BaseEventData eventData)
        {
            hasFocus = false;
            ApplySkin();
        }

        private void HandleSelected(string _)
        {
            hasFocus = true;
            ApplySkin();
        }

        private void HandleDeselected(string _)
        {
            hasFocus = false;
            ApplySkin();
        }

        private GPUIState ResolveState()
        {
            if (inputField != null && !inputField.interactable)
                return GPUIState.Disabled;
            if (isError)
                return GPUIState.Error;
            if (isLoading)
                return GPUIState.Loading;
            return hasFocus ? GPUIState.Focused : GPUIState.Normal;
        }

        private static void ApplyTextSkin(TextMeshProUGUI target, GPUITextSkin textSkin, bool isPlaceholder, Color placeholderColor)
        {
            if (target == null || textSkin == null)
                return;

            target.color = isPlaceholder ? placeholderColor : textSkin.color;
            target.fontSize = textSkin.size;
            target.fontStyle = textSkin.style;
            target.alignment = textSkin.alignment;
            if (textSkin.fontOverride != null)
                target.font = textSkin.fontOverride;
            else if (textSkin.typography != null && textSkin.typography.defaultFont != null)
                target.font = textSkin.typography.defaultFont;
        }

        private void MigrateLegacySkin()
        {
            if (SkinAsset == null && inputSkin != null)
                SkinAsset = inputSkin;
        }
    }
}
