using System;
using UnityEngine;
using UnityEngine.Events;

namespace RedCorp.GPUI.Runtime
{
    public enum UiValidationLogLevel
    {
        None,
        Error,
        Warning,
        Info
    }

    public enum UiComponentStyleMode
    {
        StyleAsset,
        LocalStyle
    }

    public enum UiShapeOutlinePlacement
    {
        Inside,
        Center,
        Outside
    }

    public enum UiFillMode
    {
        Solid,
        LinearGradient
    }

    public enum UiTweenProperty
    {
        Alpha,
        Scale,
        AnchoredPosition,
        ShapeRadius,
        ShapeOutline,
        ShadowAlpha
    }

    public enum UiAutoLayoutDirection
    {
        Horizontal,
        Vertical,
        HorizontalWrap,
        VerticalWrap
    }

    public enum UiStyleAssetType
    {
        Panel,
        Text,
        Image,
        Button,
        AutoLayout,
        Toggle,
        ProgressBar,
        Slider,
        InputField,
        Dropdown
    }

    public enum UiPreviewState
    {
        Normal,
        Highlighted,
        Pressed,
        Selected,
        Disabled
    }

    public interface IUiStyledElement
    {
        void RefreshThemeScope();
        void RefreshStyle();
    }

    [Serializable]
    public sealed class UiThemeChangedEvent : UnityEvent<UiTheme>
    {
    }

}
