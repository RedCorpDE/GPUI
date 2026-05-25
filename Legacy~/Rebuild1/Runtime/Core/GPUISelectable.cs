using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    public abstract class GPUISelectable : Selectable, IGPUIThemeable
    {
        [Header("Skin")]
        [FormerlySerializedAs("skin")]
        [SerializeField] private ScriptableObject skinAsset;
        [SerializeField] private bool applySkinOnEnable = true;

        [Header("State Preview")]
        [SerializeField] private GPUIState previewState = GPUIState.Normal;
        [SerializeField] private bool usePreviewState;

        private bool pointerInside;
        private bool pointerDown;
        private bool selected;
        private GPUIState currentState = GPUIState.Normal;

        public ScriptableObject SkinAsset
        {
            get => skinAsset;
            set
            {
                if (skinAsset == value)
                    return;

                skinAsset = value;
                ApplySkin();
            }
        }

        public GPUIState CurrentState => usePreviewState ? previewState : currentState;

        public bool UsePreviewState
        {
            get => usePreviewState;
            set
            {
                usePreviewState = value;
                RefreshState();
            }
        }

        public GPUIState PreviewState
        {
            get => previewState;
            set
            {
                previewState = value;
                RefreshState();
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (applySkinOnEnable)
                ApplySkin();
            RefreshState();
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            if (!Application.isPlaying)
                ApplySkin();
        }
#endif

        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);
            pointerInside = true;
            RefreshState();
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            pointerInside = false;
            pointerDown = false;
            RefreshState();
        }

        public override void OnPointerDown(PointerEventData eventData)
        {
            base.OnPointerDown(eventData);
            pointerDown = true;
            RefreshState();
        }

        public override void OnPointerUp(PointerEventData eventData)
        {
            base.OnPointerUp(eventData);
            pointerDown = false;
            RefreshState();
        }

        public override void OnSelect(BaseEventData eventData)
        {
            base.OnSelect(eventData);
            selected = true;
            RefreshState();
        }

        public override void OnDeselect(BaseEventData eventData)
        {
            base.OnDeselect(eventData);
            selected = false;
            RefreshState();
        }

        protected void RefreshState()
        {
            GPUIState next = ResolveState();
            if (next == currentState && !usePreviewState)
                return;

            currentState = next;
            ApplyState(CurrentState);
        }

        protected virtual GPUIState ResolveState()
        {
            if (!IsInteractable())
                return GPUIState.Disabled;
            if (pointerDown)
                return GPUIState.Pressed;
            if (selected)
                return GPUIState.Focused;
            if (pointerInside)
                return GPUIState.Hover;
            return GPUIState.Normal;
        }

        public abstract void ApplySkin();

        public virtual void ApplyPalette(ScriptableObject palette)
        {
        }

        protected abstract void ApplyState(GPUIState state);
    }
}
