# RedCorp GPUI — UPM Package Plan & Sprint Implementation Guide

Version: historical v1 planning draft (superseded by the Release Candidate and current source)

> **Current input contract:** Input System 1.20.1 is mandatory, and the scene uses `InputSystemUIInputModule`. The optional integration assembly and window-manager concepts below describe historical plans, not current package requirements.

Package ID: `com.redcorp.gpui`  
Target Unity version: Unity `6.3+` / `6000.3+`  
Primary UI stack: Unity uGUI + TextMeshPro  
Primary namespace: `RedCorp.GPUI.*`

---

## 0. Purpose of this document

This document defines the v1 architecture, implementation direction, package structure, sprint breakdown, and code skeletons for **RedCorp GPUI**, a UPM package built on top of Unity uGUI.

The package goal is to provide a designer-friendly, modular UI framework that brings a Figma-like design-system workflow into Unity:

- semantic design tokens;
- reusable theme-owned styles;
- direct object references instead of designer-facing string IDs;
- theme switching;
- local subtree themes;
- style-role based cross-theme replacement;
- prefab-template based authoring;
- procedural shape rendering;
- GC-free built-in tween playback;
- reusable window/navigation handling;
- native Input System UI event delivery and optional Localization integration.

This document is intentionally implementation-oriented. It should be usable as the starting brief for engineering work.

---

## 1. Package identity

### 1.1 Package metadata

```json
{
  "name": "com.redcorp.gpui",
  "displayName": "RedCorp GPUI",
  "version": "0.1.0",
  "unity": "6000.3",
  "description": "Designer-friendly, themeable uGUI framework with design tokens, procedural shapes, reusable styles, and window/navigation helpers.",
  "dependencies": {
    "com.unity.ugui": "2.0.0"
  },
  "samples": [
    {
      "displayName": "GPUI Prefab Templates",
      "description": "Required editable prefab templates for GPUI components.",
      "path": "Samples~/PrefabTemplates"
    }
  ]
}
```

TextMeshPro is required and provided by the Unity uGUI core package from 2.0 onward; do not install the discontinued standalone TMP package. Legacy `UnityEngine.UI.Text` is not supported in v1.

### 1.2 Assemblies

Runtime/editor split:

```text
Runtime/
  RedCorp.GPUI.Runtime.asmdef
Editor/
  RedCorp.GPUI.Editor.asmdef
Integrations/InputSystem/
  RedCorp.GPUI.InputSystem.asmdef
Integrations/Localization/
  RedCorp.GPUI.Localization.asmdef
Samples~/PrefabTemplates/
```

Assemblies:

```text
RedCorp.GPUI.Runtime
RedCorp.GPUI.Editor
RedCorp.GPUI.InputSystem
RedCorp.GPUI.Localization
```

Namespaces:

```text
RedCorp.GPUI.Runtime
RedCorp.GPUI.Editor
RedCorp.GPUI.InputSystem
RedCorp.GPUI.Localization
```

Optional integration assemblies must use asmdef version defines so they compile only when the matching Unity packages are installed.

### 1.3 Runtime asmdef skeleton

```json
{
  "name": "RedCorp.GPUI.Runtime",
  "rootNamespace": "RedCorp.GPUI.Runtime",
  "references": [
    "UnityEngine.UI",
    "Unity.TextMeshPro"
  ],
  "includePlatforms": [],
  "excludePlatforms": [],
  "allowUnsafeCode": false,
  "overrideReferences": false,
  "precompiledReferences": [],
  "autoReferenced": true,
  "defineConstraints": [],
  "versionDefines": [],
  "noEngineReferences": false
}
```

### 1.4 Editor asmdef skeleton

```json
{
  "name": "RedCorp.GPUI.Editor",
  "rootNamespace": "RedCorp.GPUI.Editor",
  "references": [
    "RedCorp.GPUI.Runtime",
    "UnityEngine.UI",
    "Unity.TextMeshPro"
  ],
  "includePlatforms": ["Editor"],
  "excludePlatforms": [],
  "allowUnsafeCode": false,
  "overrideReferences": false,
  "precompiledReferences": [],
  "autoReferenced": true,
  "defineConstraints": [],
  "versionDefines": [],
  "noEngineReferences": false
}
```

### 1.5 Input System (current release candidate)

The earlier standalone integration assembly is superseded. `com.unity.inputsystem` 1.20.1 is a required dependency. The editor uses `Unity.InputSystem` for direct native module creation; runtime controls consume standard uGUI events without owning input actions.

### 1.6 Optional Localization asmdef concept

```json
{
  "name": "RedCorp.GPUI.Localization",
  "rootNamespace": "RedCorp.GPUI.Localization",
  "references": [
    "RedCorp.GPUI.Runtime",
    "Unity.Localization"
  ],
  "includePlatforms": [],
  "excludePlatforms": [],
  "autoReferenced": true,
  "versionDefines": [
    {
      "name": "com.unity.localization",
      "expression": "1.0.0",
      "define": "REDCORP_GPUI_LOCALIZATION"
    }
  ]
}
```

---

## 2. Core package goal

GPUI is a designer-first framework on top of uGUI.

It should serve:

- designers building UI directly inside Unity;
- developers creating reusable UI systems;
- teams translating design-system thinking into Unity UI.

The system should be intuitive for non-programmers:

- no coding knowledge required for authoring;
- no designer-facing string IDs;
- no reflection-based setup;
- object references instead of raw IDs;
- prefab templates instead of automatically generated opaque hierarchies;
- styles and tokens edited through a dedicated UI Toolkit-based Theme/Style Editor.

Core rule:

```text
Theme = token mappings + owned style sub-assets.
Token = cross-theme value identity.
Role = cross-theme style identity.
UiBaseStyle = shared base/template for all concrete styles.
Style = concrete component appearance/behaviour configuration.
Component = authored style/local style + visual slots.
Theme switch = effective style resolution by role + token resolution.
```

---

## 3. Theme model

## 3.1 `UiTheme`

A `UiTheme` is the main design-system asset.

It owns:

- semantic token mappings;
- TMP Style Sheet reference;
- typography role mappings;
- concrete style sub-assets;
- mesh quality / tessellation setting.

Example themes:

```text
InventoryLightTheme
InventoryDarkTheme
PauseMenuTheme
BattleHudTheme
```

A theme can represent a mode, context, screen type, or skin.

## 3.2 Theme-owned styles

Concrete styles are sub-assets inside a `UiTheme`.

Example:

```text
InventoryTheme.asset
  - InventoryPrimaryButtonStyle : ButtonUiStyle
  - InventoryPanelStyle         : PanelUiStyle
  - InventoryHeadingTextStyle   : TextUiStyle
```

Every theme-owned style requires a typed semantic style role.

Example role assets:

```text
PrimaryButtonRole.asset : ButtonStyleRole
DangerButtonRole.asset  : ButtonStyleRole
MainPanelRole.asset     : PanelStyleRole
HeadingTextRole.asset   : TextStyleRole
```

Rules:

- roles are separate shared assets;
- roles are created separately, not during style creation;
- every theme-owned style needs a role;
- one style per typed role per theme;
- duplicate role usage inside one theme is disallowed;
- styles are sub-assets, not loose theme-linked files.

## 3.3 Style resolution

A component stores an authored style reference.

At runtime or in Edit Mode, it calculates its effective style.

Example:

```text
UiButton
  Authored Style: InventoryPrimaryButtonStyle
```

If this button is placed under `PauseMenuTheme`:

```text
1. Read authored style role: PrimaryButtonRole.
2. Search PauseMenuTheme for ButtonUiStyle with PrimaryButtonRole.
3. If found:
   Effective Style = PausePrimaryButtonStyle.
   Tokens resolve through PauseMenuTheme.
4. If not found:
   Effective Style = InventoryPrimaryButtonStyle.
   Tokens resolve through InventoryTheme.
```

Theme switching must never overwrite the serialized authored style reference.

## 3.4 `UiThemeScope`

Theme scopes are placed on a Canvas or UI subtree.

```csharp
using System;
using UnityEngine;
using UnityEngine.Events;

namespace RedCorp.GPUI.Runtime
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Red Corp/Modular General Purpose UI Framework/Theming/Theme Scope")]
    public sealed class UiThemeScope : MonoBehaviour
    {
        [SerializeField] private UiTheme theme;
        [SerializeField] private UnityEvent<UiTheme> onThemeChanged;

        public UiTheme Theme => theme;
        public UnityEvent<UiTheme> OnThemeChanged => onThemeChanged;

        public void SetTheme(UiTheme nextTheme)
        {
            if (theme == nextTheme)
                return;

            theme = nextTheme;
            onThemeChanged?.Invoke(theme);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            onThemeChanged?.Invoke(theme);
        }
#endif
    }
}
```

