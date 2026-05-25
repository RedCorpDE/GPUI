using System;
using UnityEngine;

namespace RedCorp.GPUI
{
    public enum GPUIOutlinePlacement
    {
        Inside,
        Center,
        Outside
    }

    [Serializable]
    public struct GPUIBackgroundAppearance
    {
        public GPUIColorValue Fill;
        public Sprite Sprite;
        public Material Material;
    }

    [Serializable]
    public struct GPUIDetailAppearance
    {
        public GPUIColorValue Detail;
        public GPUIColorValue Text;
        public GPUIColorValue Icon;
        public GPUITypographyToken Typography;
    }

    [Serializable]
    public struct GPUIShapeAppearance
    {
        public GPUIFloatValue Radius;
        public GPUIFloatValue CornerSegments;
    }

    [Serializable]
    public struct GPUIOutlineAppearance
    {
        public bool Enabled;
        public GPUIFloatValue Thickness;
        public GPUIColorValue Color;
        public GPUIOutlinePlacement Placement;
    }

    [Serializable]
    public struct GPUIShadowAppearance
    {
        public bool Enabled;
        public GPUIShadowToken Token;
        public GPUIShadowDefinition Literal;
    }

    [Serializable]
    public struct GPUILayoutAppearance
    {
        public GPUIPaddingValue Padding;
        public GPUIFloatValue Gap;
        public Vector2 MinimumSize;
        public Vector2 PreferredSize;
    }

    [Serializable]
    public struct GPUIVisualAppearanceData
    {
        public GPUIBackgroundAppearance Background;
        public GPUIDetailAppearance Details;
        public GPUIShapeAppearance Shape;
        public GPUIOutlineAppearance Outline;
        public GPUIShadowAppearance Shadow;
        public GPUILayoutAppearance Layout;
    }

    [Serializable]
    public struct GPUISelectableAppearanceData
    {
        public GPUIVisualAppearanceData Normal;
        public GPUIVisualAppearanceData Highlighted;
        public GPUIVisualAppearanceData Pressed;
        public GPUIVisualAppearanceData Selected;
        public GPUIVisualAppearanceData Disabled;
    }
}
