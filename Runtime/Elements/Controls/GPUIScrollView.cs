using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    [AddComponentMenu("GPUI/Controls/Scroll View")]
    public sealed class GPUIScrollView : ScrollRect, IGPUIElement
    {
        [SerializeField] private GPUISkin skin;
        [SerializeField] private bool usePaletteDefaultSkinWhenUnset = true;
        [SerializeField] private GPUIVisualAppearanceData localAppearance;
        [SerializeField] private GPUIVisualAppearanceData localViewportAppearance;
        [SerializeField] private GPUIVisualAppearanceData localScrollbarAppearance;
        [SerializeField] private GPUIShapeRect background;
        [SerializeField] private GPUIShapeRect viewportShape;
        [SerializeField] private GPUIShapeRect verticalScrollbarShape;
        [SerializeField] private GPUIShapeRect horizontalScrollbarShape;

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

        public string PaletteDefaultSkinId => GPUIDefaultSkinIds.ScrollView;

        public GPUIShapeRect Background
        {
            get => background;
            set
            {
                background = value;
                RefreshAppearance(CurrentPalette());
            }
        }

        public GPUIShapeRect ViewportShape
        {
            get => viewportShape;
            set
            {
                viewportShape = value;
                RefreshAppearance(CurrentPalette());
            }
        }

        public void RefreshAppearance(GPUIPalette palette)
        {
            EnsureTargets();
            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(palette, this);

            GPUIVisualAppearanceData backgroundAppearance = localAppearance;
            GPUIVisualAppearanceData viewportAppearance = localViewportAppearance;
            GPUIVisualAppearanceData scrollbarAppearance = localScrollbarAppearance;

            if (resolution.Skin is GPUIScrollViewSkin scrollViewSkin)
            {
                backgroundAppearance = scrollViewSkin.Appearance;
                viewportAppearance = scrollViewSkin.Viewport;
                scrollbarAppearance = scrollViewSkin.Scrollbar;
            }
            else if (resolution.Skin is GPUISurfaceSkin surfaceSkin)
            {
                backgroundAppearance = surfaceSkin.Appearance;
            }

            background?.ApplyAppearance(backgroundAppearance, palette);
            viewportShape?.ApplyAppearance(viewportAppearance, palette);
            verticalScrollbarShape?.ApplyAppearance(scrollbarAppearance, palette);
            horizontalScrollbarShape?.ApplyAppearance(scrollbarAppearance, palette);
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
                background = GetComponent<GPUIShapeRect>();

            if (viewportShape == null && viewport != null)
                viewportShape = viewport.GetComponent<GPUIShapeRect>();

            if (verticalScrollbarShape == null && verticalScrollbar != null)
                verticalScrollbarShape = verticalScrollbar.GetComponent<GPUIShapeRect>();

            if (horizontalScrollbarShape == null && horizontalScrollbar != null)
                horizontalScrollbarShape = horizontalScrollbar.GetComponent<GPUIShapeRect>();
        }

        private static GPUIPalette CurrentPalette()
        {
            GPUIManager manager = GPUIManager.Instance;
            return manager != null ? manager.ActivePalette : null;
        }
    }
}