Theme resolution order:

```text
1. Nearest parent UiThemeScope.
2. Project default UiTheme.
3. Authored style owner theme.
4. Built-in type-specific fallback values.
```

Nested scopes are supported. A local subtree theme replaces the parent theme entirely. It does not inherit missing values from the parent.

Styled components cache their nearest `UiThemeScope` and refresh through theme-change events. They should not repeatedly search the hierarchy during normal updates.

When a scope changes theme:

- child components preserve current runtime state;
- effective style is re-resolved;
- token values are re-resolved;
- affected visuals rebuild;
- layout rebuilds are requested where needed.

---

## 4. Project settings

Use one project-level settings asset:

```csharp
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    public sealed class UiFrameworkProjectSettings : ScriptableObject
    {
        [SerializeField] private UiTheme defaultTheme;
        [SerializeField] private UiTheme editorPreviewTheme;
        [SerializeField] private UiValidationLogLevel validationLogLevel = UiValidationLogLevel.Warning;

        public UiTheme DefaultTheme => defaultTheme;
        public UiTheme EditorPreviewTheme => editorPreviewTheme;
        public UiValidationLogLevel ValidationLogLevel => validationLogLevel;
    }

    public enum UiValidationLogLevel
    {
        None,
        Error,
        Warning,
        Info
    }
}
```

Expose it through:

```text
Edit > Project Settings > Red Corp > Modular General Purpose UI Framework
```

Runtime access should use a preloaded settings asset, not `Resources`.

If no `UiThemeScope` is found, components use the project default theme.

---

## 5. Semantic tokens

Token definitions are separate typed `ScriptableObject` assets shared across themes.

Concrete values are stored inside each `UiTheme`.

## 5.1 V1 token types

```text
UiColorToken
UiGradientToken
UiSpacingToken
UiCornerRadiusToken
UiBorderToken
UiShadowToken
UiSpriteToken
UiMaterialToken
```

Rules:

- all tokens are custom;
- no predefined required tokens;
- no fixed token list;
- no string IDs;
- token references are object references;
- one value mapping per token asset per theme;
- duplicate mappings are disallowed;
- unresolved tokens use built-in type-specific fallbacks.

Fallback examples:

```text
Color       -> mid-grey
Gradient    -> flat fallback color
Spacing     -> 0
Radius      -> 0
Border      -> no border / zero width
Shadow      -> no shadow
Sprite      -> null
Material    -> default uGUI material
```

## 5.2 Token definition base

```csharp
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

    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Tokens/Color Token")]
    public sealed class UiColorToken : UiToken { }

    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Tokens/Gradient Token")]
    public sealed class UiGradientToken : UiToken { }

    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Tokens/Spacing Token")]
    public sealed class UiSpacingToken : UiToken { }

    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Tokens/Corner Radius Token")]
    public sealed class UiCornerRadiusToken : UiToken { }

    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Tokens/Border Token")]
    public sealed class UiBorderToken : UiToken { }

    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Tokens/Shadow Token")]
    public sealed class UiShadowToken : UiToken { }

    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Tokens/Sprite Token")]
    public sealed class UiSpriteToken : UiToken { }

    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Tokens/Material Token")]
    public sealed class UiMaterialToken : UiToken { }
}
```

## 5.3 Token value data

```csharp
using System;
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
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
        public Vector4 value; // x=top-left, y=top-right, z=bottom-right, w=bottom-left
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
}
```

## 5.4 Token fallback values

```csharp
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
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
}
```

## 5.5 Theme token mapping skeleton

```csharp
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Theme")]
    public sealed class UiTheme : ScriptableObject
    {
        [Header("Theme")]
        [SerializeField] private string displayName;

        [Header("Mesh Quality")]
        [Range(1, 48)]
        [SerializeField] private int shapeSegmentCount = 8;

        [Header("Typography")]
        [SerializeField] private TMP_StyleSheet styleSheet;
        [SerializeField] private List<UiTextStyleRoleMapping> textStyleMappings = new();

        [Header("Tokens")]
        [SerializeField] private List<UiColorTokenValue> colorTokens = new();
        [SerializeField] private List<UiGradientTokenValue> gradientTokens = new();
        [SerializeField] private List<UiSpacingTokenValue> spacingTokens = new();
        [SerializeField] private List<UiCornerRadiusTokenValue> cornerRadiusTokens = new();
        [SerializeField] private List<UiBorderTokenValue> borderTokens = new();
        [SerializeField] private List<UiShadowTokenValue> shadowTokens = new();
        [SerializeField] private List<UiSpriteTokenValue> spriteTokens = new();
        [SerializeField] private List<UiMaterialTokenValue> materialTokens = new();

        [Header("Owned Styles")]
        [SerializeField] private List<UiBaseStyle> styles = new();

        public int ShapeSegmentCount => shapeSegmentCount;
        public TMP_StyleSheet StyleSheet => styleSheet;
        public IReadOnlyList<UiBaseStyle> Styles => styles;

        public bool TryGetStyle<TStyle, TRole>(TRole role, out TStyle style)
            where TStyle : UiBaseStyle
            where TRole : UiStyleRole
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
            for (int i = 0; i < colorTokens.Count; i++)
            {
                if (colorTokens[i].token == token)
                {
                    value = colorTokens[i].value;
                    return true;
                }
            }

            value = UiTokenFallbacks.Color;
            return false;
        }

        // Repeat typed TryResolve overloads for every token type.
    }
}
```

---

## 6. Style roles

Style roles are shared typed assets used to match styles across themes.

```csharp
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    public abstract class UiStyleRole : ScriptableObject
    {
        [SerializeField] private string displayName;
        [TextArea]
        [SerializeField] private string description;

        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? name : displayName;
    }

    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Roles/Button Style Role")]
    public sealed class ButtonStyleRole : UiStyleRole { }

    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Roles/Toggle Style Role")]
    public sealed class ToggleStyleRole : UiStyleRole { }

    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Roles/Panel Style Role")]
    public sealed class PanelStyleRole : UiStyleRole { }

    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Roles/Text Style Role")]
    public sealed class TextStyleRole : UiStyleRole { }

    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Roles/Image Style Role")]
    public sealed class ImageStyleRole : UiStyleRole { }

    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Roles/Auto Layout Style Role")]
    public sealed class AutoLayoutStyleRole : UiStyleRole { }
}
```

Roles are created separately from styles. The Theme/Style Editor should not create roles implicitly while creating a style.

---

## 7. Styling modes

Each component supports two styling modes:

```text
Style Asset Mode
- uses a theme-owned style sub-asset;
- participates in role-based theme switching;
- no per-field local overrides.

Local Style Mode
- stores complete local style configuration;
- does not role-swap on theme changes;
- may still use semantic token references;
- theme switching only re-resolves token values.
```

No hybrid per-field overrides in v1.

Inspector/editor actions:

```text
Convert To Local Style
Extract To New Style Asset
```

---

## 8. `UiBaseStyle`

`UiBaseStyle` is the shared base class for all concrete GPUI style assets.

All concrete style types inherit from it:

```text
UiBaseStyle
├── ButtonUiStyle
├── ToggleUiStyle
├── SliderUiStyle
├── ScrollbarUiStyle
├── ProgressBarUiStyle
├── InputFieldUiStyle
├── DropdownUiStyle
├── PanelUiStyle
├── TextUiStyle
├── ImageUiStyle
├── AutoLayoutUiStyle
└── Other future style types
```

`UiBaseStyle` should contain common style data shared by all styled components:

- owner theme reference;
- semantic style role reference foundation;
- visibility transition settings;
- common hidden/show behaviour settings;
- shared validation/editor metadata.

It is also used as the simplest standalone `ScriptableObject` template for creating new styles.

Rules:

- all concrete styles inherit from `UiBaseStyle`;
- `UiBaseStyle` can be used to seed/create new concrete styles;
- values are copied once into the new concrete style;
- `UiBaseStyle` is not a runtime fallback;
- `UiBaseStyle` is not live inheritance between assets;
- `UiBaseStyle` is not assigned directly to runtime components;
- `UiBaseStyle` is not part of theme resolution.

Runtime style resolution stays:

```text
1. Matching role style in active theme.
2. Authored style and its owner theme.
3. Built-in type-specific fallback values.
```

Code skeleton:

