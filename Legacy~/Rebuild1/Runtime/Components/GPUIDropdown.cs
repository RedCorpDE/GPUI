using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Dropdown")]
    public sealed class GPUIDropdown : GPUIComponent, ISelectHandler, IDeselectHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("Skin")]
        [FormerlySerializedAs("skin")]
        [SerializeField, HideInInspector] private GPUIInputSkin inputSkin;

        [Header("Content")]
        [SerializeField] private TMP_Dropdown dropdown;
        [SerializeField] private GPUIShapeRect background;
        [SerializeField] private TextMeshProUGUI caption;

        [Header("State Preview")]
        [SerializeField] private GPUIState previewState = GPUIState.Normal;
        [SerializeField] private bool usePreviewState;

        private bool pointerInside;
        private bool hasFocus;
        private bool isError;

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

        private void Reset()
        {
            dropdown = GetComponent<TMP_Dropdown>();
            background = GetComponent<GPUIShapeRect>();
            if (dropdown != null)
                caption = dropdown.captionText as TextMeshProUGUI;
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
            GPUITextSkin textSkin = inputResolved != null ? inputResolved.ResolveTextSkin() : null;
            if (caption != null && textSkin != null)
            {
                caption.color = textSkin.color;
                caption.fontSize = textSkin.size;
                caption.fontStyle = textSkin.style;
            }
            else if (caption != null)
            {
                caption.color = resolved.GetContentColor(CurrentState);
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

        public void OnPointerEnter(PointerEventData eventData)
        {
            pointerInside = true;
            ApplySkin();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            pointerInside = false;
            ApplySkin();
        }

        private GPUIState ResolveState()
        {
            if (dropdown != null && !dropdown.interactable)
                return GPUIState.Disabled;
            if (isError)
                return GPUIState.Error;
            if (hasFocus)
                return GPUIState.Focused;
            return pointerInside ? GPUIState.Hover : GPUIState.Normal;
        }

        private void MigrateLegacySkin()
        {
            if (SkinAsset == null && inputSkin != null)
                SkinAsset = inputSkin;
        }
    }
}
