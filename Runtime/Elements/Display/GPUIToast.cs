using TMPro;
using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GPUIShapeRect))]
    [AddComponentMenu("GPUI/Feedback/Toast")]
    public sealed class GPUIToast : MonoBehaviour, IGPUIElement
    {
        [SerializeField] private GPUISkin skin;
        [SerializeField] private bool usePaletteDefaultSkinWhenUnset = true;
        [SerializeField] private GPUIVisualAppearanceData localAppearance;
        [SerializeField] private GPUIShapeRect background;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text message;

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

        public string PaletteDefaultSkinId => GPUIDefaultSkinIds.Toast;

        public TMP_Text Title
        {
            get => title;
            set
            {
                title = value;
                RefreshAppearance(CurrentPalette());
            }
        }

        public TMP_Text Message
        {
            get => message;
            set
            {
                message = value;
                RefreshAppearance(CurrentPalette());
            }
        }

        public void RefreshAppearance(GPUIPalette palette)
        {
            EnsureTargets();
            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(palette, this);
            GPUIVisualAppearanceData appearance = localAppearance;
            if (resolution.Skin is GPUISurfaceSkin surfaceSkin)
                appearance = surfaceSkin.Appearance;

            background?.ApplyAppearance(appearance, palette);
            GPUIElementAppearanceApplier.ApplyText(title, appearance.Details, palette);
            GPUIElementAppearanceApplier.ApplyText(message, appearance.Details, palette);
        }

        private void OnEnable()
        {
            EnsureTargets();
            GPUIElementLifecycle.RegisterOrRefresh(this);
        }

        private void OnDisable()
        {
            GPUIElementLifecycle.Unregister(this);
        }

        private void EnsureTargets()
        {
            if (background == null)
                background = GetComponent<GPUIShapeRect>();
        }

        private static GPUIPalette CurrentPalette()
        {
            GPUIManager manager = GPUIManager.Instance;
            return manager != null ? manager.ActivePalette : null;
        }
    }
}
