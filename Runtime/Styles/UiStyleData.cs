using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Unity.Scripting.LifecycleManagement;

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

    // Validated is an editor-domain authoring notification, not a Play session event.
    // Live windows own their subscriptions and unsubscribe on disable.
    [NoAutoStaticsCleanup]
    public abstract class UiBaseStyle : ScriptableObject
    {
        /// <summary>Editor authoring notification; subscribers own their lifetime.</summary>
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

        [Tooltip("Optional gradient token. Uses the authored Gradient when the theme has no mapping.")]
        public UiGradientToken gradientToken;
        [Tooltip("Optional corner-radius token. Uses the authored Corner Radius when the theme has no mapping.")]
        public UiCornerRadiusToken cornerRadiusToken;
        [Tooltip("Optional border token. Uses the authored Border when the theme has no mapping.")]
        public UiBorderToken borderToken;
        [Tooltip("Optional shadow token. Uses the authored Shadow when the theme has no mapping.")]
        public UiShadowToken shadowToken;

        public UiGradientDefinition ResolveGradient(UiTheme theme) =>
            gradientToken != null && theme != null && theme.TryResolve(gradientToken, out UiGradientDefinition resolved) ? resolved : gradient;

        public Vector4 ResolveCornerRadius(UiTheme theme) =>
            cornerRadiusToken != null && theme != null && theme.TryResolve(cornerRadiusToken, out Vector4 resolved) ? resolved : cornerRadius;

        public UiBorderDefinition ResolveBorder(UiTheme theme) =>
            borderToken != null && theme != null && theme.TryResolve(borderToken, out UiBorderDefinition resolved) ? resolved : border;

        public UiShadowDefinition ResolveShadow(UiTheme theme) =>
            shadowToken != null && theme != null && theme.TryResolve(shadowToken, out UiShadowDefinition resolved) ? resolved : shadow;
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

        public UiButtonStyleData()
        {
            highlighted.background.fillColor = UiColorReference.Literal(new Color(0.26f, 0.30f, 0.37f, 1f));
            pressed.background.fillColor = UiColorReference.Literal(new Color(0.11f, 0.13f, 0.17f, 1f));
            pressed.scale = 0.97f;
            selected.background.border = new UiBorderDefinition
            {
                color = new Color(0.98f, 0.83f, 0.38f, 1f),
                width = 2f,
                placement = UiShapeOutlinePlacement.Inside
            };
            disabled.background.fillColor = UiColorReference.Literal(new Color(0.29f, 0.31f, 0.35f, 1f));
        }
    }

    [Serializable]
    public sealed class UiAutoLayoutStyleData
    {
        public UiAutoLayoutDirection direction = UiAutoLayoutDirection.Horizontal;
        public UiFloatReference gap = UiFloatReference.Literal(8f);
        public TextAnchor childAlignment = TextAnchor.UpperLeft;

        // Shared gap remains the default for all existing assets and prefabs.
        public bool useSeparateGaps;
        public UiFloatReference horizontalGap = UiFloatReference.Literal(8f);
        public UiFloatReference verticalGap = UiFloatReference.Literal(8f);

        // Grid options are only applied in Grid mode; switching modes retains them.
        public Vector2 gridCellSize = new Vector2(100f, 100f);
        public GridLayoutGroup.Constraint gridConstraint = GridLayoutGroup.Constraint.Flexible;
        [Min(1)] public int gridConstraintCount = 2;
        public GridLayoutGroup.Corner gridStartCorner = GridLayoutGroup.Corner.UpperLeft;
        public GridLayoutGroup.Axis gridStartAxis = GridLayoutGroup.Axis.Horizontal;
        public bool gridFitWidth;
        public bool gridFitHeight;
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

}
