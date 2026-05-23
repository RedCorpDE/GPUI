# GPUI — Greenfield Master Plan
## Designer-First, Extensible UGUI/TMP Framework for Unity 6

**Status:** Canonical greenfield specification
**Package:** GPUI — General Purpose User Interface
**Proposed ID:** `com.redcorp.gpui`
**Initial runtime target:** Unity 6.x, UGUI + TextMeshPro
**Editor tooling:** Unity Editor / UI Toolkit windows with actual GPUI visual previews where required
**Release model:** One complete commercial package
**Recommended repository path:** `Documentation~/Architecture/GPUI_GREENFIELD_MASTER_PLAN.md`

---

# 1. Product Definition

## 1.1 Core Idea

GPUI is a reusable UI framework and component library for Unity games and application-style Unity projects. It provides:

- Global palettes with runtime palette switching.
- Reusable skin assets and complete local appearance editing.
- Procedural visuals with sprite and material support.
- A broad component library.
- Flexible layout tooling.
- Window, modal and back-navigation behavior.
- Composable feedback/sub-components.
- A lightweight public no-GC UI tween system.
- CSS import into GPUI tokens, skins and layouts.
- Designer tooling led by Theme Studio.
- Clean extension paths for customer-specific controls.

It is not a prefab pack alone. Prefabs and samples expose the framework; palettes, skins, elements, layouts and editor tools are the actual product.

## 1.2 Product Statement

> **GPUI is a flexible UGUI/TMP design-system framework for Unity that lets teams create, skin, arrange and extend complete interfaces through reusable assets and designer-facing tools.**

## 1.3 Target Audience

All of these buyers are equally important:

| Audience | Need |
|---|---|
| Solo developers | Immediate usable UI foundations. |
| Indie teams | Shared visual system and rapid screen construction. |
| UI/technical designers | Palette, skin, layout and preview workflows. |
| Programmers | Stable runtime APIs and custom-component extensibility. |
| Studios | Reusable UI architecture across projects. |
| Unity app developers | Windows, forms, lists and application-style layout capability. |

## 1.4 Why Buyers Choose GPUI

GPUI’s commercial value comes from the combination of:

1. Palette tokens and global visual consistency.
2. Runtime Palette switching through stable Skin replacement keys.
3. CSS import into editable GPUI assets.
4. Flexible custom layouts.
5. Theme Studio and responsive preview tooling.
6. Broad ready-to-use component coverage.
7. Custom component and extension support.
8. UGUI/TMP compatibility rather than a separate UI paradigm.

## 1.5 Visual Positioning

GPUI ships with a neutral, professional baseline Palette and component prefabs. It should not be tied to a specific RedCorp aesthetic or genre. Customers create their own skins, palettes and sample compositions.

Procedural styling is the primary baseline, while sprites and materials remain first-class styling options for stylized projects.

## 1.6 Technology Boundary

V1 requires:

- Unity 6.x first.
- UGUI runtime.
- TextMeshPro runtime.
- UGUI/TMP as hard package dependencies.

V1 optionally supports:

- Unity Input System.
- Unity Localization.

V2 may add:

- DOTween integration.
- Older Unity compatibility/backport if practical.
- Multiple Palette scopes.
- Advanced semantic roles and responsive rules.

## 1.7 Non-Goals for V1

GPUI v1 is not:

- A UI Toolkit runtime package.
- A full browser/CSS engine.
- A gameplay inventory, dialog or settings-persistence system.
- A reflection-based data-binding framework.
- A desktop docking/workspace framework.
- A genre-specific UI package.
- A hard dependency on DOTween, Odin, Input System or Localization.
- A procedural full-screen menu generator.

---

# 2. Locked Architecture Decisions

## 2.1 Runtime and Product Decisions

| Topic | V1 Decision |
|---|---|
| Runtime stack | UGUI + TMP. |
| Unity target | Unity 6.x clean support first. |
| Distribution | One large commercial package. |
| Optional dependencies | Input System and Localization only for v1. |
| Tweening | Built-in public UI-scoped no-GC tween system. |
| Third-party animation | DOTween optional integration in v2. |
| Games vs apps | Both are supported. |
| Primary UX priority | Flexibility, with excellent theme/tooling usability. |
| Sample visual style | Neutral baseline; customers create identity. |

## 2.2 Palette and Appearance Decisions

| Topic | V1 Decision |
|---|---|
| Top-level visual asset | `GPUIPalette`. |
| Palette contents | Color tokens, typography/TMP stylesheet configuration, value tokens, shadow tokens, cursor settings, default skins and Skin Key replacement bindings. |
| Palette inheritance | One parent; missing token/skin bindings resolve from parent. |
| Palette scope | One active Palette per scene via `GPUIManager`. |
| V2 Palette improvement | Nested/multiple Palette scopes. |
| Explicit component Skin | If assigned, it is used, after resolving an active Palette replacement by key where available. |
| Palette default fallback | Component can opt in with `Use Palette Default Skin When Unset`. |
| No resolved Skin | Use complete local appearance values. |
| Local values with Skin | Ignored when a resolved Skin is active. |
| Local values and Palette | Local appearance fields may reference Palette tokens. |
| Runtime switching | Renders active replacement Skin; does not mutate authored Skin reference. |
| Replacement absent | Keep rendering authored Skin. |
| Skin replacement identity | Stable `GPUISkinKey` ScriptableObject assets. |
| Key typing | Keys are not type-restricted. |
| Mismatched Skin assignment | Allowed; element applies understood common data and ignores unsupported details; inspector warns non-blockingly. |
| Skin inheritance | No runtime parent inheritance; “Create Variant From Skin” creates an independent copy. |
| Custom Skin Keys | Supported in v1. |
| Fully custom semantic roles | V2. |

## 2.3 Authoring and Tooling Decisions

| Topic | V1 Decision |
|---|---|
| Normal component workflow | Prefab-first. |
| Atomic component creation | `GameObject/GPUI/...` instantiates packaged prefabs. |
| Full screens | Supplied as manually imported UPM samples, not generated tools. |
| Theme Studio | Release blocker and primary tool. |
| CSS import | Release blocker. |
| Responsive preview | Release blocker. |
| UGUI conversion | Release blocker. |
| Setup Wizard | Optional; manual setup is acceptable. |
| Validator window | Optional; validation APIs, inspector warnings and sample/prefab test validation are mandatory. |

## 2.4 Component and Runtime Decisions

| Topic | V1 Decision |
|---|---|
| Custom components | Primary documented workflow. |
| Shared base problem | Solve through `IGPUIElement` + shared runtime/settings helpers because Unity controls require different base classes. |
| Native graphics | `GPUIImage` derives from `Image`; `GPUIText` derives from `TextMeshProUGUI`. |
| Procedural graphics | Low-level renderer targets; not independent skinned GPUI elements. |
| Custom selectables | Button/Toggle/List Item/Tab use custom Selectable-based GPUI controls. |
| Complex controls | Slider, Dropdown, Input Field and Scroll View reuse/derive from established Unity/TMP behavior. |
| Checkbox/Switch | One `GPUIToggle`, differentiated by Skin/prefab. |
| List Item | Distinct Button-based component. |
| Badge/Chip/Tag | One component with visual variants. |
| Extensions | Lifecycle interfaces plus ready-made extension components. |
| Binding | Explicit push-based binders; no reflection/property paths. |
| Audio | Object-level `GPUIAudioFeedback`; not Palette/Skin data. |

## 2.5 Window and Layout Decisions

| Topic | V1 Decision |
|---|---|
| Manager | `GPUIManager` owns Palette, registration, cursor, back/cancel and Window Group behavior. |
| Manager requirement | Elements still render locally without one. |
| Manager discovery | Scene singleton in v1. |
| Full page views | `GPUIWindow`, not a separate Screen type. |
| Modal | `GPUIModal : GPUIWindow`. |
| Popover/context menu | Standalone closeable registering for Back priority while visible. |
| Tooltip | Standalone non-interactive hint. |
| Window Groups | V1. |
| Window discovery | Manager scans all `GPUIWindow` objects when needed and assigns by optional group reference or default group. |
| Drag/resize/min/max | V2. |
| Layout | One `GPUILayoutGroup`. |
| Layout modes | Horizontal, Vertical, Grid, Horizontal Wrap, Vertical Wrap. |
| Responsive breakpoints | Not in v1. |
| Static CSS layout import | V1. |
| Virtualized Scroll View content | V2. |