```csharp
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    public abstract class UiBaseStyle : ScriptableObject
    {
        [SerializeField] private UiTheme ownerTheme;
        [SerializeField] private UiStyleRole role;
        [SerializeField] private UiVisibilityTransition visibilityTransition;
        [SerializeField] private UiStyleEditorMetadata editorMetadata;

        public UiTheme OwnerTheme => ownerTheme;
        public UiStyleRole Role => role;
        public UiVisibilityTransition VisibilityTransition => visibilityTransition;

#if UNITY_EDITOR
        public void Editor_SetOwnerTheme(UiTheme theme)
        {
            ownerTheme = theme;
        }

        public void Editor_SetRole(UiStyleRole styleRole)
        {
            role = styleRole;
        }
#endif
    }
}
```

Concrete style example:

```csharp
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    public sealed class ButtonUiStyle : UiBaseStyle
    {
        [SerializeField] private UiSelectableTransitionMode interactionTransitionMode;
        [SerializeField] private UiTweenTransition tweenTransition;
        [SerializeField] private UiAnimatorTransition animatorTransition;

        [SerializeField] private ButtonVisualState normal;
        [SerializeField] private ButtonVisualState highlighted;
        [SerializeField] private ButtonVisualState pressed;
        [SerializeField] private ButtonVisualState selected;
        [SerializeField] private ButtonVisualState disabled;

        public ButtonVisualState Normal => normal;
        public ButtonVisualState Highlighted => highlighted;
        public ButtonVisualState Pressed => pressed;
        public ButtonVisualState Selected => selected;
        public ButtonVisualState Disabled => disabled;
    }
}
```

---

## 9. Shape rendering

## 9.1 Uploaded prototype references

The current prototype includes:

```text
GPUIShapeOutlinePlacement.cs
GPUIShapeRect.cs
GPUIShapeSector.cs
```

Prototype features:

- `GPUIShapeOutlinePlacement` already defines `Inside`, `Center`, and `Outside`.
- `GPUIShapeRect` is a procedural `MaskableGraphic` with fill color, per-corner radius, outline support, outline placement, corner segments, and shadow parameters. It builds mesh data in `OnPopulateMesh(VertexHelper)`.
- `GPUIShapeSector` is a procedural `MaskableGraphic` for circular sectors/ring sectors with start angle, arc angle, progress, inner radius, outer radius, and segment count.

## 9.2 Final v1 component name

Preferred final public component:

```text
UiRectShape
```

Prototype name:

```text
GPUIShapeRect
```

Recommendation:

```text
Rename GPUIShapeRect -> UiRectShape.
```

Final base class:

```csharp
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    [RequireComponent(typeof(CanvasRenderer))]
    [AddComponentMenu("Red Corp/Modular General Purpose UI Framework/Graphics/Rect Shape")]
    public sealed class UiRectShape : MaskableGraphic
    {
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            // Generate rounded rect, fill, gradient, sprite fill, outline.
        }
    }
}
```

## 9.3 `UiRectShape` v1 features

Base:

- inherits from `MaskableGraphic`;
- requires `CanvasRenderer`;
- supports uGUI Mask compatibility;
- uses actual generated geometry;
- no shader-only rounded corners.

Geometry:

- rounded rectangle;
- per-corner radii;
- theme-controlled segment count / mesh quality;
- geometry-aware raycast filtering.

Fill:

- solid color;
- linear gradient;
- radial gradient;
- sprite fill;
- sprite fill can combine with color/gradient tint;
- sprite modes: Simple, Sliced/9-sliced, Tiled.

Outline:

- enabled / disabled;
- thickness;
- color;
- placement: Inside / Center / Outside.

Material:

- direct Material reference;
- `UiMaterialToken` reference;
- validation warning for incompatible custom materials.

Tokens:

- color token;
- gradient token;
- corner radius token;
- border token;
- sprite token;
- material token.

No `Image.Type.Filled`-style behaviour in `UiRectShape`. Filled/bar/radial fill behaviour belongs to slider/progress components.

## 9.4 Outline placement

```csharp
namespace RedCorp.GPUI.Runtime
{
    public enum UiShapeOutlinePlacement
    {
        Inside,
        Center,
        Outside
    }
}
```

## 9.5 Shape appearance data

```csharp
using System;
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    public enum UiFillKind
    {
        Solid,
        LinearGradient,
        RadialGradient,
        Sprite
    }

    public enum UiSpriteFillMode
    {
        Simple,
        Sliced,
        Tiled
    }

    [Serializable]
    public struct UiShapeAppearance
    {
        public UiFillKind fillKind;
        public UiColorReference solidColor;
        public UiGradientReference gradient;
        public UiSpriteReference sprite;
        public UiMaterialReference material;
        public UiCornerRadiusReference cornerRadius;
        public UiBorderReference border;
        public UiShadowReference shadow;
        public UiSpriteFillMode spriteFillMode;
        public bool preserveSpriteAspect;
    }
}
```

## 9.6 `UiRectShape` implementation direction

Important design corrections from the prototype:

1. Move from namespace `RedCorp.GPUI` to `RedCorp.GPUI.Runtime`.
2. Rename `GPUIShapeRect` to `UiRectShape`.
3. Move shadow rendering out of the main shape mesh into `UiShadow`.
4. Replace old `GPUIVisualAppearanceData`, `GPUIPalette`, and `GPUIPaletteResolver` references with the new theme/token/style resolver model.
5. Replace local `cornerSegments` source with the active `UiTheme` mesh quality setting.
6. Add sprite fill support: Simple, Sliced, Tiled.
7. Add vertex-color linear/radial gradient support.
8. Add geometry-aware raycast filtering for rounded corners.
9. Preserve uGUI Mask compatibility by keeping the actual rounded shape silhouette as geometry.

## 9.7 Mesh quality

`UiTheme` owns the shared mesh quality setting.

Use a designer-facing segment-count slider:

```csharp
[Range(1, 48)]
[SerializeField] private int shapeSegmentCount = 8;
```

Theme switching can change this value and should trigger mesh rebuilds.

Used for:

- rounded corners;
- radial gradient approximation;
- procedural shadow feathering.

## 9.8 Shadows

The prototype currently renders shadows inside `GPUIShapeRect`. Final v1 should move shadow rendering into a separate companion component.

Final model:

```text
UiRectShape
- main rounded rectangle graphic
- owns/manages generated UiShadow companion

UiShadow
- generated in Edit Mode
- serialized
- hidden from normal designer workflow
- renders outer drop shadow
```

Reason:

```text
If UiRectShape is used as a uGUI Mask shape, shadow geometry inside the same graphic could incorrectly expand the mask silhouette.
```

V1 shadow type:

```text
Outer drop shadow only
```

Shadow properties:

- color;
- opacity;
- offset;
- spread / size;
- softness.

Rendering:

- procedural feathered mesh;
- no blur shader.

`UiShadow` can reuse the prototype approach:

- multiple feather steps;
- inflated rects;
- offset;
- alpha falloff;
- shared segment quality.

`UiShadow` skeleton:

```csharp
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    [RequireComponent(typeof(CanvasRenderer))]
    [AddComponentMenu("")]
    public sealed class UiShadow : MaskableGraphic
    {
        private UiRectShape owner;
        private UiShadowDefinition definition;
        private Vector4 cornerRadius;
        private int segmentCount;

        public void Configure(UiRectShape shape, UiShadowDefinition shadow, Vector4 radii, int segments)
        {
            owner = shape;
            definition = shadow;
            cornerRadius = radii;
            segmentCount = Mathf.Max(1, segments);
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (!definition.Enabled || definition.Color.a <= 0f)
                return;

            // Build feathered rounded rect rings behind owner shape.
        }
    }
}
```

## 9.9 Geometry-aware raycast filtering

`UiRectShape` should ignore pointer hits outside rounded corners.

Skeleton:

```csharp
public override bool Raycast(Vector2 sp, Camera eventCamera)
{
    if (!base.Raycast(sp, eventCamera))
        return false;

    RectTransformUtility.ScreenPointToLocalPointInRectangle(
        rectTransform,
        sp,
        eventCamera,
        out Vector2 localPoint
    );

    Rect rect = GetPixelAdjustedRect();
    Vector4 radii = ClampRadius(rect, resolvedCornerRadius);
    return IsInsideRoundedRect(localPoint, rect, radii);
}
```

## 9.10 `GPUIShapeSector`

`GPUIShapeSector` should not be part of the main v1 rectangular shape promise.

Recommended placement:

```text
V2 / optional:
- UiSectorShape
- radial progress
- circular meters
- pie/ring indicators
```

