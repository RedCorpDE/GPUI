using System;
using TMPro;
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    public abstract class UiStyleRole : ScriptableObject
    {
        [SerializeField] private string displayName;
        [TextArea]
        [SerializeField] private string description;

        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        public string Description => description;
    }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Roles/Button Style Role")]
    public sealed class ButtonStyleRole : UiStyleRole { }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Roles/Panel Style Role")]
    public sealed class PanelStyleRole : UiStyleRole { }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Roles/Text Style Role")]
    public sealed class TextStyleRole : UiStyleRole { }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Roles/Image Style Role")]
    public sealed class ImageStyleRole : UiStyleRole { }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Roles/Auto Layout Style Role")]
    public sealed class AutoLayoutStyleRole : UiStyleRole { }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Roles/Toggle Style Role")]
    public sealed class ToggleStyleRole : UiStyleRole { }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Roles/Progress Bar Style Role")]
    public sealed class ProgressBarStyleRole : UiStyleRole { }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Roles/Slider Style Role")]
    public sealed class SliderStyleRole : UiStyleRole { }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Roles/Input Field Style Role")]
    public sealed class InputFieldStyleRole : UiStyleRole { }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Roles/Dropdown Style Role")]
    public sealed class DropdownStyleRole : UiStyleRole { }

    public abstract class UiBaseStyle : ScriptableObject
    {
        public static event Action<UiBaseStyle> Validated;

        [SerializeField] private string displayName;
        [SerializeField] private UiStyleRole role;
        [SerializeField, HideInInspector] private UiTheme ownerTheme;

        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        public UiStyleRole Role
        {
            get => role;
            set => role = value;
        }

        public UiTheme OwnerTheme
        {
            get => ownerTheme;
            internal set => ownerTheme = value;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            UiEditorRefreshQueue.Enqueue(this, () => Validated?.Invoke(this));
        }
#endif
    }

    [Serializable]
    public sealed class UiPanelStyleData
    {
        public UiFillMode fillMode = UiFillMode.Solid;
        public UiColorReference fillColor = UiColorReference.Literal(new Color(0.17f, 0.18f, 0.2f, 1f));
        public UiGradientDefinition gradient = UiGradientDefinition.Solid(new Color(0.17f, 0.18f, 0.2f, 1f));
        public Vector4 cornerRadius = new Vector4(8f, 8f, 8f, 8f);
        public UiBorderDefinition border = UiBorderDefinition.None;
        public UiShadowDefinition shadow = UiShadowDefinition.None;
    }

    [Serializable]
    public sealed class UiTextStyleData
    {
        public UiColorReference color = UiColorReference.Literal(Color.white);
        public TMP_FontAsset font;
        public float fontSize = 18f;
        public FontStyles fontStyle = FontStyles.Normal;
        public TextAlignmentOptions alignment = TextAlignmentOptions.Center;
        public string tmpStyleName;
    }

    [Serializable]
    public sealed class UiImageStyleData
    {
        public UiColorReference tint = UiColorReference.Literal(Color.white);
        public UiSpriteReference sprite;
        public UiMaterialReference material;
    }

    [Serializable]
    public sealed class UiButtonStateStyleData
    {
        public UiPanelStyleData background = new UiPanelStyleData();
        public UiTextStyleData label = new UiTextStyleData();
        public UiImageStyleData icon = new UiImageStyleData();
        public float scale = 1f;
    }

    [Serializable]
    public sealed class UiButtonStyleData
    {
        public UiButtonStateStyleData normal = new UiButtonStateStyleData();
        public UiButtonStateStyleData highlighted = new UiButtonStateStyleData();
        public UiButtonStateStyleData pressed = new UiButtonStateStyleData();
        public UiButtonStateStyleData selected = new UiButtonStateStyleData();
        public UiButtonStateStyleData disabled = new UiButtonStateStyleData();
        public float transitionDuration = 0.08f;
        public AnimationCurve transitionCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    }

    [Serializable]
    public sealed class UiAutoLayoutStyleData
    {
        public UiAutoLayoutDirection direction = UiAutoLayoutDirection.Horizontal;
        public UiFloatReference gap = UiFloatReference.Literal(8f);
        public TextAnchor childAlignment = TextAnchor.UpperLeft;
    }

    [Serializable]
    public sealed class UiToggleStyleData
    {
        public UiPanelStyleData background = new UiPanelStyleData();
        public UiImageStyleData checkmark = new UiImageStyleData();
        public UiTextStyleData label = new UiTextStyleData();
        public float offAlpha = 0f;
        public float onAlpha = 1f;
        public float transitionDuration = 0.08f;
        public AnimationCurve transitionCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    }

    [Serializable]
    public sealed class UiProgressBarStyleData
    {
        public UiPanelStyleData background = new UiPanelStyleData();
        public UiPanelStyleData fill = new UiPanelStyleData();
        public UiTextStyleData label = new UiTextStyleData();
        public bool showLabel = true;
    }

    [Serializable]
    public sealed class UiSliderStyleData
    {
        public UiPanelStyleData track = new UiPanelStyleData();
        public UiPanelStyleData fill = new UiPanelStyleData();
        public UiPanelStyleData handle = new UiPanelStyleData();
        public float handlePressedScale = 1.05f;
        public float transitionDuration = 0.08f;
        public AnimationCurve transitionCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    }

    [Serializable]
    public sealed class UiInputFieldStyleData
    {
        public UiPanelStyleData background = new UiPanelStyleData();
        public UiTextStyleData text = new UiTextStyleData();
        public UiTextStyleData placeholder = new UiTextStyleData();
        public UiColorReference caretColor = UiColorReference.Literal(Color.white);
        public UiColorReference selectionColor = UiColorReference.Literal(new Color(0.22f, 0.45f, 1f, 0.35f));
    }

    [Serializable]
    public sealed class UiDropdownStyleData
    {
        public UiPanelStyleData background = new UiPanelStyleData();
        public UiTextStyleData caption = new UiTextStyleData();
        public UiImageStyleData arrow = new UiImageStyleData();
        public UiPanelStyleData itemBackground = new UiPanelStyleData();
        public UiTextStyleData itemText = new UiTextStyleData();
    }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Styles/Panel Style")]
    public sealed class PanelUiStyle : UiBaseStyle
    {
        [SerializeField] private UiPanelStyleData data = new UiPanelStyleData();
        public UiPanelStyleData Data => data ?? (data = new UiPanelStyleData());
        public void SetData(UiPanelStyleData nextData) => data = nextData ?? new UiPanelStyleData();
    }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Styles/Text Style")]
    public sealed class TextUiStyle : UiBaseStyle
    {
        [SerializeField] private UiTextStyleData data = new UiTextStyleData();
        public UiTextStyleData Data => data ?? (data = new UiTextStyleData());
        public void SetData(UiTextStyleData nextData) => data = nextData ?? new UiTextStyleData();
    }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Styles/Image Style")]
    public sealed class ImageUiStyle : UiBaseStyle
    {
        [SerializeField] private UiImageStyleData data = new UiImageStyleData();
        public UiImageStyleData Data => data ?? (data = new UiImageStyleData());
        public void SetData(UiImageStyleData nextData) => data = nextData ?? new UiImageStyleData();
    }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Styles/Button Style")]
    public sealed class ButtonUiStyle : UiBaseStyle
    {
        [SerializeField] private UiButtonStyleData data = new UiButtonStyleData();
        public UiButtonStyleData Data => data ?? (data = new UiButtonStyleData());
        public void SetData(UiButtonStyleData nextData) => data = nextData ?? new UiButtonStyleData();
    }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Styles/Auto Layout Style")]
    public sealed class AutoLayoutUiStyle : UiBaseStyle
    {
        [SerializeField] private UiAutoLayoutStyleData data = new UiAutoLayoutStyleData();
        public UiAutoLayoutStyleData Data => data ?? (data = new UiAutoLayoutStyleData());
        public void SetData(UiAutoLayoutStyleData nextData) => data = nextData ?? new UiAutoLayoutStyleData();
    }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Styles/Toggle Style")]
    public sealed class ToggleUiStyle : UiBaseStyle
    {
        [SerializeField] private UiToggleStyleData data = new UiToggleStyleData();
        public UiToggleStyleData Data => data ?? (data = new UiToggleStyleData());
        public void SetData(UiToggleStyleData nextData) => data = nextData ?? new UiToggleStyleData();
    }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Styles/Progress Bar Style")]
    public sealed class ProgressBarUiStyle : UiBaseStyle
    {
        [SerializeField] private UiProgressBarStyleData data = new UiProgressBarStyleData();
        public UiProgressBarStyleData Data => data ?? (data = new UiProgressBarStyleData());
        public void SetData(UiProgressBarStyleData nextData) => data = nextData ?? new UiProgressBarStyleData();
    }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Styles/Slider Style")]
    public sealed class SliderUiStyle : UiBaseStyle
    {
        [SerializeField] private UiSliderStyleData data = new UiSliderStyleData();
        public UiSliderStyleData Data => data ?? (data = new UiSliderStyleData());
        public void SetData(UiSliderStyleData nextData) => data = nextData ?? new UiSliderStyleData();
    }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Styles/Input Field Style")]
    public sealed class InputFieldUiStyle : UiBaseStyle
    {
        [SerializeField] private UiInputFieldStyleData data = new UiInputFieldStyleData();
        public UiInputFieldStyleData Data => data ?? (data = new UiInputFieldStyleData());
        public void SetData(UiInputFieldStyleData nextData) => data = nextData ?? new UiInputFieldStyleData();
    }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Styles/Dropdown Style")]
    public sealed class DropdownUiStyle : UiBaseStyle
    {
        [SerializeField] private UiDropdownStyleData data = new UiDropdownStyleData();
        public UiDropdownStyleData Data => data ?? (data = new UiDropdownStyleData());
        public void SetData(UiDropdownStyleData nextData) => data = nextData ?? new UiDropdownStyleData();
    }
}