---

# 3. Core Runtime Resolution Rules

## 3.1 Appearance Resolution

Every skin-capable GPUI element follows this appearance flow:

```text
1. Is an explicit Skin assigned?
   ├── Yes:
   │   ├── Does active Palette resolve a replacement for Skin.Key?
   │   │   ├── Yes → render Palette replacement Skin.
   │   │   └── No  → render explicitly assigned Skin.
   │   └── Local appearance is ignored.
   │
   └── No:
       ├── Is "Use Palette Default Skin When Unset" enabled?
       │   ├── Yes:
       │   │   ├── Does active Palette resolve a default Skin for the element?
       │   │   │   ├── Yes → render Palette default Skin.
       │   │   │   └── No  → render local appearance.
       │   └── No → render local appearance.
```

The authored component Skin reference never changes due to runtime Palette switching.

## 3.2 Manager-Free Rendering

When no `GPUIManager` exists:

- Explicit Skin renders directly.
- No Skin renders local appearance.
- Palette-default requests fall back to local appearance.
- Palette token references use serialized literal fallback values/defaults.
- Basic `Show`/`Hide` behavior remains available.
- Scene-wide Palette switching, cursor resolution and coordinated Back/window behavior are unavailable.

This allows atomic elements to remain useful in isolated prefabs and preview scenes.

## 3.3 Palette Switching Example

```text
Authored Button:
Skin = SchoolPrimaryButtonSkin
Skin.Key = Button.Primary

DayPalette:
Button.Primary → SchoolPrimaryButtonSkin

HorrorPalette:
Button.Primary → CorruptedPrimaryButtonSkin

At runtime:
DayPalette active    → button renders SchoolPrimaryButtonSkin
HorrorPalette active → button renders CorruptedPrimaryButtonSkin
DayPalette restored  → button renders SchoolPrimaryButtonSkin again

Serialized component Skin always remains SchoolPrimaryButtonSkin.
```

---

# 4. Asset Model

## 4.1 Palette Folder Convention

Theme Studio creates Palette content as separate inspectable assets organized beneath a Palette folder:

```text
Assets/GPUI/Palettes/<PaletteName>/
├── <PaletteName>.asset
├── Tokens/
│   ├── Colors.asset
│   ├── Values.asset
│   ├── Shadows.asset
│   └── Typography.asset
├── Skins/
│   ├── Text/
│   ├── Images/
│   ├── Surfaces/
│   ├── Buttons/
│   ├── Toggles/
│   ├── Sliders/
│   ├── Inputs/
│   ├── Dropdowns/
│   ├── ScrollViews/
│   ├── Windows/
│   ├── Feedback/
│   └── Custom/
└── Layout/
    └── ImportedOrSharedPresets/
```

Rules:

- Palette references, not folder paths, determine runtime content.
- Theme Studio manages this structure by default.
- Assets remain reusable and manually assignable elsewhere.
- V2 custom types extend categories as needed.

## 4.2 `GPUIPalette`

Conceptual public asset:

```csharp
public sealed class GPUIPalette : ScriptableObject
{
    public GPUIPalette Parent;

    public GPUIColorTokens Colors;
    public GPUITypographyConfiguration Typography;
    public GPUIValueTokens Values;
    public GPUIShadowTokens Shadows;
    public GPUICursorConfiguration Cursor;

    public GPUIDefaultSkinBindings Defaults;
    public List<GPUISkinReplacementBinding> Replacements;

    public List<GPUIImportedRawToken> ImportedRawTokens;
}
```

## 4.3 V1 Built-In Tokens

### Colors

```text
Canvas Background
Surface Base
Surface Raised
Surface Overlay
Border Subtle
Border Strong
Primary
Primary Contrast
Secondary
Accent
Text Primary
Text Secondary
Text Muted
Text Disabled
Icon Primary
Icon Muted
Info
Success
Warning
Error
Focus
Modal Scrim
Shadow
```

### Typography / TMP Configuration

Palette centrally references TMP styles/fonts appropriate to built-in uses:

```text
Display
Heading Large
Heading Medium
Heading Small
Body
Body Emphasis
Caption
Button Label
Input Label
Input Value
Tooltip
HUD Number
```

The implementation may bind through TMP Style Sheet names/configuration and font references, but Skins should not need to duplicate the full typography system.

### Numeric / Layout Values

```text
Spacing XXS / XS / S / M / L / XL / XXL
Padding Compact / Standard / Spacious
Gap Compact / Standard / Spacious
Radius None / Small / Medium / Large / Pill
Border Thin / Standard / Strong
Grid Cell Small / Standard / Large
Control Height Compact / Standard / Large
```

### Shadows

```text
None
Subtle
Raised
Overlay
Modal
Toast
```

### Cursor

```text
Default
Interactable
Text Input
Disabled
Custom/Future
```

## 4.4 Token Reference Wrappers

Appearance fields use serializable literal-or-token references:

```text
GPUIColorValue
- Source: Literal / Palette Token
- Token ID when token source
- Literal fallback/value

GPUIFloatValue
- Source: Literal / Palette Token
- Token ID
- Literal fallback/value

GPUIPaddingValue
- Source: Literal / Palette Token
- Token ID
- Literal padding
```

Inspector example:

```text
Background Fill
Source: Palette Token
Token: Surface Raised
Fallback: #232A31
```

These wrappers are shared by Skin assets and local component appearance.

## 4.5 Skin Keys and Replacement Bindings

`GPUISkinKey` is a stable ScriptableObject identity:

```csharp
public sealed class GPUISkinKey : ScriptableObject
{
    public string DisplayName;
    public string Category;
    public string Description;
}
```

The key is deliberately untyped. Palette replacement binding:

```csharp
public struct GPUISkinReplacementBinding
{
    public GPUISkinKey Key;
    public GPUISkin Skin;
}
```

Default Skin inspector fields map internally to built-in keys such as:

```text
Text.Default
Image.Default
Icon.Default
Surface.Default
Button.Default
Toggle.Default
Slider.Default
Dropdown.Default
Input.Default
Tabs.Default
ScrollView.Default
Window.Default
Modal.Default
Tooltip.Default
Toast.Default
Badge.Default
Progress.Default
```

Designers may create custom keys in v1.

## 4.6 Palette Inheritance

A Palette has at most one parent.

Child Palette behavior:

- Overridden token values use child value.
- Missing token values resolve from parent.
- Overridden default Skin binding uses child binding.
- Missing default Skin resolves from parent.
- Skin Key replacement in child overrides same key in parent.
- Missing key resolves from parent.
- Parent cycles are invalid and surfaced in editor validation.

---

# 5. Skin and Appearance Architecture

## 5.1 Skin Philosophy

Skins own visual variables and visual metrics. They do not own runtime logic, data binding or audio.

A Skin may include:

- Colors.
- Typography references.
- Sprite and material references.
- Procedural shape values.
- Borders/outlines.
- Shadows.
- Internal component padding/gaps.
- Preferred visual sizes.
- Component-specific visual metrics.
- State variations for selectables.

Audio, binders, tooltip triggers, interaction events and animation responders are sub-components on UI objects.

## 5.2 Common Skin Hierarchy