Possible v1 internal use:

```text
UiProgressBar radial variant
```

Since radial progress is not explicitly required for v1, keep `GPUIShapeSector` as prototype/reference only.

---

## 10. Runtime component list

Foundation components:

```text
UiRectShape
UiShadow
UiPanel
UiText
UiImage
UiAutoLayout
UiLayoutItem
```

Interactive controls:

```text
UiButton
UiToggle
UiSlider
UiScrollbar
UiProgressBar
UiInputField
UiDropdown
```

Window/navigation components:

```text
UiWindow
UiDialog
UiTabs
UiWindowManager
```

Prefab-only composition:

```text
ScrollView
```

Scroll View is a sample prefab using native `ScrollRect`, `UiScrollbar`, `UiPanel`, `UiAutoLayout`, and related components. No custom `UiScrollView` runtime component in v1.

---

## 11. Component inheritance

Behaviour-bearing components inherit native uGUI/TMP controls:

```text
UiButton      : Button
UiToggle      : Toggle
UiSlider      : Slider
UiScrollbar   : Scrollbar
UiInputField  : TMP_InputField
UiDropdown    : TMP_Dropdown
```

Visual/foundation components:

```text
UiRectShape   : MaskableGraphic
UiText        : TextMeshProUGUI
UiImage       : Image
UiAutoLayout  : LayoutGroup
```

Styling/theme/tween logic should be centralized in shared internal systems rather than duplicated inside every component.

---

## 12. Visual slot model

Composed controls expose explicit component/graphic slots.

Example `UiButton`:

```csharp
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    public sealed class UiButton : Button, IUiStyledElement, IUiVisibilityElement
    {
        [Header("GPUI Style")]
        [SerializeField] private UiComponentStyleMode styleMode;
        [SerializeField] private ButtonUiStyle style;
        [SerializeField] private ButtonUiStyle localStyle;

        [Header("Visual Slots")]
        [SerializeField] private Graphic backgroundGraphic;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Graphic icon;

        // Style resolution and transition presenter are intentionally delegated.
    }
}
```

Preferred slot components:

```text
Background -> UiRectShape
Label      -> UiText
Icon       -> UiImage
```

Compatible standard components are allowed:

```text
Graphic
Image
TMP_Text
```

Rules:

- styling applies only compatible properties;
- `UiRectShape` unlocks corners, outline, gradient, shadow, sprite fill;
- standard `Image`/`Graphic` receives limited styling such as color/material;
- editor should include auto-find child slot button;
- validation warns when a style configures a missing slot.

Parent controls own the appearance of their child label/icon slots. Standalone `UiText` / `UiImage` styles apply only when those elements are not controlled by a parent component.

---

## 13. Typography

TextMeshPro is required.

Typography uses TMP Style Sheets in v1.

Each `UiTheme` owns:

- TMP Style Sheet reference;
- `TextStyleRole -> TMP style entry` mappings.

Example:

```text
ButtonLabelTypographyRole -> "ButtonLabel"
HeadingTypographyRole     -> "HeadingLarge"
```

The Theme Editor should show TMP style entries as dropdowns.

## 13.1 `TextUiStyle`

Standalone `UiText` uses a lightweight theme-owned style:

```csharp
using TMPro;
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    public sealed class TextUiStyle : UiBaseStyle
    {
        [SerializeField] private TextStyleRole typographyRole;

        public TextStyleRole TypographyRole => typographyRole;
    }
}
```

It does not duplicate font, size, weight, spacing, color, or formatting fields.

## 13.2 State typography

Composed controls can assign typography roles per state:

```csharp
using System;

namespace RedCorp.GPUI.Runtime
{
    [Serializable]
    public struct UiStateTypographyRoles
    {
        public TextStyleRole defaultRole;
        public TextStyleRole highlightedOverride;
        public TextStyleRole pressedOverride;
        public TextStyleRole selectedOverride;
        public TextStyleRole disabledOverride;
    }
}
```

Typography state changes are instant in v1, even if background/icon visuals tween.

---

## 14. Image styling

Standalone `UiImage` uses:

```csharp
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    public sealed class ImageUiStyle : UiBaseStyle
    {
        [SerializeField] private UiSpriteReference sprite;
        [SerializeField] private UiColorReference tint;
        [SerializeField] private UiMaterialReference material;
        [SerializeField] private bool preserveAspect = true;

        public UiSpriteReference Sprite => sprite;
        public UiColorReference Tint => tint;
        public UiMaterialReference Material => material;
        public bool PreserveAspect => preserveAspect;
    }
}
```

Theme switching can replace icon/art assets through sprite/material tokens.

---

## 15. Interaction states

Interactive controls use native uGUI `Selectable` states:

```text
Normal
Highlighted
Pressed
Selected
Disabled
```

Styles own explicit visual state settings.

Do not rely on uGUI `ColorBlock`, sprite swap, or Animator transitions as the primary styling system.

Transition modes:

```csharp
namespace RedCorp.GPUI.Runtime
{
    public enum UiSelectableTransitionMode
    {
        Instant,
        BuiltInTween,
        AnimatorTrigger
    }
}
```

Only one active mode per transition.

---

## 16. Component-specific states

V1 supports component-specific states.

Examples:

```text
UiToggle:
- On
- Off

UiInputField:
- Normal
- Valid
- Warning
- Error

UiDropdown:
- Open
- Closed
```

State resolution uses layered state composition:

```text
Base component state
-> optional interaction-state overrides
```

Example:

```text
Toggle On + Highlighted
= On base appearance
+ Highlighted overrides where configured
```

This avoids forcing designers to configure every possible state combination manually.

---

## 17. Tween system

V1 includes a built-in dependency-free tween system.

Runtime GC-free requirement applies to tween playback only.

Defaults:

- unscaled time;
- one shared duration per transition;
- one shared `AnimationCurve` per transition;
- per-property enable/disable;
- smooth reversal when interrupted.

Tweenable properties:

- color;
- opacity;
- scale;
- position / slide offset;
- corner radii;
- outline width;
- outline color;
- gradient parameters;
- shadow color;
- shadow offset;
- shadow spread;
- shadow softness;
- sprite tint;
- shape geometry values.

No semantic motion tokens in v1.

## 17.1 Tween transition data

```csharp
using System;
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [Serializable]
    public struct UiTweenTransition
    {
        public float duration;
        public AnimationCurve curve;
        public bool useUnscaledTime;

        public bool animateColor;
        public bool animateOpacity;
        public bool animateScale;
        public bool animatePosition;
        public bool animateCornerRadius;
        public bool animateOutline;
        public bool animateGradient;
        public bool animateShadow;
        public bool animateSpriteTint;
    }
}
```

## 17.2 GC-free tween runtime direction

The tween system should avoid allocations during playback after initialization.

Implementation direction:

- preallocate tween handles or use component-owned tween runners;
- use structs for tween state;
- do not allocate delegates/lambdas per transition;
- do not allocate enumerators/coroutines per tween;
- update through a central runner or component-owned `Update()` loop;
- avoid LINQ;
- avoid boxing;
- avoid per-frame collections.

Skeleton:

```csharp
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    public struct UiTweenState
    {
        public bool active;
        public float elapsed;
        public float duration;
        public AnimationCurve curve;
        public bool useUnscaledTime;
        public float direction; // 1 show/forward, -1 reverse/backward
    }

    public static class UiTweenUtility
    {
        public static float Evaluate01(ref UiTweenState state)
        {
            float t = state.duration <= 0f ? 1f : Mathf.Clamp01(state.elapsed / state.duration);
            return state.curve != null ? state.curve.Evaluate(t) : t;
        }
    }
}
```

---

## 18. Visibility system

All user-facing UI elements implement:

```csharp
namespace RedCorp.GPUI.Runtime
{
    public interface IUiVisibilityElement
    {
        bool IsVisible { get; }
        void Show();
        void Hide();
        void SetVisible(bool visible);
    }
}
```

Visibility transitions are defined in styles.

Modes:

```text
Instant
Built-in Tween
Animator Trigger
```

Built-in visibility tween can combine:

```text
Fade
Scale
Slide Offset
```

Rules:

- no GameObject deactivation;
- `CanvasGroup` is automatically added/serialized in Edit Mode;
- hidden elements become non-interactable immediately when `Hide()` begins;
- hidden elements are excluded from controller/keyboard navigation;
- `Hide()` collapses from layout after built-in tween completes;
- `Show()` re-enters layout before the show animation begins;
- layout reflow is instant in v1;
- child independent visibility state is preserved when parent hides/shows.

