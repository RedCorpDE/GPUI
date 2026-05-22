using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Toggle")]
    public sealed class GPUToggle : GPUISelectable, IPointerClickHandler, ISubmitHandler
    {
        [Header("Skin")]
        [FormerlySerializedAs("skin")]
        [SerializeField, HideInInspector] private GPUIButtonSkin buttonSkin;

        [Header("Content")]
        [SerializeField] private GPUIShapeRect background;
        [SerializeField] private Graphic checkmark;
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private string text = "Toggle";

        [Header("Group")]
        [SerializeField] private GPUToggleGroup group;
        [SerializeField] private bool isOn;

        [Header("Events")]
        [SerializeField] private ToggleEvent onValueChanged = new ToggleEvent();

        public bool IsOn => isOn;
        public ToggleEvent OnValueChanged => onValueChanged;

        protected override void Reset()
        {
            base.Reset();
            background = GetComponent<GPUIShapeRect>();
            label = GetComponentInChildren<TextMeshProUGUI>();
            targetGraphic = background != null ? background : GetComponent<Graphic>();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (group != null)
                group.Register(this);
        }

        protected override void OnDisable()
        {
            if (group != null)
                group.Unregister(this);
            base.OnDisable();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
                Toggle();
        }

        public void OnSubmit(BaseEventData eventData)
        {
            Toggle();
        }

        public void Toggle()
        {
            SetIsOn(!isOn, true);
        }

        public void SetIsOn(bool value, bool sendCallback)
        {
            if (isOn == value)
                return;

            if (!value && group != null && !group.CanSwitchOff(this))
                return;

            isOn = value;
            if (isOn && group != null)
                group.NotifyOn(this);

            ApplyState(CurrentState);
            if (sendCallback)
                onValueChanged.Invoke(isOn);
        }

        public override void ApplySkin()
        {
            MigrateLegacySkin();
            GPUIComponentSkin resolved = SkinAsset as GPUIComponentSkin;
            if (label != null)
                label.text = text;
            if (background != null && resolved != null)
            {
                background.ApplyStyle(resolved.ResolveBackgroundShape(), CurrentState);
                targetGraphic = background;
            }
            ApplyState(CurrentState);
        }

        public override void ApplyPalette(ScriptableObject palette)
        {
            MigrateLegacySkin();
            if (SkinAsset == null && palette is GPUISkinPalette gpuiPalette && gpuiPalette.defaultButton != null)
                SkinAsset = gpuiPalette.defaultButton;
            ApplySkin();
        }

        protected override void ApplyState(GPUIState state)
        {
            MigrateLegacySkin();
            GPUIComponentSkin resolved = SkinAsset as GPUIComponentSkin;
            GPUIButtonSkin buttonResolved = resolved as GPUIButtonSkin;
            GPUIState visualState = isOn && state == GPUIState.Normal ? GPUIState.Selected : state;

            if (resolved != null)
            {
                if (background != null)
                    background.ApplyStyle(resolved.ResolveBackgroundShape(), visualState);
                if (label != null)
                    label.color = buttonResolved != null ? buttonResolved.GetTextColor(visualState) : resolved.GetContentColor(visualState);
            }

            if (checkmark != null)
                checkmark.enabled = isOn;
        }

        private void MigrateLegacySkin()
        {
            if (SkinAsset == null && buttonSkin != null)
                SkinAsset = buttonSkin;
        }

        [System.Serializable]
        public sealed class ToggleEvent : UnityEvent<bool>
        {
        }
    }
}