```text
GPUISkin
- Skin Key
- Common base visual data

GPUISurfaceSkin : GPUISkin
- Surface-oriented fields

GPUISelectableSkin : GPUISurfaceSkin
- Normal / Highlighted / Pressed / Selected / Disabled appearance

GPUIButtonSkin : GPUISelectableSkin
- Button-specific content details where required

GPUIToggleSkin : GPUISelectableSkin
- Checkmark / switch track / thumb details

GPUIInputSkin : GPUISelectableSkin
- Placeholder/helper/error details

GPUIDropdownSkin : GPUISelectableSkin
- Caption/arrow/list-row details

GPUISliderSkin : GPUISelectableSkin
- Track/fill/handle details

GPUIScrollViewSkin : GPUISurfaceSkin
- Viewport/scrollbar/handle details

GPUIWindowSkin : GPUISurfaceSkin
- Title/content/modal visual details

GPUITooltipSkin : GPUISurfaceSkin
GPUIToastSkin : GPUISurfaceSkin
GPUIBadgeSkin : GPUISurfaceSkin
GPUIProgressSkin : GPUISurfaceSkin
GPUITextSkin : GPUISkin
GPUIImageSkin : GPUISkin
GPUIIconSkin : GPUISkin
```

Related components reuse Skin types where that makes authoring sensible. `GPUIToggleSkin` is specifically dedicated because checkbox/switch presentation has unique details.

## 5.3 Untyped Skin Compatibility

A component may read any `GPUISkin`.

Rules:

- Common values that the component understands are applied.
- Component-specific values are used only when available in a suitable specialised Skin.
- Unsupported values are ignored during rendering.
- Inspector displays a non-blocking warning if a component is using a Skin without its recommended details.
- Assignments are not blocked solely due to Skin type.

Example:

```text
Button with GPUISurfaceSkin:
- Background/common surface renders.
- Button-specific state/content options are unavailable.
- Inspector warns: "This Skin does not provide Button-specific state/detail data."
```

## 5.4 Appearance Data Composition

Skins and local fallback data share the same structures:

```text
GPUIBackgroundAppearance
- Fill color reference
- Sprite
- Material
- Target-compatible background values

GPUIDetailAppearance
- Detail/accent color
- Text color
- Icon color
- Typography reference

GPUIShapeAppearance
- Radius value
- Shape-specific visual parameters

GPUIOutlineAppearance
- Enabled
- Thickness value
- Color value
- Placement

GPUIShadowAppearance
- Shadow token/literal configuration

GPUILayoutAppearance
- Internal padding
- Internal content gap
- Preferred/minimum dimensions
- Component-specific metrics

GPUIVisualAppearanceData
- Background
- Details
- Shape
- Outline
- Shadow
- Layout

GPUISelectableAppearanceData
- Normal
- Highlighted
- Pressed
- Selected
- Disabled
```

Specialised structures:

```text
GPUIToggleAppearanceData
- Selectable appearance
- Checkbox/checkmark data
- Switch track/thumb data
- Checked/unchecked visuals

GPUISliderAppearanceData
- Selectable appearance
- Track appearance
- Fill appearance
- Handle appearance

GPUIInputAppearanceData
- Base/selectable appearance
- Value text
- Placeholder
- Helper/error details
- Relevant extended states

GPUIWindowAppearanceData
- Surface appearance
- Title bar
- Content/body details
- Modal backdrop details where relevant
```

## 5.5 Skin Inspector Tabs

Skin editor UI groups values clearly:

```text
[States] [Background] [Colors / Details] [Shape] [Outline] [Shadow] [Layout] [Preview]
```

Examples of ownership:

| Value | Skin Tab |
|---|---|
| Background color | Colors / Background |
| Detail/text/icon colors | Colors / Details |
| Sprite | Background or Colors / Details as appropriate |
| Material | Background |
| Radius | Shape / Background |
| Border size | Shape / Outline |
| Border color | Colors / Outline |
| Shadow | Shadow and/or Colors / Shadow |
| Label/icon padding | Layout |
| Icon-to-label gap | Layout |
| Preferred button size | Layout |
| Dropdown row height | Layout |
| Slider track/handle size | Layout |
| Window title/content dimensions | Layout |
| Scrollbar width | Layout |
| Toast stack spacing | Layout |

## 5.6 Skin Variants

No runtime Skin parent inheritance in v1.

Theme Studio operation:

```text
Create Variant From Skin
```

- Creates an independent copied Skin asset.
- Designer edits it normally.
- It may preserve or replace its Skin Key depending on intended runtime replacement behavior.
- It avoids hidden runtime parent chains and override complexity.

## 5.7 Render Target Rule

A Skin applies compatible values to render targets already defined by the prefab/component.

Example:

```text
Button Prefab (Procedural)
GPUIButton
├── Background Target: GPUIShapeRect
├── Icon Target: GPUIIcon optional
└── Label Target: GPUIText

Button Prefab (Sprite)
GPUIButton
├── Background Target: GPUIImage
├── Icon Target: GPUIIcon optional
└── Label Target: GPUIText
```

The Skin may contain background color, sprite, material, radius, border and shadow. The prefab decides which targets exist:

- Shape target receives procedural fields.
- Image target receives sprite/tint/material fields.
- Text/icon targets receive relevant detail fields.
- Unused fields are ignored.
- Missing recommended targets generate diagnostics.

---

# 6. Runtime Element Architecture

## 6.1 Why There Is No Single MonoBehaviour Base

Unity controls require distinct class inheritance:

- Native graphical controls derive from `Image` or `TextMeshProUGUI`.
- Selectable custom controls derive from `Selectable`.
- Complex controls should derive from `Slider`, `TMP_Dropdown`, `TMP_InputField` or `ScrollRect`.

C# does not allow all of these to also inherit from a single `GPUIElement : MonoBehaviour`.

Therefore GPUI uses:

```text
IGPUIElement
+ shared serialized settings/appearance structures
+ GPUIElementRuntime helper
+ concrete Unity-compatible inheritance branches
```

## 6.2 `IGPUIElement`

Core conceptual contract:

```csharp
public interface IGPUIElement
{
    GPUISkin AuthoredSkin { get; }
    bool UsePaletteDefaultSkinWhenUnset { get; }
    bool IsShown { get; }

    void RefreshAppearance();
    void Show();
    void Hide();
    void SetShown(bool shown);
    void Validate(GPUIValidationContext context);
}
```

Internal contracts can separately expose manager registration, extension dispatch, state events and value events to keep the public API clean.

## 6.3 `GPUIElementRuntime`

Reusable helper responsibilities:

- Locate/register/unregister with `GPUIManager`.
- Access active Palette where present.
- Resolve explicit Skin replacement/default Skin/local source.
- Resolve Palette token values.
- Cache and dispatch extensions.
- Route common Show/Hide lifecycle events.
- Assist common validation.

No mandatory companion `GPUIElement` MonoBehaviour is added to every prefab.

## 6.4 Runtime Branches

```text
Composition Elements
GPUIBehaviourElement : MonoBehaviour, IGPUIElement
├── GPUIPanel
├── GPUIProgressBar
├── GPUIWindow
│   └── GPUIModal
├── GPUIPopover
├── GPUITooltip
└── GPUIToast

Native Graphic Elements
GPUIImage : Image, IGPUIElement
GPUIText : TextMeshProUGUI, IGPUIElement
GPUIIcon : Image, IGPUIElement

Custom Selectable Controls
GPUISelectableElement : Selectable, IGPUIElement
├── GPUIButton
│   ├── GPUIListItem
│   └── GPUITab
└── GPUIToggle

Native Complex Controls
GPUISlider : Slider, IGPUIElement
GPUIDropdown : TMP_Dropdown, IGPUIElement
GPUIInputField : TMP_InputField, IGPUIElement
GPUIScrollView : ScrollRect, IGPUIElement
```

`GPUIIconButton` should initially ship as a Button prefab/configuration unless it develops unique runtime needs.

## 6.5 Low-Level Graphics

Low-level render targets are not `IGPUIElement` palette participants in v1:

```text
GPUIShapeRect : MaskableGraphic
GPUIShapeSector : MaskableGraphic
Optional divider/graphic primitives
```

They are driven by styled higher-level components, such as a Panel or Button background target.

Requirements:

