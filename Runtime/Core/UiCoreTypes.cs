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

    public sealed class UiFrameworkProjectSettings : ScriptableObject
    {
        [SerializeField] private UiTheme defaultTheme;
        [SerializeField] private UiTheme editorPreviewTheme;
        [SerializeField] private UiValidationLogLevel validationLogLevel = UiValidationLogLevel.Warning;

        public UiTheme DefaultTheme
        {
            get => defaultTheme;
            set => defaultTheme = value;
        }

        public UiTheme EditorPreviewTheme
        {
            get => editorPreviewTheme;
            set => editorPreviewTheme = value;
        }

        public UiValidationLogLevel ValidationLogLevel
        {
            get => validationLogLevel;
            set => validationLogLevel = value;
        }
    }
}
