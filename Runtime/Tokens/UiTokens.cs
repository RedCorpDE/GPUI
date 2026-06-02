using System;
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    public abstract class UiToken : ScriptableObject
    {
        [SerializeField] private string displayName;
        [TextArea]
        [SerializeField] private string description;

        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        public string Description => description;
    }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Tokens/Color Token")]
    public sealed class UiColorToken : UiToken { }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Tokens/Gradient Token")]
    public sealed class UiGradientToken : UiToken { }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Tokens/Spacing Token")]
    public sealed class UiSpacingToken : UiToken { }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Tokens/Corner Radius Token")]
    public sealed class UiCornerRadiusToken : UiToken { }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Tokens/Border Token")]
    public sealed class UiBorderToken : UiToken { }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Tokens/Shadow Token")]
    public sealed class UiShadowToken : UiToken { }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Tokens/Sprite Token")]
    public sealed class UiSpriteToken : UiToken { }

    [CreateAssetMenu(menuName = "RedCorp GPUI/Tokens/Material Token")]
    public sealed class UiMaterialToken : UiToken { }

    [Serializable]
    public struct UiGradientDefinition
    {
        public Color startColor;
        public Color endColor;
        [Range(0f, 360f)] public float angle;

        public static UiGradientDefinition Solid(Color color)
        {
            return new UiGradientDefinition { startColor = color, endColor = color, angle = 0f };
        }

        public Color Evaluate(Vector2 normalizedPosition)
        {
            float radians = angle * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
            float t = Vector2.Dot(normalizedPosition - new Vector2(0.5f, 0.5f), direction) + 0.5f;
            return Color.Lerp(startColor, endColor, Mathf.Clamp01(t));
        }
    }

    [Serializable]
    public struct UiBorderDefinition
    {
        public Color color;
        [Min(0f)] public float width;
        public UiShapeOutlinePlacement placement;

        public static UiBorderDefinition None => new UiBorderDefinition
        {
            color = Color.clear,
            width = 0f,
            placement = UiShapeOutlinePlacement.Inside
        };
    }

    [Serializable]
    public struct UiShadowDefinition
    {
        public Color color;
        public Vector2 offset;
        [Min(0f)] public float spread;
        [Min(0f)] public float softness;

        public static UiShadowDefinition None => new UiShadowDefinition
        {
            color = Color.clear,
            offset = Vector2.zero,
            spread = 0f,
            softness = 0f
        };
    }

    [Serializable]
    public struct UiColorTokenValue
    {
        public UiColorToken token;
        public Color value;
    }

    [Serializable]
    public struct UiGradientTokenValue
    {
        public UiGradientToken token;
        public UiGradientDefinition value;
    }

    [Serializable]
    public struct UiSpacingTokenValue
    {
        public UiSpacingToken token;
        public float value;
    }

    [Serializable]
    public struct UiCornerRadiusTokenValue
    {
        public UiCornerRadiusToken token;
        public Vector4 value;
    }

    [Serializable]
    public struct UiBorderTokenValue
    {
        public UiBorderToken token;
        public UiBorderDefinition value;
    }

    [Serializable]
    public struct UiShadowTokenValue
    {
        public UiShadowToken token;
        public UiShadowDefinition value;
    }

    [Serializable]
    public struct UiSpriteTokenValue
    {
        public UiSpriteToken token;
        public Sprite value;
    }

    [Serializable]
    public struct UiMaterialTokenValue
    {
        public UiMaterialToken token;
        public Material value;
    }

    public static class UiTokenFallbacks
    {
        public static readonly Color Color = new Color(0.5f, 0.5f, 0.5f, 1f);
        public static readonly UiGradientDefinition Gradient = UiGradientDefinition.Solid(Color);
        public const float Spacing = 0f;
        public static readonly Vector4 CornerRadius = Vector4.zero;
        public static readonly UiBorderDefinition Border = UiBorderDefinition.None;
        public static readonly UiShadowDefinition Shadow = UiShadowDefinition.None;
        public static Sprite Sprite => null;
        public static Material Material => null;
    }

    [Serializable]
    public struct UiColorReference
    {
        public bool useToken;
        public Color value;
        public UiColorToken token;

        public static UiColorReference Literal(Color value)
        {
            return new UiColorReference { useToken = false, value = value, token = null };
        }

        public Color Resolve(UiTheme theme)
        {
            if (useToken && token != null && theme != null && theme.TryResolve(token, out Color resolved))
                return resolved;

            return value;
        }
    }

    [Serializable]
    public struct UiFloatReference
    {
        public bool useToken;
        public float value;
        public UiSpacingToken token;

        public static UiFloatReference Literal(float value)
        {
            return new UiFloatReference { useToken = false, value = value, token = null };
        }

        public float Resolve(UiTheme theme)
        {
            if (useToken && token != null && theme != null && theme.TryResolve(token, out float resolved))
                return resolved;

            return value;
        }
    }

    [Serializable]
    public struct UiSpriteReference
    {
        public bool useToken;
        public Sprite value;
        public UiSpriteToken token;

        public Sprite Resolve(UiTheme theme)
        {
            if (useToken && token != null && theme != null && theme.TryResolve(token, out Sprite resolved))
                return resolved;

            return value;
        }
    }

    [Serializable]
    public struct UiMaterialReference
    {
        public bool useToken;
        public Material value;
        public UiMaterialToken token;

        public Material Resolve(UiTheme theme)
        {
            if (useToken && token != null && theme != null && theme.TryResolve(token, out Material resolved))
                return resolved;

            return value;
        }
    }
}