- Low-GC mesh updates.
- UGUI mask/raycast compatibility.
- Procedural fill/radius/border/shadow capability for `GPUIShapeRect`.
- Ring/sector capability for progress/spinner presentation.
- Material support where target permits.

## 6.6 Visibility

Visible high-level GPUI elements expose:

```text
Show()
Hide()
SetShown(bool)
OnShown
OnHidden
```

“Fade” is treated as a visibility-transition concept, not mandatory CanvasGroup behavior in the base element. Without a configured feedback/visibility animation, showing/hiding is immediate. With a configured Tween or Animator extension, it plays the specified transition.

---

# 7. States and Control Behavior

## 7.1 Standard Control States

Every selectable GPUI control supports UGUI-style base states:

```text
Normal
Highlighted
Pressed
Selected
Disabled
```

Relevant components may add extended states only where meaningful:

| Component | Additional V1 State Possibilities |
|---|---|
| Button | Loading, if configured. |
| Input Field | Focused, Error, Success. |
| Feedback display/Toast/Badge | Info, Success, Warning, Error. |
| Progress | Optional status variants through Skins. |

## 7.2 State Storage

State visual values are stored directly inside the Skin or local selectable appearance structure, not as separate state asset files.

Unskinned selectable components expose a complete local state style table.

## 7.3 Transition Model

Appearance and feedback are composable:

```text
Skin / Local Appearance
- Applies standard state visual data.

Optional Extensions
- GPUITweenStateFeedback
- GPUIAnimatorStateFeedback
- GPUIAudioFeedback
- GPUICursorHoverFeedback
- GPUIEventRelay
```

This preserves flexibility and avoids a monolithic exclusive “transition mode” configuration.

---

# 8. Component Library

## 8.1 V1 Component Set

### Display

| Component | Purpose |
|---|---|
| `GPUIText` | Skin/local styled TMP text; content-safe Palette refresh. |
| `GPUIImage` | Styled UGUI Image with sprite/material/tint support. |
| `GPUIIcon` | Styled icon image, often used as a control target. |
| `GPUIPanel` | Styled container applying Surface appearance to target graphic. |
| `GPUIDivider` | Horizontal/vertical styled visual separator. |
| `GPUIBadge` | Badge/chip/tag display with variants. |

A Card is initially delivered as a Surface/Panel prefab pattern unless it proves to need distinct runtime functionality.

### Selectables

| Component | Runtime Strategy |
|---|---|
| `GPUIButton` | Custom `Selectable`-based click/submit control. |
| Icon Button | Button prefab/style configuration unless runtime specialization becomes necessary. |
| `GPUIToggle` | Custom `Selectable`-based bool control; Checkbox/Switch through prefab/Skin. |
| `GPUIToggleGroup` | Exclusive/required-selection grouping. |
| `GPUIListItem` | Distinct Button-derived selectable row. |
| `GPUITab` / `GPUITabGroup` | Button-based content selection group. |

### Native Complex Controls

| Component | Runtime Strategy |
|---|---|
| `GPUISlider` | Derived from/reuses Unity Slider behavior. |
| `GPUIDropdown` | Derived from/reuses TMP Dropdown behavior. |
| `GPUIInputField` | Derived from/reuses TMP Input Field behavior. |
| `GPUIScrollView` | Derived from/reuses ScrollRect behavior. |

### Progress

| Component | Purpose |
|---|---|
| `GPUIProgressBar` | Linear determinate progress. |
| `GPUIProgressRing` | Radial determinate progress using sector primitive. |
| `GPUISpinner` | Indeterminate busy feedback. |

### Overlay / Feedback / Window

| Component | Purpose |
|---|---|
| `GPUITooltip` | Non-interactive temporary hint. |
| `GPUIToast` | Timed status/notification visual. |
| `GPUIContextMenu` / `GPUIPopover` | Anchored selectable temporary menu. |
| `GPUIWindow` | Openable full-page or overlapping view. |
| `GPUIModal` | Blocking Window with backdrop/focus behavior. |

## 8.2 Scroll View V1 Features

`GPUIScrollView` prefab includes:

```text
GPUIScrollView
├── Viewport / Background target
│   └── Content with optional GPUILayoutGroup
├── Vertical Scrollbar
│   └── Handle
└── Horizontal Scrollbar
    └── Handle
```

Required:

- Viewport/background styling.
- Vertical and horizontal scrollbar styling.
- Handle styling.
- Optional scrollbar show/fade behavior.
- `GPUILayoutGroup` content integration.
- No virtualization/recycling in v1.

## 8.3 Prefab-First Workflow

Atomic package prefabs are the normal designer path. Every prefab:

- Is fully wired.
- Has usable local appearance.
- Can optionally use Palette defaults.
- Is ready to receive explicit Skins.
- Validates successfully.
- Is available through `GameObject/GPUI/...`.

Full screen examples remain UPM Samples rather than context-menu factories.

---

# 9. Extension / Sub-Component Architecture

## 9.1 Principle

Behavior that is not foundational to a component's role should be attached compositionally.

Examples:

- Audio response.
- Tween feedback.
- Animator response.
- Tooltip triggers.
- Context menu triggers.
- Binders.
- Cursor hover changes.
- UnityEvent relays.

## 9.2 Lifecycle

Required extension lifecycle categories:

```text
Initialization / Appearance
- OnElementInitialized
- OnAppearanceApplied

Visibility
- OnShown
- OnHidden

State
- OnStateChanged

Interaction
- OnPointerEntered
- OnPointerExited
- OnSubmitted
- OnClicked, where relevant

Value
- OnValueChanged, where relevant
```

Concrete interfaces should be narrow so extensions implement only callbacks they need.

Elements discover and cache extension implementations, avoiding repeated component searches in hot interaction paths.

## 9.3 V1 Extensions

| Extension | Scope |
|---|---|
| `GPUIAudioFeedback` | Configurable one-shot clips on hover/click/submit/state events; clips belong on this object. |
| `GPUITweenStateFeedback` | UI tween response to control state changes. |
| `GPUIAnimatorStateFeedback` | Animator triggers/parameters for state/interaction. |
| `GPUITooltipTrigger` | Drives configured Tooltip. |
| `GPUIContextMenuTrigger` | Opens configured Popover/Context Menu. |
| `GPUIValueToTextBinder` | Receives pushed values and formats into Text. |
| `GPUIInteractableBinder` | Receives pushed boolean and controls interactability. |
| `GPUIProgressBinder` | Receives pushed progress/value and updates display. |
| `GPUIVisibilityBinder` | Receives pushed visibility and controls target. |
| `GPUICursorHoverFeedback` | Requests Palette cursor roles through Manager. |
| `GPUIEventRelay` | Exposes lifecycle/state/interaction signals through UnityEvents. |

## 9.4 Binder Constraints

No reflection-based property lookup or arbitrary object polling in v1.

Binders use explicit methods and serializable formatting/presentation settings:

```csharp
progressBinder.SetNormalizedValue(value);
textBinder.SetValue(score);
interactableBinder.SetInteractable(canBuy);
visibilityBinder.SetVisible(showNotice);
```

Palette switching is a Manager method connected directly through code or UnityEvents, not a required `PaletteSwitchTrigger` extension.

---

# 10. No-GC UI Tween System

## 10.1 Purpose

V1 includes a public, UI-scoped tween system that works without DOTween and supports both package elements and customer custom components.

It is not intended as a general gameplay tween engine.

## 10.2 Supported V1 Targets

| Property | V1 |
|---|---:|
| CanvasGroup alpha | Yes |
| Graphic color | Yes |
| RectTransform anchored position | Yes |
| RectTransform scale | Yes |
| RectTransform rotation | Yes |
| RectTransform size delta | Yes |
| Shape radius/border values | Yes |
| Fill/progress values | Yes |
| Material/shader float values | Later |

## 10.3 Authoring

Sequences are configured directly on components/sub-components; v1 does not require reusable tween-sequence ScriptableObjects.

Required capability:

