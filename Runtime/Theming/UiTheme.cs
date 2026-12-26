using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace RedCorp.GPUI.Runtime
{
    // Preserve authoring subscriptions owned by live editor tools across Play mode.
    [NoAutoStaticsCleanup]
    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Theme")]
    public sealed class UiTheme : ScriptableObject
    {
        /// <summary>Editor authoring notification; subscribers own their lifetime.</summary>
        public static event Action<UiTheme> Validated;

        [SerializeField] private string displayName;
        [SerializeField, Range(1, 48)] private int shapeSegmentCount = 8;
        [SerializeField] private TMP_StyleSheet styleSheet;
        [SerializeField] private List<UiColorTokenValue> colorTokens = new List<UiColorTokenValue>();
        [SerializeField] private List<UiGradientTokenValue> gradientTokens = new List<UiGradientTokenValue>();
        [SerializeField] private List<UiSpacingTokenValue> spacingTokens = new List<UiSpacingTokenValue>();
        [SerializeField] private List<UiCornerRadiusTokenValue> cornerRadiusTokens = new List<UiCornerRadiusTokenValue>();
        [SerializeField] private List<UiBorderTokenValue> borderTokens = new List<UiBorderTokenValue>();
        [SerializeField] private List<UiShadowTokenValue> shadowTokens = new List<UiShadowTokenValue>();
        [SerializeField] private List<UiSpriteTokenValue> spriteTokens = new List<UiSpriteTokenValue>();
        [SerializeField] private List<UiMaterialTokenValue> materialTokens = new List<UiMaterialTokenValue>();
        [SerializeField] private List<UiBaseStyle> styles = new List<UiBaseStyle>();

        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
        public int ShapeSegmentCount => Mathf.Clamp(shapeSegmentCount, 1, 48);
        public TMP_StyleSheet StyleSheet => styleSheet;
        public IReadOnlyList<UiColorTokenValue> ColorTokens => colorTokens;
        public IReadOnlyList<UiGradientTokenValue> GradientTokens => gradientTokens;
        public IReadOnlyList<UiSpacingTokenValue> SpacingTokens => spacingTokens;
        public IReadOnlyList<UiCornerRadiusTokenValue> CornerRadiusTokens => cornerRadiusTokens;
        public IReadOnlyList<UiBorderTokenValue> BorderTokens => borderTokens;
        public IReadOnlyList<UiShadowTokenValue> ShadowTokens => shadowTokens;
        public IReadOnlyList<UiSpriteTokenValue> SpriteTokens => spriteTokens;
        public IReadOnlyList<UiMaterialTokenValue> MaterialTokens => materialTokens;
        public IReadOnlyList<UiBaseStyle> Styles => styles;

        public void AddStyle(UiBaseStyle style)
        {
            if (style == null || styles.Contains(style))
                return;

            style.OwnerTheme = this;
            styles.Add(style);
        }

        public bool SetStyle(PanelUiStyle style) => SetStyleAsset(style);
        public bool SetStyle(TextUiStyle style) => SetStyleAsset(style);
        public bool SetStyle(ImageUiStyle style) => SetStyleAsset(style);
        public bool SetStyle(ButtonUiStyle style) => SetStyleAsset(style);
        public bool SetStyle(AutoLayoutUiStyle style) => SetStyleAsset(style);
        public bool SetStyle(ToggleUiStyle style) => SetStyleAsset(style);
        public bool SetStyle(ProgressBarUiStyle style) => SetStyleAsset(style);
        public bool SetStyle(SliderUiStyle style) => SetStyleAsset(style);
        public bool SetStyle(InputFieldUiStyle style) => SetStyleAsset(style);
        public bool SetStyle(DropdownUiStyle style) => SetStyleAsset(style);

        public bool RemoveStyle(UiBaseStyle style)
        {
            if (style == null)
                return false;

            bool removed = styles.Remove(style);
            if (removed && style.OwnerTheme == this)
                style.OwnerTheme = null;
            return removed;
        }

        public bool RemoveStyle<TStyle>(UiStyleRole role)
            where TStyle : UiBaseStyle
        {
            if (role == null)
                return false;

            for (int i = 0; i < styles.Count; i++)
            {
                if (styles[i] is TStyle candidate && candidate.Role == role)
                    return RemoveStyle(candidate);
            }

            return false;
        }

        public void SetToken(UiColorToken token, Color value) => Upsert(colorTokens, token, entry => entry.token, new UiColorTokenValue { token = token, value = value });
        public void SetToken(UiGradientToken token, UiGradientDefinition value) => Upsert(gradientTokens, token, entry => entry.token, new UiGradientTokenValue { token = token, value = value });
        public void SetToken(UiSpacingToken token, float value) => Upsert(spacingTokens, token, entry => entry.token, new UiSpacingTokenValue { token = token, value = value });
        public void SetToken(UiCornerRadiusToken token, Vector4 value) => Upsert(cornerRadiusTokens, token, entry => entry.token, new UiCornerRadiusTokenValue { token = token, value = value });
        public void SetToken(UiBorderToken token, UiBorderDefinition value) => Upsert(borderTokens, token, entry => entry.token, new UiBorderTokenValue { token = token, value = value });
        public void SetToken(UiShadowToken token, UiShadowDefinition value) => Upsert(shadowTokens, token, entry => entry.token, new UiShadowTokenValue { token = token, value = value });
        public void SetToken(UiSpriteToken token, Sprite value) => Upsert(spriteTokens, token, entry => entry.token, new UiSpriteTokenValue { token = token, value = value });
        public void SetToken(UiMaterialToken token, Material value) => Upsert(materialTokens, token, entry => entry.token, new UiMaterialTokenValue { token = token, value = value });

        public bool RemoveToken(UiColorToken token) => Remove(colorTokens, token, entry => entry.token);
        public bool RemoveToken(UiGradientToken token) => Remove(gradientTokens, token, entry => entry.token);
        public bool RemoveToken(UiSpacingToken token) => Remove(spacingTokens, token, entry => entry.token);
        public bool RemoveToken(UiCornerRadiusToken token) => Remove(cornerRadiusTokens, token, entry => entry.token);
        public bool RemoveToken(UiBorderToken token) => Remove(borderTokens, token, entry => entry.token);
        public bool RemoveToken(UiShadowToken token) => Remove(shadowTokens, token, entry => entry.token);
        public bool RemoveToken(UiSpriteToken token) => Remove(spriteTokens, token, entry => entry.token);
        public bool RemoveToken(UiMaterialToken token) => Remove(materialTokens, token, entry => entry.token);

        public bool TryGetStyle<TStyle>(UiStyleRole role, out TStyle style)
            where TStyle : UiBaseStyle
        {
            for (int i = 0; i < styles.Count; i++)
            {
                if (styles[i] is TStyle candidate && candidate.Role == role)
                {
                    style = candidate;
                    return true;
                }
            }

            style = null;
            return false;
        }

        public bool TryResolve(UiColorToken token, out Color value)
        {
            if (TryFind(colorTokens, token, entry => entry.token, out UiColorTokenValue entry))
            {
                value = entry.value;
                return true;
            }

            value = UiTokenFallbacks.Color;
            return false;
        }

        public bool TryResolve(UiGradientToken token, out UiGradientDefinition value)
        {
            if (TryFind(gradientTokens, token, entry => entry.token, out UiGradientTokenValue entry))
            {
                value = entry.value;
                return true;
            }

            value = UiTokenFallbacks.Gradient;
            return false;
        }

        public bool TryResolve(UiSpacingToken token, out float value)
        {
            if (TryFind(spacingTokens, token, entry => entry.token, out UiSpacingTokenValue entry))
            {
                value = entry.value;
                return true;
            }

            value = UiTokenFallbacks.Spacing;
            return false;
        }

        public bool TryResolve(UiCornerRadiusToken token, out Vector4 value)
        {
            if (TryFind(cornerRadiusTokens, token, entry => entry.token, out UiCornerRadiusTokenValue entry))
            {
                value = entry.value;
                return true;
            }

            value = UiTokenFallbacks.CornerRadius;
            return false;
        }

        public bool TryResolve(UiBorderToken token, out UiBorderDefinition value)
        {
            if (TryFind(borderTokens, token, entry => entry.token, out UiBorderTokenValue entry))
            {
                value = entry.value;
                return true;
            }

            value = UiTokenFallbacks.Border;
            return false;
        }

        public bool TryResolve(UiShadowToken token, out UiShadowDefinition value)
        {
            if (TryFind(shadowTokens, token, entry => entry.token, out UiShadowTokenValue entry))
            {
                value = entry.value;
                return true;
            }

            value = UiTokenFallbacks.Shadow;
            return false;
        }

        public bool TryResolve(UiSpriteToken token, out Sprite value)
        {
            if (TryFind(spriteTokens, token, entry => entry.token, out UiSpriteTokenValue entry))
            {
                value = entry.value;
                return true;
            }

            value = UiTokenFallbacks.Sprite;
            return false;
        }

        public bool TryResolve(UiMaterialToken token, out Material value)
        {
            if (TryFind(materialTokens, token, entry => entry.token, out UiMaterialTokenValue entry))
            {
                value = entry.value;
                return true;
            }

            value = UiTokenFallbacks.Material;
            return false;
        }

        public List<string> Validate()
        {
            List<string> messages = new List<string>();
            AddDuplicateMessages(messages, "Color token", colorTokens, entry => entry.token);
            AddDuplicateMessages(messages, "Gradient token", gradientTokens, entry => entry.token);
            AddDuplicateMessages(messages, "Spacing token", spacingTokens, entry => entry.token);
            AddDuplicateMessages(messages, "Corner radius token", cornerRadiusTokens, entry => entry.token);
            AddDuplicateMessages(messages, "Border token", borderTokens, entry => entry.token);
            AddDuplicateMessages(messages, "Shadow token", shadowTokens, entry => entry.token);
            AddDuplicateMessages(messages, "Sprite token", spriteTokens, entry => entry.token);
            AddDuplicateMessages(messages, "Material token", materialTokens, entry => entry.token);
            AddDuplicateStyleRoleMessages(messages);
            return messages;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            UiEditorRefreshQueue.Enqueue(this, () => Validated?.Invoke(this));
        }
#endif

        private static void Upsert<TEntry, TToken>(List<TEntry> entries, TToken token, Func<TEntry, TToken> getToken, TEntry value)
            where TToken : UnityEngine.Object
        {
            if (token == null)
                return;

            for (int i = 0; i < entries.Count; i++)
            {
                if (getToken(entries[i]) == token)
                {
                    entries[i] = value;
                    return;
                }
            }

            entries.Add(value);
        }

        private static bool Remove<TEntry, TToken>(List<TEntry> entries, TToken token, Func<TEntry, TToken> getToken)
            where TToken : UnityEngine.Object
        {
            if (token == null)
                return false;

            for (int i = 0; i < entries.Count; i++)
            {
                if (getToken(entries[i]) == token)
                {
                    entries.RemoveAt(i);
                    return true;
                }
            }

            return false;
        }

        private static bool TryFind<TEntry, TToken>(List<TEntry> entries, TToken token, Func<TEntry, TToken> getToken, out TEntry value)
            where TToken : UnityEngine.Object
        {
            for (int i = 0; i < entries.Count; i++)
            {
                if (getToken(entries[i]) == token)
                {
                    value = entries[i];
                    return true;
                }
            }

            value = default;
            return false;
        }

        private bool SetStyleAsset<TStyle>(TStyle style)
            where TStyle : UiBaseStyle
        {
            if (style == null)
                return false;

            bool replaced = false;
            if (style.Role != null)
            {
                for (int i = styles.Count - 1; i >= 0; i--)
                {
                    if (styles[i] is TStyle candidate && candidate != style && candidate.Role == style.Role)
                    {
                        // The displaced style can still be a serialized
                        // reference to this theme's role (and a persisted
                        // subasset). Keep its owning-theme fallback so an
                        // unscoped control resolves the replacement too.
                        styles.RemoveAt(i);
                        replaced = true;
                    }
                }
            }

            AddStyle(style);
            return replaced;
        }

        private static void AddDuplicateMessages<TEntry, TToken>(List<string> messages, string label, List<TEntry> entries, Func<TEntry, TToken> getToken)
            where TToken : UnityEngine.Object
        {
            List<TToken> seen = new List<TToken>();
            for (int i = 0; i < entries.Count; i++)
            {
                TToken token = getToken(entries[i]);
                if (token == null)
                    continue;

                if (seen.Contains(token))
                    messages.Add($"{label} '{token.name}' is mapped more than once.");
                else
                    seen.Add(token);
            }
        }

        private void AddDuplicateStyleRoleMessages(List<string> messages)
        {
            List<StyleRoleUse> seen = new List<StyleRoleUse>();
            for (int i = 0; i < styles.Count; i++)
            {
                UiBaseStyle style = styles[i];
                if (style == null || style.Role == null)
                    continue;

                StyleRoleUse use = new StyleRoleUse(style.GetType(), style.Role);
                if (seen.Contains(use))
                    messages.Add($"Role '{style.Role.name}' is assigned to more than one {style.GetType().Name} in this theme.");
                else
                    seen.Add(use);
            }
        }

        private readonly struct StyleRoleUse : IEquatable<StyleRoleUse>
        {
            private readonly Type styleType;
            private readonly UiStyleRole role;

            public StyleRoleUse(Type styleType, UiStyleRole role)
            {
                this.styleType = styleType;
                this.role = role;
            }

            public bool Equals(StyleRoleUse other) => styleType == other.styleType && role == other.role;
            public override bool Equals(object obj) => obj is StyleRoleUse other && Equals(other);
            public override int GetHashCode() => styleType != null ? styleType.FullName.GetHashCode() : 0;
        }
    }

    public static class UiStyleResolver
    {
        public static TStyle ResolveEffectiveStyle<TStyle>(TStyle authoredStyle, UiTheme activeTheme)
            where TStyle : UiBaseStyle
        {
            if (authoredStyle == null)
                return null;

            if (activeTheme != null && authoredStyle.Role != null && activeTheme.TryGetStyle(authoredStyle.Role, out TStyle themedStyle))
                return themedStyle;

            return authoredStyle;
        }
    }

    // Project default registration is asset-owned, with explicit editor mode
    // restoration in GPUIProjectSettingsProvider; resetting automatically can
    // discard a still-loaded preloaded settings asset before its OnEnable runs.
    [NoAutoStaticsCleanup]
    public static class UiThemeLookup
    {
        private static UiFrameworkProjectSettings projectSettingsOverride;

        public static UiFrameworkProjectSettings ProjectSettingsOverride
        {
            get => projectSettingsOverride;
            set => projectSettingsOverride = value;
        }

        internal static UiThemeScope FindNearestScope(Component component)
        {
            if (component == null)
                return null;

            for (Transform current = component.transform; current != null; current = current.parent)
            {
                if (current.TryGetComponent(out UiThemeScope scope) && scope.IsAvailable)
                    return scope;
            }

            return null;
        }

        public static UiTheme FindActiveTheme(Component component, UiBaseStyle authoredStyle = null)
        {
            UiThemeScope scope = FindNearestScope(component);
            if (component != null && component is IUiStyledElement && Application.IsPlaying(component.gameObject))
                UiThemeHierarchyWatcher.ObserveAncestors(component.transform, scope);
            if (scope != null && scope.Theme != null)
                return scope.Theme;

            if (projectSettingsOverride != null)
            {
#if UNITY_EDITOR
                if (component != null && !Application.IsPlaying(component.gameObject) && projectSettingsOverride.EditorPreviewTheme != null)
                    return projectSettingsOverride.EditorPreviewTheme;
#endif
                if (projectSettingsOverride.DefaultTheme != null)
                    return projectSettingsOverride.DefaultTheme;
            }

            return authoredStyle != null ? authoredStyle.OwnerTheme : null;
        }
    }

}