Animator Trigger visibility mode:

- separate Show and Hide triggers;
- mid-transition reversal depends on designer Animator setup;
- Hide collapses layout immediately in v1.

Animator completion callbacks are v2.

Each component has an instance-level:

```csharp
[SerializeField] private bool hidden;
```

This initializes the component hidden/collapsed immediately without playing a hide transition.

---

## 19. Auto layout

## 19.1 `UiAutoLayout`

```text
UiAutoLayout : LayoutGroup
```

Designer-facing layout component built on uGUI’s layout pipeline.

V1 features:

- horizontal / vertical direction;
- wrapping;
- gap;
- padding;
- alignment;
- cross-axis alignment;
- nested layouts;
- token-backed gap/padding;
- same Local Style / Style Asset workflow as other components.

Layout direction and wrapping are not semantic tokens. They live in `AutoLayoutUiStyle`.

Skeleton:

```csharp
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    public sealed class UiAutoLayout : LayoutGroup, IUiStyledElement, IUiVisibilityElement
    {
        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();
            // Calculate rows/columns and preferred sizes.
        }

        public override void CalculateLayoutInputVertical()
        {
            // Calculate vertical size based on wrapping.
        }

        public override void SetLayoutHorizontal()
        {
            // Position children on horizontal axis.
        }

        public override void SetLayoutVertical()
        {
            // Position children on vertical axis.
        }
    }
}
```

## 19.2 `UiLayoutItem`

```text
UiLayoutItem : MonoBehaviour, ILayoutElement
```

Per-axis sizing modes:

```text
Hug Content
Fixed
Fill
```

Options:

- fill weight;
- optional min size;
- optional max size.

Standard `LayoutElement` remains compatible, but validation should warn if both `UiLayoutItem` and `LayoutElement` are used on the same object.

Skeleton:

```csharp
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    public enum UiLayoutSizeMode
    {
        HugContent,
        Fixed,
        Fill
    }

    public sealed class UiLayoutItem : MonoBehaviour, ILayoutElement
    {
        [SerializeField] private UiLayoutSizeMode widthMode;
        [SerializeField] private UiLayoutSizeMode heightMode;
        [SerializeField] private float fixedWidth;
        [SerializeField] private float fixedHeight;
        [SerializeField] private float fillWeightWidth = 1f;
        [SerializeField] private float fillWeightHeight = 1f;

        public float minWidth => widthMode == UiLayoutSizeMode.Fixed ? fixedWidth : -1f;
        public float preferredWidth => widthMode == UiLayoutSizeMode.Fixed ? fixedWidth : -1f;
        public float flexibleWidth => widthMode == UiLayoutSizeMode.Fill ? fillWeightWidth : -1f;

        public float minHeight => heightMode == UiLayoutSizeMode.Fixed ? fixedHeight : -1f;
        public float preferredHeight => heightMode == UiLayoutSizeMode.Fixed ? fixedHeight : -1f;
        public float flexibleHeight => heightMode == UiLayoutSizeMode.Fill ? fillWeightHeight : -1f;

        public int layoutPriority => 1;

        public void CalculateLayoutInputHorizontal() { }
        public void CalculateLayoutInputVertical() { }
    }
}
```

---

## 20. Panel

`UiPanel` is the styling/control component for panels.

It does not generate mesh itself.

It uses an optional `Background Graphic` slot, preferably `UiRectShape`.

Typical hierarchy:

```text
Panel
- UiPanel
- UiRectShape
- UiAutoLayout optional
```

---

## 21. Main controls

## 21.1 `UiButton`

Prefab template:

```text
UiButton.prefab
- UiButton
- Background : UiRectShape
- Icon       : UiImage
- Label      : UiText
```

Button style controls:

- background slot;
- icon slot;
- label typography role;
- interaction states;
- transition mode;
- visibility transition.

## 21.2 `UiToggle`

V1 visual variants through prefab templates:

- Checkbox;
- Radio Button;
- Switch.

Radio buttons use native `ToggleGroup`.

## 21.3 `UiSlider`, `UiScrollbar`, `UiProgressBar`

Shared visual slot model:

- Background / Track;
- Fill;
- Optional Handle.

Each has its own style type and behaviour.

`UiProgressBar` supports:

- determinate normalized value;
- indeterminate/loading animation.

## 21.4 `UiInputField`

```text
UiInputField : TMP_InputField
```

Prefab includes:

- Background;
- Label;
- Placeholder;
- Input Text;
- Optional Validation Message.

Validation states:

```text
Normal
Valid
Warning
Error
```

Validation can be:

- built in;
- externally driven;
- event-driven.

Validation execution modes:

- On Value Changed;
- On End Edit;
- On Submit;
- Manual Only.

Validation rules:

```text
UiValidationRule : ScriptableObject
```

Built-in rules:

- Required;
- Min/Max Length;
- Numeric Range;
- Pattern/Regex;
- Email Format;
- Password Requirements.

Removed from v1:

```text
Match Another Field
```

Rules:

- first failed rule wins;
- validation message can show first failed rule message;
- message display can be disabled;
- each rule has default message;
- optional localized message through Localization integration.

Validation rule skeleton:

```csharp
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    public abstract class UiValidationRule : ScriptableObject
    {
        [SerializeField] private string defaultMessage;

        public string DefaultMessage => defaultMessage;

        public abstract bool IsValid(string value);
    }

    [CreateAssetMenu(menuName = "Red Corp/Modular General Purpose UI Framework/Validation/Required")]
    public sealed class RequiredValidationRule : UiValidationRule
    {
        public override bool IsValid(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }
    }
}
```

## 21.5 `UiDropdown`

```text
UiDropdown : TMP_Dropdown
```

V1:

- single select only;
- inline options only.

V2:

- multi-select.

Prefab structure:

```text
UiDropdown.prefab
- UiDropdown
- Caption Background : UiRectShape
- Caption Label      : UiText
- Arrow Icon         : UiImage
- Template
  - List Background  : UiRectShape
  - Viewport / Mask
    - Content : UiAutoLayout
      - Item : UiToggle
```

Dropdown items use `UiToggle` / `ToggleUiStyle`.

---

## 22. Windows and navigation

## 22.1 `UiWindow`

Behaviour-only window component.

Visuals are composed from child GPUI components.

```csharp
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace RedCorp.GPUI.Runtime
{
    public enum UiWindowMode
    {
        FullScreen,
        Overlay,
        ModalOverlay
    }

    public class UiWindow : MonoBehaviour, IUiVisibilityElement
    {
        [SerializeField] private UiWindowMode mode = UiWindowMode.FullScreen;
        [SerializeField] private bool closeOnBack = true;
        [SerializeField] private GameObject initialSelected;
        [SerializeField] private UnityEvent onOpened;
        [SerializeField] private UnityEvent onClosed;

        private GameObject previousSelected;

        public UiWindowMode Mode => mode;
        public bool CloseOnBack => closeOnBack;
        public bool IsVisible { get; private set; }

        public virtual void Show()
        {
            previousSelected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            IsVisible = true;
            if (EventSystem.current != null && initialSelected != null)
                EventSystem.current.SetSelectedGameObject(initialSelected);
            onOpened?.Invoke();
        }

        public virtual void Hide()
        {
            IsVisible = false;
            if (EventSystem.current != null && previousSelected != null)
                EventSystem.current.SetSelectedGameObject(previousSelected);
            onClosed?.Invoke();
        }

        public void SetVisible(bool visible)
        {
            if (visible) Show();
            else Hide();
        }
    }
}
```

## 22.2 `UiDialog`

```text
UiDialog : UiWindow
```

Adds modal-specific behaviour:

- backdrop;
- close on backdrop click;
- close on cancel/back;
- focus capture;
- blocks interaction below.

Dialogs default to `ModalOverlay`.

## 22.3 `UiWindowManager`

Designer-assigned window list.