- Single tween.
- Parallel set.
- Sequential set.
- Cancellation/replacement.
- Completion event/callback.
- Unscaled time option.
- Immediate/no-animation behavior.

## 10.4 Usage

```text
GPUITweenStateFeedback on GPUIButton
- Highlighted: scale up
- Pressed: scale down
- Normal: return to baseline

Visibility extension on GPUIWindow
- Show: fade + scale in
- Hide: fade out

GPUISpinner
- Repeating rotation/fill behavior using UI tween runtime
```

## 10.5 Performance Rules

- No managed allocation per active tween frame.
- Avoid allocation on repeated hover/press hot paths.
- Cache configured tracks and extension references.
- New relevant request replaces interrupted state/visibility tween cleanly.
- Tween update ownership remains on configured elements/extensions; `GPUIManager` does not become a global tween service.

---

# 11. Layout Architecture

## 11.1 `GPUILayoutGroup`

Flexible layout is a central product feature.

V1 provides one component with modes:

```text
Horizontal
Vertical
Grid
Horizontal Wrap
Vertical Wrap
```

It should build on Unity layout behavior and terminology while exposing useful flex-inspired capabilities.

## 11.2 Features

Common features:

```text
Mode
Padding, token or literal
Gap / Row Gap / Column Gap, token or literal
Child Alignment
Control Child Width / Height where appropriate
Reverse order
Layout preset support
```

Flexible/wrapped features:

```text
Justify Content
Align Items
Align Content
Grow
Shrink
Basis
Order
Align Self
```

Grid features:

```text
Cell Size: Literal or Palette Grid Cell Token
Constraint: columns/rows/flexible as supported
Constraint Count
Row/Column Gap
Padding
Alignment
```

Child metadata component:

```text
GPUILayoutItem
- Ignore Layout
- Order
- Align Self
- Grow
- Shrink
- Basis / Preferred Size
- Min/Max where practical
```

## 11.3 Responsive V1 Boundary

V1 does not contain conditional breakpoint rules.

Responsive behavior uses:

- Natural wrap.
- Grid sizing.
- Flexible layout calculation.
- Anchors and standard UGUI mechanisms.
- Content preferred/minimum sizing.
- Responsive Preview.

V2 may add authored conditional rules such as mode changes below width thresholds.

## 11.4 Layout Presets

`GPUILayoutPreset` stores reusable static Layout Group settings and supports CSS import.

Examples:

```text
Vertical Menu
Horizontal Action Row
Settings Form
Settings Row
Modal Content
Toolbar
Wrapped Tag List
Grid Content
Toast Stack
```

---

# 12. GPUIManager, Windows and Back Handling

## 12.1 `GPUIManager`

One manager per scene coordinates:

```text
Active Palette
Runtime Palette switching
Registered GPUI elements
Cursor role application
Window Groups
Window discovery
Window history/open stacks
Back/cancel routing
Temporary closeable registration
```

It does not own:

```text
Global UI AudioSource
Tween update service
Toast global service
```

## 12.2 Manager-Free Rule

Components remain functional without a Manager for local rendering and ordinary local visibility. The Manager is needed for:

- Active Palette token/replacement/default resolution.
- Runtime Palette switching.
- Global cursor settings.
- Coordinated Window/Back behavior.

## 12.3 Window Groups

Window Groups allow independent stacks while sharing the scene Palette:

```text
GPUIManager
├── PauseMenuGroup
│   ├── PauseWindow
│   └── SettingsWindow
├── DebugGroup
│   └── DebugWindow
└── TerminalGroup
    └── TerminalWindow
```

`GPUIWindowGroup` includes:

- Priority for Back routing.
- Initial Window optional.
- Explicit Window list optional.
- Active/open history.
- Configuration for closing/navigation behavior.

## 12.4 Window Discovery

If explicit configuration is incomplete:

- Manager scans all `GPUIWindow` objects in the scene.
- A Window with a Group reference registers there.
- An ungrouped Window enters a default group.
- Editor diagnostics can identify implicitly registered Windows.

## 12.5 `GPUIWindow`

Represents:

- Full-screen menu page.
- Settings view.
- Application panel.
- Overlapping openable panel.

V1 features:

- Open/close.
- Show/hide lifecycle and events.
- History participation.
- First selected selectable when opened.
- Restore prior selection when closed.
- Animation through extensions.
- Skin/local appearance.

V2:

- Dragging.
- Resizing.
- Minimize/maximize.
- Docking/titlebar workflows.

## 12.6 `GPUIModal`

Derived from Window.

Additional v1 features:

- Backdrop/blocker.
- Focus capture and restoration.
- Back/cancel close policy.
- Optional backdrop-click dismiss.
- Modal Skin/details.

## 12.7 Temporary Closeables

Popovers/context menus register while open and are dismissed before ordinary Window navigation.

Back/cancel priority:

```text
1. Latest active dismissible temporary closeable, such as Context Menu/Popover.
2. Active Modal in highest-priority active Window Group.
3. Latest closable Window/history action in highest-priority active Group.
4. Manager unhandled-back callback.
```

Tooltips and Toasts are not in this Back priority by default.

---

# 13. Optional Integrations

## 13.1 Input System — V1

Optional assembly supplies:

- Input Action bridge to Manager Back/cancel routing.
- Any needed navigation action conveniences.
- Setup/documentation support.

Core package uses UGUI EventSystem behavior and must not hard-depend on Input System.

Input prompt/controller glyph visuals are v2.

## 13.2 Localization — V1

Optional assembly supplies:

- Localized text/content binders based on Unity Localization.
- Designer-facing `LocalizedString` assignment.
- Layout-safe sample content and documentation.

## 13.3 DOTween — V2

DOTween support may provide alternate feedback/transition extension implementations, while the internal v1 tween system remains fully usable.

---

# 14. Theme Studio

## 14.1 Role

Theme Studio is the main GPUI editor product and a v1 release blocker.

It edits:

- Palette assets and parent relationships.
- Built-in token values.
- Default Skin bindings.
- Skin Key replacements.
- Skin assets.
- Local appearance values of selected scene elements.
- CSS import mappings/results.
- Previews for tokens, Skins and standard states.

## 14.2 Editor Structure

Recommended UI Toolkit layout:

```text
┌──────────────────────┬────────────────────────────────┬──────────────────────┐
│ Palette / Asset Tree  │ GPUI Visual Preview            │ Inspector / Mappings │
│                      │                                │                      │
│ Palettes             │ UGUI-rendered preview within   │ Tokens               │
│ Tokens               │ editor tool                    │ Skin tabs            │
│ Skin Keys            │                                │ Bindings             │
│ Skins                │ State previews                 │ Local selected data  │
│ CSS Imports          │ Palette switching comparison   │ Import report        │
└──────────────────────┴────────────────────────────────┴──────────────────────┘
```

The editor UI may be UI Toolkit, but the preview must accurately represent GPUI/UGUI rendering. Use an actual preview Canvas/render result rather than relying only on approximate UI Toolkit recreation.

## 14.3 Required Functions

- Create Palette and child Palette.
- Create managed Palette folder hierarchy.
- Edit built-in token data.
- Create/edit Skin Key.
- Bind Key to Skin.
- Edit dedicated default Skin fields.
- Create Skin.
- Create independent Skin Variant copy.
- Organize assets by Skin type.
- Edit Skin tabs and state values.
- Preview selected Skin/component/state.
- Preview Palette replacement changes.
- Select a scene GPUI element and edit its local appearance.
- Review CSS mappings and report results.
- Report invalid Palette parent cycles, broken references, duplicate key bindings and Skin compatibility warnings.

---

# 15. CSS Import

## 15.1 Scope

CSS import is a v1 release blocker and a major commercial feature. It is an editor import workflow, not a runtime CSS engine.

V1 can import:

- Variables into known Palette tokens.
- Unknown values as raw imported token entries.
- Component classes into GPUI Skins through manual mapping.
- Static supported layout declarations into `GPUILayoutPreset` assets/settings.

V1 does not implement:

