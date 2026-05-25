using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    [AddComponentMenu("GPUI/Controls/Button")]
    public class GPUIButton : Button, IGPUIElement
    {
        [SerializeField] private GPUISkin skin;
        [SerializeField] private bool usePaletteDefaultSkinWhenUnset = true;
        [SerializeField] private GPUISelectableAppearanceData localAppearance;
        [SerializeField] private GPUIShapeRect background;
        [SerializeField] private TMP_Text label;

        private GPUIElementSkinResolution currentResolution;
        private GPUIPalette currentPalette;

        public GPUISkin Skin
        {
            get => skin;
            set
            {
                skin = value;
                RefreshAppearance(CurrentPalette());
            }
        }

        public bool UsePaletteDefaultSkinWhenUnset
        {
            get => usePaletteDefaultSkinWhenUnset;
            set
            {
                usePaletteDefaultSkinWhenUnset = value;
                RefreshAppearance(CurrentPalette());
            }
        }

        public string PaletteDefaultSkinId => GPUIDefaultSkinIds.Button;

        public GPUIShapeRect Background
        {
            get => background;
            set
            {
                background = value;
                if (background != null)
                    targetGraphic = background;
                RefreshAppearance(CurrentPalette());
            }
        }

        public TMP_Text Label
        {
            get => label;
            set
            {
                label = value;
                RefreshAppearance(CurrentPalette());
            }
        }

        public GPUISelectableAppearanceData LocalAppearance => localAppearance;

        public virtual void RefreshAppearance(GPUIPalette palette)
        {
            EnsureTargets();
            currentPalette = palette;
            currentResolution = GPUIElementResolver.ResolveSkin(palette, this);
            ApplyVisualState(IsInteractable() ? GPUISelectableVisualState.Normal : GPUISelectableVisualState.Disabled, palette);
        }

        public virtual void ApplyVisualState(GPUISelectableVisualState visualState, GPUIPalette palette)
        {
            currentPalette = palette;
            GPUISelectableAppearanceData states = ResolveStates();
            GPUIVisualAppearanceData appearance = StateAppearance(states, visualState);

            if (background != null)
                background.ApplyAppearance(appearance, palette);

            if (label != null)
                GPUIElementAppearanceApplier.ApplyText(label, appearance.Details, palette);

            GPUIElementExtensions.DispatchStateChanged(this, visualState);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            EnsureTargets();
            GPUIElementLifecycle.RegisterOrRefresh(this);
        }

        protected override void OnDisable()
        {
            GPUIElementLifecycle.Unregister(this);
            base.OnDisable();
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);
            ApplyVisualState(ConvertState(state), currentPalette);
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);
            GPUIElementExtensions.DispatchPointerEntered(this);
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            GPUIElementExtensions.DispatchPointerExited(this);
        }

        public override void OnSubmit(BaseEventData eventData)
        {
            base.OnSubmit(eventData);
            GPUIElementExtensions.DispatchSubmitted(this);
        }

        public override void OnPointerClick(PointerEventData eventData)
        {
            base.OnPointerClick(eventData);
            GPUIElementExtensions.DispatchClicked(this);
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            EnsureTargets();
            if (isActiveAndEnabled)
                RefreshAppearance(CurrentPalette());
        }
#endif

        private void EnsureTargets()
        {
            if (background == null)
                background = targetGraphic as GPUIShapeRect;

            if (background == null)
                background = GetComponent<GPUIShapeRect>();

            if (background != null && targetGraphic == null)
                targetGraphic = background;
        }

        private GPUISelectableAppearanceData ResolveStates()
        {
            if (currentResolution.Skin is GPUISelectableSkin selectableSkin)
                return selectableSkin.States;

            if (currentResolution.Skin is GPUISurfaceSkin surfaceSkin)
            {
                GPUISelectableAppearanceData states = localAppearance;
                states.Normal = surfaceSkin.Appearance;
                return states;
            }

            return localAppearance;
        }

        private static GPUIVisualAppearanceData StateAppearance(GPUISelectableAppearanceData states, GPUISelectableVisualState state)
        {
            switch (state)
            {
                case GPUISelectableVisualState.Highlighted:
                    return states.Highlighted;
                case GPUISelectableVisualState.Pressed:
                    return states.Pressed;
                case GPUISelectableVisualState.Selected:
                    return states.Selected;
                case GPUISelectableVisualState.Disabled:
                    return states.Disabled;
                default:
                    return states.Normal;
            }
        }

        private static GPUISelectableVisualState ConvertState(SelectionState state)
        {
            switch (state)
            {
                case SelectionState.Highlighted:
                    return GPUISelectableVisualState.Highlighted;
                case SelectionState.Pressed:
                    return GPUISelectableVisualState.Pressed;
                case SelectionState.Selected:
                    return GPUISelectableVisualState.Selected;
                case SelectionState.Disabled:
                    return GPUISelectableVisualState.Disabled;
                default:
                    return GPUISelectableVisualState.Normal;
            }
        }

        private static GPUIPalette CurrentPalette()
        {
            GPUIManager manager = GPUIManager.Instance;
            return manager != null ? manager.ActivePalette : null;
        }
    }
}