```csharp
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace RedCorp.GPUI.Runtime
{
    public sealed class UiWindowManager : MonoBehaviour
    {
        [SerializeField] private List<UiWindow> windows = new();
        [SerializeField] private UiWindow initialWindow;
        [SerializeField] private UnityEvent<UiWindow> onWindowOpened;
        [SerializeField] private UnityEvent<UiWindow> onWindowClosed;

        private readonly List<UiWindow> stack = new(16);

        private void Start()
        {
            if (initialWindow != null)
                OpenWindow(initialWindow);
        }

        public void OpenWindow(UiWindow window)
        {
            if (window == null || !windows.Contains(window))
                return;

            int existingIndex = stack.IndexOf(window);
            if (existingIndex >= 0)
            {
                CloseAbove(existingIndex);
                window.Show();
                return;
            }

            if (window.Mode == UiWindowMode.FullScreen)
            {
                CloseActiveOverlays();
                UiWindow currentFullScreen = FindTopFullScreen();
                if (currentFullScreen != null)
                    currentFullScreen.Hide();
            }

            stack.Add(window);
            window.Show();
            onWindowOpened?.Invoke(window);
        }

        public void Back()
        {
            if (stack.Count == 0)
                return;

            UiWindow top = stack[stack.Count - 1];
            if (!top.CloseOnBack)
                return;

            CloseTopWindow();
        }

        public void CloseTopWindow()
        {
            if (stack.Count == 0)
                return;

            UiWindow top = stack[stack.Count - 1];
            stack.RemoveAt(stack.Count - 1);
            top.Hide();
            onWindowClosed?.Invoke(top);

            UiWindow nextFullScreen = FindTopFullScreen();
            if (nextFullScreen != null && !nextFullScreen.IsVisible)
                nextFullScreen.Show();
        }

        private void CloseAbove(int index)
        {
            for (int i = stack.Count - 1; i > index; i--)
                CloseTopWindow();
        }

        private void CloseActiveOverlays()
        {
            for (int i = stack.Count - 1; i >= 0; i--)
            {
                if (stack[i].Mode == UiWindowMode.FullScreen)
                    break;
                CloseTopWindow();
            }
        }

        private UiWindow FindTopFullScreen()
        {
            for (int i = stack.Count - 1; i >= 0; i--)
            {
                if (stack[i].Mode == UiWindowMode.FullScreen)
                    return stack[i];
            }
            return null;
        }
    }
}
```

Rules:

- stack-based navigation;
- no runtime prefab instantiation in v1;
- windows are pre-instantiated and assigned by designers;
- optional root window starts at bottom of stack;
- no root means empty stack until `OpenWindow` is called;
- opening a window already in stack removes/closes all windows above it;
- full-screen window hides previous full-screen window but keeps it in stack;
- overlays stack individually;
- Back closes overlays first, then returns through full-screen windows;
- opening a new full-screen window closes active overlays/modals above current screen.

Back input:

- public `Back()` method;
- historical Input System integration-module proposal (superseded by the mandatory native module).

---

## 23. Tabs

`UiTabs` is a thin runtime controller plus editable prefab template.

```csharp
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    [Serializable]
    public struct UiTabEntry
    {
        public Selectable header;
        public GameObject page;
    }

    public sealed class UiTabs : MonoBehaviour
    {
        [SerializeField] private List<UiTabEntry> tabs = new();
        [SerializeField] private int initialIndex;
        [SerializeField] private UnityEvent<int> onTabChanged;

        private int currentIndex = -1;

        private void Start()
        {
            SelectTab(initialIndex);
        }

        public void SelectTab(int index)
        {
            if (index < 0 || index >= tabs.Count || currentIndex == index)
                return;

            for (int i = 0; i < tabs.Count; i++)
            {
                if (tabs[i].page != null)
                    tabs[i].page.SetActive(i == index);
            }

            currentIndex = index;
            onTabChanged?.Invoke(index);
        }
    }
}
```

Use `UiToggle` for tab headers.

---

## 24. CSS variable importer

Editor-only one-time import tool for v1.

Purpose:

```text
CSS variables -> token assets + UiTheme token mappings
```

Supported:

- create new typed token assets;
- import into new `UiTheme`;
- import into existing selected `UiTheme`;
- manually assign token type per CSS variable before import.

Supported parsing:

- colors;
- pixel values for spacing/radius/border width;
- linear gradients;
- radial gradients;
- border definitions;
- box-shadow values.

Manual Unity assignment:

- Sprite/Icon tokens;
- Material tokens.

CSS aliases:

```css
--button-bg: var(--surface-interactive);
```

Supported if the referenced value can be resolved from the root section.

Unresolved or circular aliases:

- skipped;
- import warning shown.

Not v1:

- reimport mapping;
- live Figma sync;
- generic CSS component/style generation.

---

## 25. Theme / Style Editor

UI Toolkit-based editor window.

Layout:

```text
Left panel:
- Themes
  - Token mappings
  - Typography mappings
  - Owned style sub-assets
- Style role assets
- Token assets, if useful

Center panel:
- selected object settings

Right panel:
- approximate preview
```

Preview:

- pure UI Toolkit;
- no scene GameObjects;
- approximate, not pixel-perfect;
- side-by-side component state previews;
- button states visible next to each other;
- Show/Hide preview not required.

Main workflows:

- create theme;
- duplicate theme;
- create style sub-asset inside theme;
- duplicate style;
- assign typed role;
- edit token mappings;
- edit typography mappings;
- edit style states;
- validate theme/style consistency;
- import CSS variables.

Validation:

- duplicate token mappings disallowed;
- duplicate style roles within one theme disallowed;
- style without role disallowed;
- style registered under wrong owner theme flagged;
- component style slot missing on prefab flagged;
- wrong style type assigned flagged;
- incompatible material warning.

Standard Inspector:

- simple fallback only;
- built-in serialized fields;
- main authoring happens in Theme/Style Editor.

Live Edit Mode updates:

- scene/prefab components update when theme/style/token changes;
- Theme Editor triggers refresh for active `UiThemeScope`s using edited theme.

---

## 26. Hierarchy creation menu

Provide creation actions:

```text
GameObject > UI > Red Corp > Modular General Purpose UI Framework > Button
GameObject > UI > Red Corp > Modular General Purpose UI Framework > Panel
GameObject > UI > Red Corp > Modular General Purpose UI Framework > Toggle
GameObject > UI > Red Corp > Modular General Purpose UI Framework > Input Field
GameObject > UI > Red Corp > Modular General Purpose UI Framework > Dropdown
GameObject > UI > Red Corp > Modular General Purpose UI Framework > Dialog
GameObject > UI > Red Corp > Modular General Purpose UI Framework > Tabs
GameObject > UI > Red Corp > Modular General Purpose UI Framework > Auto Layout
```

These instantiate imported UPM Sample prefab templates.

They work after templates are imported.

The creation flow should prompt/select an initial theme-owned style where relevant.

---

## 27. UPM samples/templates

The package ships required prefab templates through UPM Samples.

Needed templates:

```text
Button
Panel
Text
Image/Icon
Checkbox Toggle
Radio Toggle
Switch Toggle
Slider
Scrollbar
Progress Bar
Input Field
Dropdown
Dialog
Tabs
Scroll View
Auto Layout Container
Window Manager setup
```

The team handles showcase/demo scenes separately.

---

## 28. Canvas/render-mode support

V1 supports all native Canvas render modes:

```text
Screen Space Overlay
Screen Space Camera
World Space
```

No `UiSafeArea` component in v1.

No breakpoint/responsive style system planned.

---

## 29. V2 notes

Reserved for later:

- non-rectangular primitives;
- `UiSectorShape` / radial progress, if not included earlier;
- toasts;
- badges;
- animated theme transitions;
- skeleton/loading transition ideas;
- conversion tools for existing uGUI/TMP hierarchies;
- Animator visibility completion callbacks;
- dropdown multi-select.

---

# 30. Sprint plan

The sprint plan assumes short implementation cycles with clear deliverables and acceptance criteria. Each sprint should end with a usable package state, even if incomplete.

## Sprint 0 — Repository and package bootstrap

Goal: create the package shell and enforce the correct structure before writing feature code.

Tasks:

1. Create package folder.
2. Add `package.json`.
3. Create Runtime, Editor, Integration, Tests, Samples folders.
4. Add asmdefs.
5. Add root namespaces.
6. Add initial README.
7. Add changelog.
8. Add license placeholder.
9. Add sample import folder.
10. Create empty template sample group.

Suggested structure:

```text
com.redcorp.gpui/
  package.json
  README.md
  CHANGELOG.md
  LICENSE.md
  Runtime/
    RedCorp.GPUI.Runtime.asmdef
  Editor/
    RedCorp.GPUI.Editor.asmdef
  Integrations/
    InputSystem/
      RedCorp.GPUI.InputSystem.asmdef
    Localization/
      RedCorp.GPUI.Localization.asmdef
  Samples~/
    PrefabTemplates/
  Tests/
    Runtime/
    Editor/
```

Acceptance criteria:

- Package imports into Unity 6.3+ without compile errors.
- Runtime and Editor assemblies compile separately.
- Optional assemblies do not break if optional packages are absent.
- Package appears in Package Manager as `RedCorp GPUI`.