- Full CSS cascade.
- Browser parity.
- Media-query/breakpoint behavior.
- Automatic live sync.
- Runtime CSS rendering.

## 15.2 Token Mapping

Known CSS variables can be mapped to built-in tokens.

Unmapped entries persist as reviewable raw imported tokens:

```text
Original variable name
Raw value
Parsed value/type where possible
Mapping status
Source/import metadata
```

## 15.3 Component Mapping

Manual mapping example:

```css
.button-primary { ... }
```

Importer UI:

```text
Selector: .button-primary
Map To:
- Existing Skin Key
- Existing Skin
- Create New Skin Key + Skin
- Ignore
```

Output may include:

```text
GPUISkinKey: Button.Primary
GPUIButtonSkin: ImportedPrimaryButton
Palette binding: Button.Primary → ImportedPrimaryButton
```

## 15.4 Layout Mapping

Supported static declarations may create Layout Presets:

```text
display:flex
flex-direction
flex-wrap
justify-content
align-items
align-content
gap
padding
supported width/height/min/max values where unambiguous
supported grid declarations matching GPUILayoutGroup
```

No responsive media-query mapping in v1.

## 15.5 Re-Import

Explicit re-import report:

- Shows source changes.
- Shows affected assets.
- Shows mapped/unmapped/unsupported declarations.
- Requires explicit apply/overwrite choices.
- Does not silently replace manually edited content.

---

# 16. Responsive Preview and Validation

## 16.1 Responsive Preview — V1 Blocker

Provides:

- Selectable viewport/resolution previews.
- Landscape/portrait and common target views.
- Safe-area simulation where relevant.
- Natural Layout Group/grid/wrap behavior inspection.
- Visual clipping/overflow observation where safely possible.

It does not author breakpoint rules in v1.

## 16.2 Required Validation Infrastructure

Even though a dedicated report tool is optional, v1 requires:

- Validation contract for Palettes, Skins and Elements.
- Inspector warnings/errors.
- Theme Studio diagnostics.
- Tests validating every shipped atomic prefab.
- Tests validating all supplied samples.

Minimum diagnostics:

```text
Missing/duplicate Manager when Palette/window features are expected.
Palette parent cycle.
Duplicate Skin Key binding in a Palette.
Palette Default requested but unbound.
Missing required visual target/reference.
Assigned Skin missing recommended component-specific details.
Invalid Window Group/window configuration.
Missing first selectable on applicable Window/Modal.
CSS mappings unresolved or unsupported.
Conversion unsupported/loss report.
```

Diagnostics may warn but must not block intentionally flexible Skin usages.

---

# 17. UGUI Conversion Tool

## 17.1 V1 Conversion Targets

| Source | Target |
|---|---|
| `Image` | `GPUIImage` or appropriate GPUI surface workflow. |
| `TextMeshProUGUI` | `GPUIText`. |
| `Button` | `GPUIButton`. |
| `Toggle` | `GPUIToggle`. |
| `Slider` | `GPUISlider`. |
| `TMP_InputField` | `GPUIInputField`. |
| `TMP_Dropdown` | `GPUIDropdown`. |
| `ScrollRect` | `GPUIScrollView` setup. |
| Horizontal/Vertical Layout Group | `GPUILayoutGroup`. |

## 17.2 Rules

Conversion uses replacement/migration, but must:

- Preview supported mapping.
- Preserve compatible values.
- Preserve UnityEvents where equivalent events exist.
- Preserve navigation/interactability where possible.
- Preserve existing content references or intentionally remap them.
- Let user select Skin, Palette default fallback or local appearance.
- Support Undo.
- Validate result.
- Report unsupported settings before/after conversion.

Silent data loss is unacceptable.

---

# 18. Samples and Prefabs

## 18.1 Atomic Prefabs

Atomic component prefabs ship as usable package content and are instantiated through `GameObject/GPUI/...`.

Each must:

- Be correctly wired.
- Render using local fallback without a Manager.
- Work with explicit Skins/Palette defaults.
- Pass validation.
- Demonstrate intended component structure.

## 18.2 Neutral Baseline Palette

Ship:

- Neutral baseline Palette.
- Fixed built-in token content.
- Built-in default Skin Keys.
- Default Skins for all standard components.
- Useful Skin variants.
- Layout presets.
- Atomic prefabs.

## 18.3 UPM Samples

Full interfaces are designer-authored and imported manually through Package Manager samples.

Required sample categories:

| Sample | Purpose |
|---|---|
| Component Gallery | All components/states and baseline appearance. |
| Palette Switching | Runtime key replacement and token switching. |
| Main Menu / Window Flow | Windows, Groups and Back routing. |
| Pause + Settings | Forms, Scroll, Modal, focus/navigation and layouts. |
| Application Interface | Non-game forms/lists/window use case. |
| HUD + Feedback | Progress, Toast, Tooltip, Badge and Context Menu. |
| CSS Import | Imported tokens, Skins and layouts. |
| Optional Integrations | Input System and Localization demonstration. |

---

# 19. Package Structure

```text
com.redcorp.gpui/
├── package.json
├── README.md
├── CHANGELOG.md
├── LICENSE.md
├── Runtime/
│   ├── Core/
│   │   ├── Contracts/
│   │   ├── ElementRuntime/
│   │   ├── Extensions/
│   │   └── Validation/
│   ├── Palettes/
│   │   ├── Tokens/
│   │   ├── SkinKeys/
│   │   └── Resolution/
│   ├── Skins/
│   │   ├── AppearanceData/
│   │   ├── Base/
│   │   └── ComponentSpecific/
│   ├── Graphics/
│   ├── Elements/
│   │   ├── Display/
│   │   ├── Controls/
│   │   ├── Scroll/
│   │   ├── Progress/
│   │   └── Feedback/
│   ├── Layout/
│   ├── Motion/
│   ├── Windows/
│   └── Optional/
│       ├── InputSystem/
│       └── Localization/
├── Editor/
│   ├── ThemeStudio/
│   ├── PaletteCreation/
│   ├── SkinInspectors/
│   ├── ComponentMenus/
│   ├── ResponsivePreview/
│   ├── CSSImport/
│   ├── Conversion/
│   └── Validation/
├── Prefabs/
│   └── Atomic/
├── Tests/
│   ├── Runtime/
│   └── Editor/
├── Samples~/
│   ├── ComponentGallery/
│   ├── PaletteSwitching/
│   ├── MainMenuWindows/
│   ├── PauseAndSettings/
│   ├── ApplicationUI/
│   ├── HUDAndFeedback/
│   ├── CSSImport/
│   └── OptionalIntegrations/
└── Documentation~/
    ├── Architecture/
    ├── GettingStarted/
    ├── PalettesAndSkins/
    ├── Components/
    ├── Layout/
    ├── Windows/
    ├── Extensions/
    ├── CSSAndConversion/
    ├── Integrations/
    └── Recipes/
```

## 19.1 Recommended Assemblies

```text
GPUI.Core
GPUI.Palettes
GPUI.Skins
GPUI.Graphics
GPUI.Layout
GPUI.Motion
GPUI.Elements
GPUI.Windows

GPUI.InputSystem        // optional
GPUI.Localization       // optional

GPUI.Editor
GPUI.ThemeStudio.Editor
GPUI.CSS.Editor
GPUI.Conversion.Editor

GPUI.Tests.Runtime
GPUI.Tests.Editor
```

Assembly granularity may be reduced during the technical spike if it creates unnecessary friction, but optional integrations must remain isolated.

---

# 20. Implementation Roadmap

V1 is released only when its selected scope is polished. Internal milestones make the package usable during development.

## Phase 0 — Technical Foundation Spikes

**Purpose:** Prove the architecture before broad implementation.

Deliver:

- Package/assembly skeleton.
- API/naming/serialization conventions.
- `IGPUIElement` + helper proof.
- Native inheritance proofs for Text/Image/Slider/Dropdown/Input/Scroll.
- Custom Selectable proof for Button/Toggle.
- UGUI-rendered preview inside Theme Studio window proof.
- No-GC tween runner proof.

