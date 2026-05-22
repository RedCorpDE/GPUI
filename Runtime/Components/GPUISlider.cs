using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Slider")]
    public sealed class GPUISlider : GPUIComponent, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        [Header("Skin")]
        [SerializeField] private GPUIComponentSkin trackSkin;
        [SerializeField] private GPUIComponentSkin fillSkin;

        [Header("Content")]
        [SerializeField] private Slider slider;
        [SerializeField] private GPUIShapeRect track;
        [SerializeField] private GPUIShapeRect fill;

        [Header("Events")]
        [SerializeField] private UnityEvent<float> onValueChanged = new UnityEvent<float>();

        [Header("State Preview")]
        [SerializeField] private GPUIState previewState = GPUIState.Normal;
        [SerializeField] private bool usePreviewState;

        private bool pointerInside;
        private bool hasFocus;

        public UnityEvent<float> OnValueChanged => onValueChanged;
        public GPUIState CurrentState => usePreviewState ? previewState : ResolveState();

        public float Value
        {
            get => slider != null ? slider.value : 0f;
            set
            {
                if (slider != null)
                    slider.value = value;
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (slider != null)
                slider.onValueChanged.AddListener(HandleValueChanged);
        }

        private void OnDisable()
        {
            if (slider != null)
                slider.onValueChanged.RemoveListener(HandleValueChanged);
        }

        private void Reset()
        {
            slider = GetComponent<Slider>();
        }

        public override void ApplySkin()
        {
            if (slider != null && track != null)
                slider.targetGraphic = track;

            GPUIComponentSkin resolvedTrack = trackSkin != null ? trackSkin : SkinAsset as GPUIComponentSkin;
            GPUIComponentSkin resolvedFill = fillSkin != null ? fillSkin : SkinAsset as GPUIComponentSkin;
            if (track != null && resolvedTrack != null)
                track.ApplyStyle(resolvedTrack.ResolveBackgroundShape(), CurrentState);
            if (fill != null && resolvedFill != null)
                fill.ApplyStyle(resolvedFill.ResolveBackgroundShape(), GPUIState.Selected);
        }

        public override bool ValidateReferences()
        {
            bool valid = true;
            if (slider == null)
            {
                LogMissingReference(nameof(slider));
                valid = false;
            }
            if (track == null)
            {
                LogMissingReference(nameof(track));
                valid = false;
            }
            if (fill == null)
            {
                LogMissingReference(nameof(fill));
                valid = false;
            }
            return valid;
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

        private void HandleValueChanged(float value)
        {
            onValueChanged.Invoke(value);
        }

        private GPUIState ResolveState()
        {
            if (slider != null && !slider.interactable)
                return GPUIState.Disabled;
            if (hasFocus)
                return GPUIState.Focused;
            return pointerInside ? GPUIState.Hover : GPUIState.Normal;
        }
    }
}