---

## Sprint 1 — Theme, tokens, roles, and base style model

Goal: implement the data foundation.

Tasks:

1. Implement `UiToken` base class.
2. Implement all v1 token definition types.
3. Implement token value structs.
4. Implement `UiTheme`.
5. Implement `UiStyleRole` base class.
6. Implement typed style-role assets.
7. Implement `UiBaseStyle`.
8. Implement initial concrete style classes:
   - `PanelUiStyle`
   - `TextUiStyle`
   - `ImageUiStyle`
   - `ButtonUiStyle`
9. Implement duplicate-token validation methods.
10. Implement duplicate-style-role validation methods.

Acceptance criteria:

- Designers can create token assets.
- Designers can create a `UiTheme`.
- A theme can store typed token mappings.
- A theme can own style sub-assets.
- A style has an owner theme reference and a role reference.
- Duplicate token mappings can be detected.
- Duplicate style roles within a theme can be detected.

---

## Sprint 2 — Project settings and theme scope

Goal: make themes resolvable in scenes and globally.

Tasks:

1. Implement `UiFrameworkProjectSettings`.
2. Implement project settings provider in Editor.
3. Implement preloaded asset registration helper.
4. Implement `UiThemeScope`.
5. Implement nearest-scope caching helper.
6. Implement global theme fallback lookup.
7. Implement simple refresh-event pipeline.

Acceptance criteria:

- Project default theme can be assigned in Project Settings.
- `UiThemeScope` can be placed on a UI subtree.
- Components can find nearest scope once and cache it.
- Calling `SetTheme` invokes refresh events.
- No `Resources` path loading is required.

---

## Sprint 3 — Style resolution and styled element foundation

Goal: make components resolve authored/local/effective styles correctly.

Tasks:

1. Implement `UiComponentStyleMode`.
2. Implement `IUiStyledElement`.
3. Implement `UiStyleResolver`.
4. Implement style resolution by role.
5. Implement local style token re-resolution.
6. Implement effective style caching.
7. Implement Edit Mode refresh hooks.

Skeleton:

```csharp
namespace RedCorp.GPUI.Runtime
{
    public enum UiComponentStyleMode
    {
        StyleAsset,
        LocalStyle
    }

    public interface IUiStyledElement
    {
        void RefreshStyle();
        void RefreshThemeScope();
    }

    public static class UiStyleResolver
    {
        public static TStyle ResolveEffectiveStyle<TStyle>(TStyle authoredStyle, UiTheme activeTheme)
            where TStyle : UiBaseStyle
        {
            if (authoredStyle == null)
                return null;

            if (activeTheme != null && authoredStyle.Role != null)
            {
                if (activeTheme.TryGetStyle<TStyle, UiStyleRole>(authoredStyle.Role, out TStyle themedStyle))
                    return themedStyle;
            }

            return authoredStyle;
        }
    }
}
```

Acceptance criteria:

- A component keeps its authored style reference.
- Active theme can replace the effective style by matching role.
- Missing matching style falls back to authored style.
- Local style mode does not role-swap.
- Token fallback values are used for unresolved tokens.

---

## Sprint 4 — Shape rendering baseline

Goal: adapt the uploaded `GPUIShapeRect` prototype into the final `UiRectShape` baseline.

Tasks:

1. Rename/adapt `GPUIShapeRect` to `UiRectShape`.
2. Move namespace to `RedCorp.GPUI.Runtime`.
3. Rename `GPUIShapeOutlinePlacement` to `UiShapeOutlinePlacement`.
4. Keep actual geometry generation.
5. Preserve per-corner radii.
6. Preserve inside/center/outside outline placement.
7. Remove old palette/appearance dependencies.
8. Add theme mesh-quality usage.
9. Add editor validation and `SetVerticesDirty()`.
10. Add geometry-aware raycast filtering.

Acceptance criteria:

- `UiRectShape` renders a rounded rectangle.
- Per-corner radii work.
- Outline inside/center/outside works.
- Mesh rebuilds when style/theme changes.
- Parent uGUI `Mask` clips children to the rounded geometry.
- Raycast ignores rounded-off corners.

---

## Sprint 5 — Shadow companion

Goal: split shadow rendering into `UiShadow`.

Tasks:

1. Implement `UiShadow : MaskableGraphic`.
2. Move/adapt prototype shadow logic.
3. Implement generated companion creation.
4. Ensure companion is serialized in Edit Mode.
5. Hide companion from normal designer workflow.
6. Rebuild shadow when owner shape/theme changes.
7. Use theme mesh-quality setting.

Acceptance criteria:

- `UiRectShape` can automatically create/manage `UiShadow`.
- Shadow is separate from the maskable main shape.
- Shadow supports color, opacity, offset, spread, softness.
- Shadow uses procedural feathered mesh.
- No blur shader is required.

---

## Sprint 6 — Advanced fill support

Goal: complete v1 fill support for `UiRectShape`.

Tasks:

1. Add solid fill references.
2. Add linear gradient data.
3. Add radial gradient data.
4. Add sprite fill data.
5. Add Simple/Sliced/Tiled sprite fill modes.
6. Add sprite token resolution.
7. Add material token resolution.
8. Add tint/modulation between sprite and color/gradient.
9. Add material compatibility validation.

Acceptance criteria:

- Shape can render solid fill.
- Shape can render linear gradient with vertex colors.
- Shape can approximate radial gradient with vertices.
- Shape can render simple sprite fill.
- Shape can render sliced sprite fill.
- Shape can render tiled sprite fill.
- Sprite can be direct reference or token reference.
- Material can be direct reference or token reference.

---

## Sprint 7 — Visibility and CanvasGroup management

Goal: implement shared visibility behaviour.

Tasks:

1. Implement `IUiVisibilityElement`.
2. Implement `UiVisibilityController`.
3. Auto-add/serialize `CanvasGroup` in Edit Mode.
4. Implement `Hidden` initial state.
5. Implement instant show/hide.
6. Implement layout collapse hooks.
7. Implement non-interactable-on-hide-start behaviour.
8. Ensure child independent visibility state is preserved.

Acceptance criteria:

- Any styled component can call `Show()` / `Hide()`.
- GameObject is not deactivated.
- CanvasGroup controls opacity/interactability/raycast blocking.
- Hidden elements collapse from layout.
- Initial `Hidden` bool applies without playing transition.

---

## Sprint 8 — Built-in tween runtime

Goal: implement the dependency-free tween system.

Tasks:

1. Implement tween state structs.
2. Implement component-owned tween runner or central runner.
3. Avoid allocations during tween playback.
4. Implement unscaled time default.
5. Implement one duration + one curve per transition.
6. Implement smooth reversal.
7. Implement property enable/disable flags.
8. Implement tween application for opacity/scale/position.
9. Add shape geometry tween hooks.
10. Add shadow/outline/gradient tween hooks.

Acceptance criteria:

- Built-in tweens run without per-transition runtime GC after initialization.
- Fade/scale/slide can combine.
- Show/Hide can reverse mid-transition.
- Shape visual properties can tween.
- UI continues animating when `Time.timeScale == 0`.

---

## Sprint 9 — Base visual components

Goal: implement the non-interactive components.

Tasks:

1. Implement `UiPanel`.
2. Implement `UiText`.
3. Implement `UiImage`.
4. Implement style/local-style modes.
5. Implement visual slot compatibility rules.
6. Implement TMP style-role application.
7. Implement image sprite/tint/material token application.
8. Implement editor auto-find slots where useful.

Acceptance criteria:

- `UiPanel` styles an optional background graphic.
- `UiText` uses `TextUiStyle` and TMP style-role mapping.
- `UiImage` uses direct or token sprite/tint/material.
- Theme switching updates effective styles/tokens.
- Standard compatible `Graphic`/`TMP_Text` slots receive limited styling.

---

## Sprint 10 — `UiButton`

Goal: implement the first complete interactive styled control.

Tasks:

1. Implement `UiButton : Button`.
2. Expose background/label/icon slots.
3. Override `DoStateTransition`.
4. Apply style states.
5. Implement Instant/Built-in Tween/Animator Trigger modes.
6. Implement typography role per state.
7. Implement validation for missing slots.
8. Build sample prefab template.

Acceptance criteria:

- Button uses native click/navigation/events.
- Button style controls background/icon/label.
- Normal/Highlighted/Pressed/Selected/Disabled states work.
- Typography role switches instantly.
- Visual properties tween if enabled.
- Sample prefab works after UPM sample import.

---