Exit:

- No unresolved Unity inheritance, preview or hot-path tween architecture blocker.

## Phase 1 — Palette, Tokens and Skin Keys

Deliver:

- `GPUIPalette`.
- Parent resolution.
- Built-in token wrappers/values.
- Typography configuration.
- Cursor configuration.
- `GPUISkinKey`.
- Built-in keys/default fields.
- Key replacement binding resolver.
- Manager-free fallback tests.

Exit:

- A test element resolves local, explicit, Palette default and Palette replacement appearance correctly.

## Phase 2 — Appearance Data and Skin Assets

Deliver:

- Shared appearance structures.
- Base/Surface/Selectable Skins.
- Early component-specific Skins.
- Variant-copy editor action.
- Skin custom inspectors/tabs.
- Mismatch warning system.

Exit:

- A single render path works with Skin and local data.
- Untyped compatible/common Skin behavior is tested.

## Phase 3 — Graphics and Display Elements

Deliver:

- `GPUIShapeRect`.
- `GPUIShapeSector`.
- `GPUIText`.
- `GPUIImage`.
- `GPUIIcon`.
- `GPUIPanel`.
- `GPUIDivider`.
- Initial atomic prefabs/menu instantiation.
- Initial `GPUIManager` Palette switching/registration.

Exit:

- Display gallery switches Palettes at runtime and renders locally without Manager.

## Phase 4 — Theme Studio Alpha

Deliver:

- Palette folder creation/management.
- Token editing.
- Defaults and Skin Key binding editing.
- Skin editing.
- Actual visual preview.
- Palette inheritance display.
- Diagnostics.

Exit:

- Designers can build/edit a Palette and preview display elements without code.

## Phase 5 — Selectable Controls and Extensions Foundation

Deliver:

- `GPUISelectableElement`.
- Button/Icon Button.
- Toggle/Group/Switch prefab.
- List Item.
- Tabs/Tab Group.
- State visual tables.
- Extension lifecycle.
- Atomic prefabs/tests.

Exit — **Internal Alpha:**

- Real internal menu navigation UI can be authored with themed selectable components.

## Phase 6 — Motion and Feedback Extensions

Deliver:

- Public no-GC UI tween runtime.
- Sequences/parallel operations.
- Tween state feedback.
- Visibility transition extension.
- Animator feedback.
- Audio feedback.
- Cursor feedback.
- Event relay.

Exit:

- Interaction and show/hide feedback are composable and profiled.

## Phase 7 — Forms, Scroll and Progress

Deliver:

- Slider.
- Dropdown.
- Input Field.
- Scroll View with Scrollbar styling.
- Badge.
- Progress Bar/Ring/Spinner.
- Push-based binders.
- Prefabs/tests.

Exit — **Internal Beta Components:**

- Settings/forms/list views can be built fully from GPUI.

## Phase 8 — Layout and Responsive Preview

Deliver:

- Unified `GPUILayoutGroup`.
- All v1 modes.
- Layout Items.
- Palette-aware gaps/cell sizes.
- Layout Presets.
- Responsive Preview.
- Performance tests.

Exit:

- Complete screen compositions naturally adapt through Layout Group behavior and preview correctly.

## Phase 9 — Windows, Modals and Feedback Views

Deliver:

- Full Manager responsibilities.
- Window Groups.
- Window.
- Modal.
- Popover/Context Menu.
- Tooltip.
- Toast.
- Back routing/focus restoration.
- Tests.

Exit — **Internal Beta Flows:**

- Main Menu, Pause/Settings and application-interface flows function reliably.

## Phase 10 — CSS Import

Deliver:

- CSS subset parser/report.
- Token mapping.
- Raw imported token storage.
- Manual selector-to-Skin mapping.
- Static Layout mapping.
- Explicit re-import report.
- Theme Studio integration.
- Sample/docs/tests.

Exit:

- CSS-based design inputs create/update controlled GPUI assets without silent destructive behavior.

## Phase 11 — UGUI Conversion and Optional Integrations

Deliver:

- Conversion tooling for required sources.
- Safe report/Undo/preservation behavior.
- Input System optional module.
- Localization optional module.
- Tests/samples/docs.

Exit — **Release Candidate Feature Complete:**

- Full v1 system implementation exists.

## Phase 12 — Commercial Polish and Release

Deliver:

- Neutral baseline assets.
- Designer-created sample suite.
- Documentation.
- Performance/GC review.
- Prefab/sample validation suite.
- API/serialization freeze review.
- Asset Store content.

Exit — **V1 Release:**

- Product is usable internally, ready for Asset Store review and commercially saleable.

---

# 21. Initial Ticket Backlog

## Foundation

| ID | Ticket |
|---|---|
| GPUI-001 | Create UPM package, assembly and test skeleton. |
| GPUI-002 | Document naming, API, serialization and editor conventions. |
| GPUI-003 | Prototype `IGPUIElement` and shared runtime helper across Unity inheritance branches. |
| GPUI-004 | Prototype custom Selectable Button/Toggle architecture. |
| GPUI-005 | Prototype native derived Text/Image/Slider/Dropdown/Input/Scroll components. |
| GPUI-006 | Prototype actual UGUI preview inside UI Toolkit Theme Studio. |
| GPUI-007 | Prototype no-GC UI tween execution model. |

## Palette and Skins

| ID | Ticket |
|---|---|
| GPUI-010 | Implement Palette and parent inheritance resolver. |
| GPUI-011 | Implement fixed v1 color/value/shadow/cursor tokens. |
| GPUI-012 | Implement typography/TMP Style Sheet Palette model. |
| GPUI-013 | Implement Skin Key and built-in default key generation. |
| GPUI-014 | Implement Palette default/replacement Skin resolver. |
| GPUI-015 | Implement token/literal wrapper fields and drawers. |
| GPUI-016 | Implement shared appearance data structures. |
| GPUI-017 | Implement Skin base hierarchy and Variant copy. |
| GPUI-018 | Implement Palette-managed folder creation. |
| GPUI-019 | Implement Skin mismatch diagnostics. |

## Graphics and Display

| ID | Ticket |
|---|---|
| GPUI-020 | Implement `GPUIShapeRect`. |
| GPUI-021 | Implement `GPUIShapeSector`. |
| GPUI-022 | Implement `GPUIText`. |
| GPUI-023 | Implement `GPUIImage`. |
| GPUI-024 | Implement `GPUIIcon`. |
| GPUI-025 | Implement `GPUIPanel`. |
| GPUI-026 | Implement `GPUIDivider`. |
| GPUI-027 | Create/validate initial atomic prefabs and creation menu entries. |

## Theme Studio

| ID | Ticket |
|---|---|
| GPUI-030 | Build Theme Studio shell and asset tree. |
| GPUI-031 | Add Palette/token/default/replacement editing. |
| GPUI-032 | Add Skin tab editors. |
| GPUI-033 | Add UGUI visual/state preview. |
| GPUI-034 | Add selected scene object local appearance editing. |
| GPUI-035 | Add Palette/Skin diagnostics. |

## Controls and Extensions

| ID | Ticket |
|---|---|
| GPUI-040 | Implement selectable state foundation. |
| GPUI-041 | Implement `GPUIButton` and Icon Button prefab. |
| GPUI-042 | Implement `GPUIToggle`/Group and Switch prefab. |
| GPUI-043 | Implement `GPUIListItem`. |
| GPUI-044 | Implement `GPUITab`/Group. |
| GPUI-045 | Implement extension caching and lifecycle dispatch. |
| GPUI-046 | Implement Animator/Audio/Cursor/Event extensions. |

## Motion

| ID | Ticket |
|---|---|
| GPUI-050 | Implement UI tween API and supported tracks. |
| GPUI-051 | Implement parallel/sequential direct configuration. |
| GPUI-052 | Implement Tween State Feedback extension. |
| GPUI-053 | Implement visibility transition extension. |
| GPUI-054 | Profile no-GC interaction/animation paths. |

