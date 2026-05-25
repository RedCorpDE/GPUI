using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    [AddComponentMenu("GPUI/Controls/Input Field")]
    public sealed class GPUIInputField : TMP_InputField, IGPUIElement
    {
        [SerializeField] private GPUISkin skin;
        [SerializeField] private bool usePaletteDefaultSkinWhenUnset = true;
        [SerializeField] private GPUISelectableAppearanceData localAppearance;
        [SerializeField] private GPUIDetailAppearance localValueText;
        [SerializeField] private GPUIDetailAppearance localPlaceholder;
        [SerializeField] private GPUIShapeRect background;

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

        public string PaletteDefaultSkinId => GPUIDefaultSkinIds.Input;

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

        public void RefreshAppearance(GPUIPalette palette)
        {
            EnsureTargets();
            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(palette, this);

            GPUIVisualAppearanceData baseAppearance = localAppearance.Normal;
            GPUIDetailAppearance valueAppearance = localValueText;
            GPUIDetailAppearance placeholderAppearance = localPlaceholder;

            if (resolution.Skin is GPUIInputSkin inputSkin)
            {
                baseAppearance = inputSkin.States.Normal;
                valueAppearance = inputSkin.ValueText;
                placeholderAppearance = inputSkin.Placeholder;
            }
            else if (resolution.Skin is GPUISurfaceSkin surfaceSkin)
            {
                baseAppearance = surfaceSkin.Appearance;
                valueAppearance = surfaceSkin.Appearance.Details;
            }

            background?.ApplyAppearance(baseAppearance, palette);
            GPUIElementAppearanceApplier.ApplyText(textComponent, valueAppearance, palette);
            GPUIElementAppearanceApplier.ApplyText(placeholder as TMP_Text, placeholderAppearance, palette);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            EnsureTargets();
            onValueChanged.AddListener(OnInputValueChanged);
            GPUIElementLifecycle.RegisterOrRefresh(this);
        }

        protected override void OnDisable()
        {
            GPUIElementLifecycle.Unregister(this);
            onValueChanged.RemoveListener(OnInputValueChanged);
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

        private void OnInputValueChanged(string value)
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
