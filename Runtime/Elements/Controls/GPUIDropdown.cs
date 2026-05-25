using TMPro;
using UnityEngine;

namespace RedCorp.GPUI
{
    [AddComponentMenu("GPUI/Controls/Dropdown")]
    public sealed class GPUIDropdown : TMP_Dropdown, IGPUIElement
    {
        [SerializeField] private GPUISkin skin;
        [SerializeField] private bool usePaletteDefaultSkinWhenUnset = true;
        [SerializeField] private GPUISelectableAppearanceData localAppearance;
        [SerializeField] private GPUIDetailAppearance localCaption;
        [SerializeField] private GPUIDetailAppearance localArrow;
        [SerializeField] private GPUIShapeRect background;
        [SerializeField] private GPUIShapeRect arrow;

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

        public string PaletteDefaultSkinId => GPUIDefaultSkinIds.Dropdown;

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

        public GPUIShapeRect Arrow
        {
            get => arrow;
            set
            {
                arrow = value;
                RefreshAppearance(CurrentPalette());
            }
        }

        public void RefreshAppearance(GPUIPalette palette)
        {
            EnsureTargets();
            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(palette, this);

            GPUIVisualAppearanceData baseAppearance = localAppearance.Normal;
            GPUIDetailAppearance captionAppearance = localCaption;
            GPUIDetailAppearance arrowAppearance = localArrow;

            if (resolution.Skin is GPUIDropdownSkin dropdownSkin)
            {
                baseAppearance = dropdownSkin.States.Normal;
                captionAppearance = dropdownSkin.Caption;
                arrowAppearance = dropdownSkin.Arrow;
            }
            else if (resolution.Skin is GPUISurfaceSkin surfaceSkin)
            {
                baseAppearance = surfaceSkin.Appearance;
                captionAppearance = surfaceSkin.Appearance.Details;
            }

            background?.ApplyAppearance(baseAppearance, palette);
            GPUIElementAppearanceApplier.ApplyText(captionText, captionAppearance, palette);
            if (arrow != null)
                arrow.ApplyAppearance(new GPUIVisualAppearanceData { Background = new GPUIBackgroundAppearance { Fill = arrowAppearance.Icon } }, palette);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            EnsureTargets();
            onValueChanged.AddListener(OnDropdownValueChanged);
            GPUIElementLifecycle.RegisterOrRefresh(this);
        }

        protected override void OnDisable()
        {
            GPUIElementLifecycle.Unregister(this);
            onValueChanged.RemoveListener(OnDropdownValueChanged);
            base.OnDisable();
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

        private void OnDropdownValueChanged(int value)
        {
            GPUIElementExtensions.DispatchValueChanged(this, value);
        }

        private static GPUIPalette CurrentPalette()
        {
            GPUIManager manager = GPUIManager.Instance;
            return manager != null ? manager.ActivePalette : null;
        }
    }
}
