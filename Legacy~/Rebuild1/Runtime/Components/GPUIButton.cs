using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Button")]
    public class GPUIButton : GPUISelectable, IPointerClickHandler, ISubmitHandler
    {

        [Header("Content")]
        [SerializeField] private GPUIShapeRect background;
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private Graphic icon;
        [SerializeField] private string text = "Button";

        [Header("Events")]
        [SerializeField] private UnityEvent onClick = new UnityEvent();

        public UnityEvent OnClick => onClick;

        public string Text
        {
            get => text;
            set
            {
                text = value;
                if (label != null)
                    label.text = value;
            }
        }

        protected override void Reset()
        {
            base.Reset();
            targetGraphic = GetComponent<Graphic>();
            background = GetComponent<GPUIShapeRect>();
            label = GetComponentInChildren<TextMeshProUGUI>();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;
            Press();
        }

        public void OnSubmit(BaseEventData eventData)
        {
            Press();
        }

        public void Press()
        {
            if (!IsActive() || !IsInteractable())
                return;

            onClick.Invoke();
        }

        public override void ApplySkin()
        {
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
            if (SkinAsset == null && palette is GPUISkinPalette gpuiPalette && gpuiPalette.defaultButton != null)
                SkinAsset = gpuiPalette.defaultButton;
            else
                ApplySkin();
        }

        protected override void ApplyState(GPUIState state)
        {
            GPUIComponentSkin resolved = SkinAsset as GPUIComponentSkin;
            if (resolved == null)
                return;

            GPUIButtonSkin buttonSkin = resolved as GPUIButtonSkin;
            if (background != null)
                background.ApplyStyle(resolved.ResolveBackgroundShape(), state);
            if (label != null)
                label.color = buttonSkin != null ? buttonSkin.GetTextColor(state) : resolved.GetContentColor(state);
            if (icon != null)
                icon.color = resolved.GetContentColor(state);
        }

    }
}
