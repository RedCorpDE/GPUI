using RedCorp.GPUI;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    public static class GPUISkinPresetLibrary
    {
        public static void ApplyStarterPreset(GPUISkin skin)
        {
            switch (skin)
            {
                case GPUITextSkin textSkin:
                    textSkin.Details = Detail(GPUIColorToken.TextPrimary, GPUITypographyToken.Body);
                    break;
                case GPUIImageSkin imageSkin:
                    imageSkin.Image = Background(GPUIColorToken.SurfaceRaised);
                    break;
                case GPUIIconSkin iconSkin:
                    iconSkin.Details = Detail(GPUIColorToken.IconPrimary, GPUITypographyToken.Body);
                    break;
                case GPUISelectableSkin selectableSkin:
                    ApplySelectablePreset(selectableSkin);
                    break;
                case GPUIScrollViewSkin scrollViewSkin:
                    scrollViewSkin.Appearance = Visual(GPUIColorToken.SurfaceBase);
                    scrollViewSkin.Viewport = Visual(GPUIColorToken.CanvasBackground);
                    scrollViewSkin.Scrollbar = Visual(GPUIColorToken.SurfaceRaised, GPUIColorToken.TextMuted, GPUIColorToken.BorderSubtle, GPUIShadowToken.None, GPUIFloatToken.RadiusSmall);
                    scrollViewSkin.Handle = Visual(GPUIColorToken.Secondary, GPUIColorToken.PrimaryContrast, GPUIColorToken.Secondary, GPUIShadowToken.None, GPUIFloatToken.RadiusSmall);
                    break;
                case GPUIWindowSkin windowSkin:
                    windowSkin.Appearance = Visual(GPUIColorToken.SurfaceRaised, GPUIColorToken.TextPrimary, GPUIColorToken.BorderStrong, GPUIShadowToken.Modal, GPUIFloatToken.RadiusLarge);
                    windowSkin.Title = Detail(GPUIColorToken.TextPrimary, GPUITypographyToken.HeadingMedium);
                    windowSkin.Content = Visual(GPUIColorToken.SurfaceBase);
                    windowSkin.ModalScrim = Visual(GPUIColorToken.ModalScrim);
                    break;
                case GPUIProgressSkin progressSkin:
                    progressSkin.Appearance = Visual(GPUIColorToken.SurfaceBase, GPUIColorToken.TextPrimary, GPUIColorToken.BorderSubtle, GPUIShadowToken.None, GPUIFloatToken.RadiusPill);
                    progressSkin.Track = Visual(GPUIColorToken.SurfaceBase, GPUIColorToken.TextPrimary, GPUIColorToken.BorderSubtle, GPUIShadowToken.None, GPUIFloatToken.RadiusPill);
                    progressSkin.Fill = Visual(GPUIColorToken.Primary, GPUIColorToken.PrimaryContrast, GPUIColorToken.Primary, GPUIShadowToken.None, GPUIFloatToken.RadiusPill);
                    break;
                case GPUIBadgeSkin badgeSkin:
                    badgeSkin.Appearance = Visual(GPUIColorToken.Accent, GPUIColorToken.PrimaryContrast, GPUIColorToken.Accent, GPUIShadowToken.None, GPUIFloatToken.RadiusPill);
                    break;
                case GPUIToastSkin toastSkin:
                    toastSkin.Appearance = Visual(GPUIColorToken.SurfaceOverlay, GPUIColorToken.TextPrimary, GPUIColorToken.BorderSubtle, GPUIShadowToken.Toast, GPUIFloatToken.RadiusMedium);
                    break;
                case GPUITooltipSkin tooltipSkin:
                    tooltipSkin.Appearance = Visual(GPUIColorToken.SurfaceOverlay, GPUIColorToken.TextPrimary, GPUIColorToken.BorderSubtle, GPUIShadowToken.Overlay, GPUIFloatToken.RadiusSmall);
                    break;
                case GPUISurfaceSkin surfaceSkin:
                    surfaceSkin.Appearance = Visual(GPUIColorToken.SurfaceBase);
                    break;
            }
        }

        private static void ApplySelectablePreset(GPUISelectableSkin skin)
        {
            skin.States = new GPUISelectableAppearanceData
            {
                Normal = Visual(GPUIColorToken.SurfaceRaised, GPUIColorToken.TextPrimary, GPUIColorToken.BorderSubtle, GPUIShadowToken.Subtle, GPUIFloatToken.RadiusMedium),
                Highlighted = Visual(GPUIColorToken.SurfaceOverlay, GPUIColorToken.TextPrimary, GPUIColorToken.BorderStrong, GPUIShadowToken.Raised, GPUIFloatToken.RadiusMedium),
                Pressed = Visual(GPUIColorToken.Primary, GPUIColorToken.PrimaryContrast, GPUIColorToken.Primary, GPUIShadowToken.None, GPUIFloatToken.RadiusMedium),
                Selected = Visual(GPUIColorToken.Secondary, GPUIColorToken.PrimaryContrast, GPUIColorToken.Secondary, GPUIShadowToken.Raised, GPUIFloatToken.RadiusMedium),
                Disabled = Visual(GPUIColorToken.SurfaceBase, GPUIColorToken.TextDisabled, GPUIColorToken.BorderSubtle, GPUIShadowToken.None, GPUIFloatToken.RadiusMedium)
            };

            switch (skin)
            {
                case GPUIToggleSkin toggleSkin:
                    toggleSkin.Checkmark = Visual(GPUIColorToken.PrimaryContrast, GPUIColorToken.PrimaryContrast, GPUIColorToken.PrimaryContrast, GPUIShadowToken.None, GPUIFloatToken.RadiusSmall);
                    toggleSkin.SwitchTrack = Visual(GPUIColorToken.SurfaceBase, GPUIColorToken.TextPrimary, GPUIColorToken.BorderStrong, GPUIShadowToken.None, GPUIFloatToken.RadiusPill);
                    toggleSkin.SwitchThumb = Visual(GPUIColorToken.Primary, GPUIColorToken.PrimaryContrast, GPUIColorToken.Primary, GPUIShadowToken.Raised, GPUIFloatToken.RadiusPill);
                    break;
                case GPUISliderSkin sliderSkin:
                    sliderSkin.Track = Visual(GPUIColorToken.SurfaceBase, GPUIColorToken.TextPrimary, GPUIColorToken.BorderSubtle, GPUIShadowToken.None, GPUIFloatToken.RadiusPill);
                    sliderSkin.Fill = Visual(GPUIColorToken.Primary, GPUIColorToken.PrimaryContrast, GPUIColorToken.Primary, GPUIShadowToken.None, GPUIFloatToken.RadiusPill);
                    sliderSkin.Handle = Visual(GPUIColorToken.PrimaryContrast, GPUIColorToken.Primary, GPUIColorToken.Primary, GPUIShadowToken.Raised, GPUIFloatToken.RadiusPill);
                    break;
                case GPUIInputSkin inputSkin:
                    inputSkin.ValueText = Detail(GPUIColorToken.TextPrimary, GPUITypographyToken.InputValue);
                    inputSkin.Placeholder = Detail(GPUIColorToken.TextMuted, GPUITypographyToken.InputValue);
                    inputSkin.Helper = Detail(GPUIColorToken.TextSecondary, GPUITypographyToken.Caption);
                    inputSkin.Error = Detail(GPUIColorToken.Error, GPUITypographyToken.Caption);
                    break;
                case GPUIDropdownSkin dropdownSkin:
                    dropdownSkin.Caption = Detail(GPUIColorToken.TextPrimary, GPUITypographyToken.Body);
                    dropdownSkin.Arrow = Detail(GPUIColorToken.IconMuted, GPUITypographyToken.Body);
                    dropdownSkin.ListRow = Visual(GPUIColorToken.SurfaceRaised);
                    break;
            }
        }

        private static GPUIVisualAppearanceData Visual(
            GPUIColorToken fill,
            GPUIColorToken detail = GPUIColorToken.TextPrimary,
            GPUIColorToken outline = GPUIColorToken.BorderSubtle,
            GPUIShadowToken shadow = GPUIShadowToken.None,
            GPUIFloatToken radius = GPUIFloatToken.RadiusMedium)
        {
            return new GPUIVisualAppearanceData
            {
                Background = Background(fill),
                Details = Detail(detail, GPUITypographyToken.Body),
                Shape = new GPUIShapeAppearance
                {
                    Radius = Float(radius, 8f),
                    CornerSegments = LiteralFloat(8f)
                },
                Outline = new GPUIOutlineAppearance
                {
                    Enabled = true,
                    Thickness = Float(GPUIFloatToken.BorderThin, 1f),
                    Color = ColorValue(outline),
                    Placement = GPUIOutlinePlacement.Inside
                },
                Shadow = new GPUIShadowAppearance
                {
                    Enabled = shadow != GPUIShadowToken.None,
                    Token = shadow,
                    Literal = Shadow(shadow)
                },
                Layout = new GPUILayoutAppearance
                {
                    Padding = Padding(GPUIFloatToken.PaddingStandard, 12),
                    Gap = Float(GPUIFloatToken.GapStandard, 10f),
                    MinimumSize = Vector2.zero,
                    PreferredSize = Vector2.zero
                }
            };
        }

        private static GPUIBackgroundAppearance Background(GPUIColorToken token)
        {
            return new GPUIBackgroundAppearance
            {
                Fill = ColorValue(token)
            };
        }

        private static GPUIDetailAppearance Detail(GPUIColorToken token, GPUITypographyToken typography)
        {
            GPUIColorValue value = ColorValue(token);
            return new GPUIDetailAppearance
            {
                Detail = value,
                Text = value,
                Icon = value,
                Typography = typography
            };
        }

        private static GPUIColorValue ColorValue(GPUIColorToken token)
        {
            return new GPUIColorValue
            {
                Source = GPUITokenValueSource.PaletteToken,
                Token = token,
                Literal = FallbackColor(token)
            };
        }

        private static GPUIFloatValue Float(GPUIFloatToken token, float fallback)
        {
            return new GPUIFloatValue
            {
                Source = GPUITokenValueSource.PaletteToken,
                Token = token,
                Literal = fallback
            };
        }

        private static GPUIFloatValue LiteralFloat(float value)
        {
            return new GPUIFloatValue
            {
                Source = GPUITokenValueSource.Literal,
                Literal = value
            };
        }

        private static GPUIPaddingValue Padding(GPUIFloatToken token, int fallback)
        {
            return new GPUIPaddingValue
            {
                Source = GPUITokenValueSource.PaletteToken,
                Token = token,
                Literal = new RectOffset(fallback, fallback, fallback, fallback)
            };
        }

        private static GPUIShadowDefinition Shadow(GPUIShadowToken token)
        {
            switch (token)
            {
                case GPUIShadowToken.Subtle:
                    return Shadow(true, 0f, -1f, 3f, 2f, 55);
                case GPUIShadowToken.Raised:
                    return Shadow(true, 0f, -3f, 8f, 5f, 75);
                case GPUIShadowToken.Overlay:
                    return Shadow(true, 0f, -5f, 16f, 10f, 95);
                case GPUIShadowToken.Modal:
                    return Shadow(true, 0f, -8f, 28f, 16f, 120);
                case GPUIShadowToken.Toast:
                    return Shadow(true, 0f, -4f, 18f, 12f, 105);
                default:
                    return Shadow(false, 0f, 0f, 0f, 0f, 0);
            }
        }

        private static GPUIShadowDefinition Shadow(bool enabled, float x, float y, float size, float softness, byte alpha)
        {
            return new GPUIShadowDefinition
            {
                Enabled = enabled,
                Color = new Color32(0, 0, 0, alpha),
                Offset = new Vector2(x, y),
                Size = size,
                Softness = softness
            };
        }

        private static Color FallbackColor(GPUIColorToken token)
        {
            switch (token)
            {
                case GPUIColorToken.CanvasBackground:
                    return new Color32(18, 20, 24, 255);
                case GPUIColorToken.SurfaceBase:
                    return new Color32(34, 37, 43, 255);
                case GPUIColorToken.SurfaceRaised:
                    return new Color32(44, 48, 56, 255);
                case GPUIColorToken.SurfaceOverlay:
                    return new Color32(55, 60, 70, 255);
                case GPUIColorToken.BorderStrong:
                    return new Color32(116, 126, 140, 255);
                case GPUIColorToken.Primary:
                    return new Color32(88, 166, 255, 255);
                case GPUIColorToken.PrimaryContrast:
                    return Color.white;
                case GPUIColorToken.Secondary:
                    return new Color32(112, 129, 158, 255);
                case GPUIColorToken.Accent:
                    return new Color32(124, 201, 151, 255);
                case GPUIColorToken.TextDisabled:
                    return new Color32(100, 108, 120, 255);
                case GPUIColorToken.TextMuted:
                case GPUIColorToken.IconMuted:
                    return new Color32(145, 154, 168, 255);
                case GPUIColorToken.TextSecondary:
                    return new Color32(196, 203, 214, 255);
                case GPUIColorToken.Error:
                    return new Color32(241, 91, 102, 255);
                case GPUIColorToken.ModalScrim:
                    return new Color32(0, 0, 0, 160);
                default:
                    return new Color32(240, 243, 248, 255);
            }
        }
    }
}