## Complex Components

| ID | Ticket |
|---|---|
| GPUI-060 | Implement `GPUISlider`. |
| GPUI-061 | Implement `GPUIDropdown`. |
| GPUI-062 | Implement `GPUIInputField`. |
| GPUI-063 | Implement `GPUIScrollView` and scrollbar styling. |
| GPUI-064 | Implement `GPUIBadge`. |
| GPUI-065 | Implement Progress Bar/Ring/Spinner. |
| GPUI-066 | Implement explicit push-based binder extensions. |

## Layout and Preview

| ID | Ticket |
|---|---|
| GPUI-070 | Implement Layout Group Horizontal/Vertical/Grid modes. |
| GPUI-071 | Implement wrapped modes and Layout Item flex metadata. |
| GPUI-072 | Implement Palette-token layout values and Layout Presets. |
| GPUI-073 | Implement Responsive Preview. |
| GPUI-074 | Add layout performance/regression tests. |

## Manager and Windows

| ID | Ticket |
|---|---|
| GPUI-080 | Complete `GPUIManager` cursor/back/window responsibility. |
| GPUI-081 | Implement Window Groups and scene discovery. |
| GPUI-082 | Implement `GPUIWindow`. |
| GPUI-083 | Implement `GPUIModal`. |
| GPUI-084 | Implement Context Menu/Popover temporary closeable. |
| GPUI-085 | Implement Tooltip. |
| GPUI-086 | Implement Toast/notification behavior. |
| GPUI-087 | Add focus/back/history tests. |

## Import, Conversion and Integrations

| ID | Ticket |
|---|---|
| GPUI-090 | Define/document supported CSS subset. |
| GPUI-091 | Implement CSS token/raw-token mapping. |
| GPUI-092 | Implement CSS selector-to-Skin/Key mapping. |
| GPUI-093 | Implement CSS static Layout mapping. |
| GPUI-094 | Implement explicit CSS re-import report. |
| GPUI-095 | Implement UGUI conversion workflows. |
| GPUI-096 | Implement Input System optional integration. |
| GPUI-097 | Implement Localization optional integration. |

## Delivery

| ID | Ticket |
|---|---|
| GPUI-100 | Build neutral baseline Palette/Skins/prefabs. |
| GPUI-101 | Add full runtime/editor test coverage and shipped-content validation. |
| GPUI-102 | Create designer-authored sample suite. |
| GPUI-103 | Write documentation and recipes. |
| GPUI-104 | Perform public API/serialization review and freeze. |
| GPUI-105 | Prepare Asset Store release candidate. |

---

# 22. Testing and Performance Requirements

## 22.1 Mandatory Runtime Tests

### Palette/Skin

- Explicit Skin renders without Manager.
- Local appearance renders without Manager.
- Palette default opt-in resolves.
- Skin Key replacement resolves.
- Missing replacement keeps explicit Skin.
- Switching back resolves original Palette result.
- Component serialized Skin is not mutated.
- Parent Palette resolves tokens/bindings.
- Custom Skin Keys resolve.
- Mismatched common Skin applies understood data safely.
- Local token references resolve/fallback.

### Components

- Display elements apply Skin/local values.
- Button interaction and disabled behavior.
- Toggle value/group behavior.
- Tabs/list selection behavior.
- Slider/Dropdown/Input/Scroll preserve expected native behavior.
- Progress rendering/binders.
- Feedback visibility and close registration.
- Modal/Window focus behavior.

### Extensions/Motion

- Lifecycle order.
- Cached extension dispatch.
- Audio configuration remains local.
- Tween replacement/interruption.
- Binder push behavior.
- Cursor request handling.

### Layout

- Every mode.
- Gaps/padding/cell tokens.
- Wrap and flex metadata.
- Layout Preset application.
- CSS-generated static layout settings.

### Windows/Manager

- Registration and scene discovery.
- Window Group histories.
- Back priority.
- Focus select/restore.
- Modal blocker.

## 22.2 Mandatory Editor Tests

- Palette folder generation.
- Built-in key/default creation.
- Palette inheritance diagnostics.
- Skin Variant copying.
- Theme Studio edit/preview update.
- Atomic prefab menu instantiation.
- All shipped atomic prefabs validate.
- All samples validate after import.
- CSS import/report/re-import safety.
- UGUI conversion preservation/reporting.
- Optional integration compilation/configuration tests.

## 22.3 Performance Rules

- No avoidable managed allocations in stable state application.
- No managed allocations per active tween frame.
- Extensions are cached, not searched repeatedly during interaction.
- Layout stable state allocates nothing.
- Relayout cost is profiled and kept practical.
- Palette switching can refresh registered elements but should avoid gratuitous temporary allocation.
- Window stacks use reused collections.

Representative profile content:

```text
20-control menu
50-item wrapped list
100-cell grid
Styled Scroll View
Window + Modal + Popover flow
Repeated hover/press/toggle interaction
Palette switching component gallery
```

---

# 23. V2 Expansion Targets

V2 is explicitly deferred from v1:

- Multiple/nested Palette scopes.
- Full custom semantic token/style role authoring.
- DOTween adapter.
- Input prompt/controller glyph UI.
- Window dragging.
- Window resizing.
- Window minimize/maximize and potential docking.
- Virtualized/recycled Scroll/List/Grid.
- Navigation visualizer.
- Authored breakpoint/conditional responsive overrides.
- CSS media query/responsive mapping where justified.
- Backport to older Unity versions if the Unity 6 product is stable.

---

# 24. Release Criteria

V1 releases only when the selected scope is complete and polished.

## Runtime

- Palette/Skin/Key switching is reliable.
- Manager-free local rendering works.
- Full component set is usable.
- Layout modes are complete.
- Window/Modal/Back behavior works.
- No-GC tween system and v1 extensions are stable.
- Optional integrations work without polluting core dependencies.

## Designer Workflow

- Theme Studio is productive and accurate.
- CSS import is controlled and documented.
- Responsive Preview is usable.
- UGUI Conversion is safe and report-driven.
- Atomic prefabs are complete and valid.
- Neutral baseline assets are visually professional.
- Samples demonstrate practical games and application usage.

## Quality

- Runtime/editor tests pass.
- Shipped prefabs and samples validate.
- Performance/GC review completed.
- Public API and serialization schema reviewed/frozen.
- Documentation matches shipping functionality.

## Commercial

- Package is usable in internal projects without private fixes.
- Ready for Asset Store review.
- Feature presentation is supported by real sample content.
- Product is sufficiently complete to justify mid-priced-to-premium framework positioning.

---

# 25. Final Architecture Summary

The GPUI greenfield framework is built around this runtime model:

```text
GPUIManager controls one active Palette per scene.
GPUIPalette contains tokens, cursor setup, default Skin bindings and keyed replacement Skins.
Components may use:
- an explicit Skin,
- an opted-in Palette default Skin,
- or complete local appearance data.

Explicit Skins carry stable GPUISkinKey assets.
When the Palette changes, the component renders the active Palette replacement for that Key when present.
The authored Skin reference never changes.

Skins and local appearance share the same visual data model.
Skins own visual values and internal visual metrics.
Extensions own behavior such as audio, tween feedback, binders and tooltip triggers.

Elements share an IGPUIElement contract and a reusable runtime helper,
while inheriting from Unity classes appropriate to their actual behavior:
TextMeshProUGUI, Image, Selectable, Slider, TMP_Dropdown, TMP_InputField and ScrollRect.

Procedural graphics remain low-level rendering targets.
Prefabs define render hierarchy.
Skins apply compatible values to existing targets.

One flexible Layout Group handles core menu/list/grid layout use cases.
Windows and Window Groups under GPUIManager provide Back, focus and modal flow.
Theme Studio, CSS import, Responsive Preview and UGUI Conversion make the system a designer-facing product rather than only a code library.
```

This architecture should be implemented as a new package foundation. Earlier implementations may be mined for useful isolated algorithms or editor ideas only after they are evaluated against this specification.