## Sprint 11 — Auto layout

Goal: implement layout foundation.

Tasks:

1. Implement `UiAutoLayout : LayoutGroup`.
2. Add horizontal/vertical direction.
3. Add wrapping.
4. Add gap/padding.
5. Add alignment/cross-axis alignment.
6. Add token-backed gap/padding.
7. Implement nested layout support.
8. Implement `UiLayoutItem`.
9. Add validation for `LayoutElement` conflicts.

Acceptance criteria:

- Horizontal layout works.
- Vertical layout works.
- Wrapping works.
- Nested layouts work.
- `UiLayoutItem` supports Hug/Fixed/Fill.
- Hidden/collapsed children are excluded.
- Layout reflow happens instantly in v1.

---

## Sprint 12 — Remaining controls

Goal: implement the rest of the interactive component set.

Tasks:

1. Implement `UiToggle`.
2. Implement checkbox/radio/switch templates.
3. Implement `UiSlider`.
4. Implement `UiScrollbar`.
5. Implement `UiProgressBar`.
6. Implement determinate progress.
7. Implement indeterminate loading animation.
8. Implement `UiInputField`.
9. Implement validation states.
10. Implement validation rules.
11. Implement `UiDropdown`.
12. Implement single-select inline options.

Acceptance criteria:

- Toggle On/Off state layering works.
- Radio buttons use `ToggleGroup`.
- Slider/Scrollbar/ProgressBar use Track/Fill/Handle slots.
- InputField validation states work.
- First failed validation rule wins.
- Dropdown uses TMP_Dropdown behaviour and styled template hierarchy.

---

## Sprint 13 — Windows, dialogs, tabs

Goal: implement UI navigation behaviour.

Tasks:

1. Implement `UiWindow`.
2. Implement `UiDialog : UiWindow`.
3. Implement `UiWindowManager`.
4. Implement stack navigation.
5. Implement full-screen/overlay/modal modes.
6. Implement focus capture/restore.
7. Implement `Back()`.
8. Implement `UiTabs`.
9. Build sample templates.

Acceptance criteria:

- Root window can be optional.
- Empty stack is valid.
- Full-screen windows hide previous full-screen windows.
- Overlays stack individually.
- Back closes overlays first.
- Opening a new full-screen window closes overlays.
- Dialog captures/restores focus.
- Tabs switch pages.

---

## Sprint 14 — Theme/Style Editor v1

Goal: provide the main authoring workflow.

Tasks:

1. Create UI Toolkit editor window.
2. Implement three-panel layout.
3. Implement theme list.
4. Implement token mapping editor.
5. Implement typography mapping editor.
6. Implement style sub-asset list.
7. Implement create style.
8. Implement duplicate style.
9. Implement duplicate theme.
10. Implement style-role assignment UI.
11. Implement approximate UI Toolkit previews.
12. Implement side-by-side state preview for button.
13. Implement validation panel.

Acceptance criteria:

- Designers can create/edit themes through editor window.
- Designers can create/edit theme-owned styles.
- Duplicate theme copies token mappings and style sub-assets.
- Preview shows approximate selected style/theme.
- Validation errors are visible.
- Standard Inspector remains a simple fallback only.

---

## Sprint 15 — CSS variable importer

Goal: implement one-time token import.

Tasks:

1. Create CSS import editor window.
2. Parse `:root` variables.
3. Resolve aliases in root section.
4. Detect unresolved aliases.
5. Detect circular aliases.
6. Let designers assign token type per variable.
7. Create new typed token assets.
8. Import into new theme.
9. Import into existing selected theme.
10. Parse supported value types.

Acceptance criteria:

- CSS variables can become token assets.
- Values can be mapped into a theme.
- New and existing theme workflows work.
- Colors, px values, gradients, borders, shadows parse.
- Sprite/material tokens remain manual.
- Unresolved/circular aliases are skipped with warnings.

---

## Sprint 16 — Hierarchy creation menus and prefab templates

Goal: make designer creation workflow usable.

Tasks:

1. Add GameObject menu items.
2. Check whether required samples are imported.
3. Instantiate sample prefab templates.
4. Prompt/select initial style where relevant.
5. Build required prefab templates.
6. Add template README.

Required templates:

```text
Button
Panel
Text
Image/Icon
Checkbox Toggle
Radio Toggle
Switch Toggle
Slider
Scrollbar
Progress Bar
Input Field
Dropdown
Dialog
Tabs
Scroll View
Auto Layout Container
Window Manager setup
```

Acceptance criteria:

- Menu items appear under `GameObject > UI > Red Corp > Modular General Purpose UI Framework`.
- Menu items instantiate imported templates.
- Missing samples produce clear message.
- Templates contain correct component slots.
- Templates are editable by designers.

---

## Sprint 17 — Historical Input System bridge (superseded)

The implemented release candidate uses a mandatory Input System package dependency, a native InputSystemUIInputModule on the owning EventSystem, and native uGUI event handlers in GPUI controls. No separate optional Input System assembly or global window manager is required.

---

## Sprint 18 — Optional Localization bridge

Goal: allow validation messages and labels to use Localization package where installed.

Tasks:

1. Add localized validation message support.
2. Add localized text helper for `UiText`.
3. Add optional localized dropdown option label helper if needed.
4. Compile only when Localization package is present.

Acceptance criteria:

- Base package compiles without Localization.
- Validation rules can expose localized messages through optional integration.
- No hard dependency is created.

---

## Sprint 19 — Testing, validation, and docs

Goal: stabilize package before first release.

Tasks:

1. Add edit-mode tests for token resolution.
2. Add edit-mode tests for style resolution.
3. Add tests for duplicate validation.
4. Add tests for window stack behaviour.
5. Add tests for validation rules.
6. Add docs.
7. Add troubleshooting guide.
8. Add authoring workflow guide.
9. Add component reference.
10. Add migration notes for future versions.

Acceptance criteria:

- Core systems have automated tests.
- Package imports cleanly into a fresh Unity 6.3 project.
- Samples import cleanly.
- Main authoring workflows are documented.
- Known v2 items are documented as future scope.

---

# 31. V1 implementation priorities

Highest-risk areas:

1. `UiRectShape` complexity.
2. GC-free tween playback across many visual properties.
3. Theme/style editor complexity.
4. Edit Mode live refresh.
5. Dropdown/InputField hierarchy styling.
6. Window/focus stack behaviour.

Recommended MVP order:

```text
1. Theme/token/style resolver
2. UiBaseStyle + style role/type model
3. UiRectShape + UiShadow
4. UiPanel + UiText + UiImage
5. UiButton
6. Tween/visibility system
7. UiAutoLayout
8. Remaining controls
9. Windows/navigation
10. Editor tooling polish
```

---

# 32. V2 backlog

Reserved for later:

- non-rectangular primitives;
- `UiSectorShape` / radial progress if not included earlier;
- toasts;
- badges;
- animated theme transitions;
- skeleton/loading transition ideas;
- conversion tools for existing uGUI/TMP hierarchies;
- Animator visibility completion callbacks;
- dropdown multi-select;
- direct Figma sync;
- reimport mappings for CSS variable importer.

---

# 33. Non-goals for v1

V1 should not include:

- legacy `UnityEngine.UI.Text` support;
- breakpoint/responsive style system;
- `UiSafeArea`;
- direct Figma sync;
- generic CSS component/style generation;
- automatic conversion of existing uGUI hierarchies;
- runtime window prefab instantiation / Addressables window loading;
- soft mask / anti-aliased rounded mask system;
- shader-based blur shadows;
- motion tokens;
- live cascading base-style inheritance.

---

# 34. Final engineering direction

The package should be implemented around a strict separation of concerns:

```text
UiTheme
  Owns token mappings, TMP style mappings, mesh quality, and concrete style sub-assets.

UiToken
  Defines semantic value identity through typed ScriptableObject assets.

UiStyleRole
  Defines semantic component-style identity through typed ScriptableObject assets.

UiBaseStyle
  Base class and creation template for concrete style assets.

Concrete style
  Defines appearance, visibility transition, interaction state data, and component-specific state data.

Styled component
  Stores authored style or local style, references visual slots, resolves effective style, applies visuals.

UiThemeScope
  Defines local active theme for a subtree and triggers refresh events.

UiRectShape
  Owns procedural rounded-rectangle rendering.

UiShadow
  Owns procedural outer shadow rendering.

UiWindowManager
  Owns stack-based navigation.
```

The package should stay designer-friendly first, while leaving enough extension seams for developers to add custom components, validation rules, styles, and optional integrations.
