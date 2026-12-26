# RedCorp GPUI

RedCorp GPUI is a greenfield Unity 6 uGUI/TextMeshPro package for designer-friendly, themeable UI. This release candidate focuses on a complete core workflow: semantic tokens, theme-owned styles, theme scopes, procedural shapes, text/images/buttons, basic controls, visibility/tweening, layout, generated prefab templates, and a UI Toolkit/UXML Theme Studio.

## Quick Start

Open **Red Corp > Modular General Purpose UI Framework > Setup Diagnostics**, then **Create Starter Kit**. Add the editable native control sample from **GameObject > UI > Red Corp > Modular General Purpose UI Framework > Starter Gallery**. The kit creates Light/Dark themes, shared roles and semantic tokens under Assets; repeat commands preserve authored assets. See the [5-minute, 30-minute and first-day quick start](Documentation~/QUICK_START.md) and [serialized asset upgrade notes](Documentation~/ASSET_UPGRADE.md).

For manual authoring:

1. Create a `UiTheme` asset from `Assets > Create > Red Corp > Modular General Purpose UI Framework > Theme`.
2. Create token and role assets from the `Assets > Create > Red Corp > Modular General Purpose UI Framework` asset menus.
3. Open `Red Corp > Modular General Purpose UI Framework > Theme Studio` to inspect themes, create color/spacing token assets, set or remove token mappings, create matching roles, create or replace style assets, review validation messages, and preview states.
4. Add a `UiThemeScope` to a Canvas or UI subtree and assign a theme.
5. Create objects from `GameObject > UI > Red Corp > Modular General Purpose UI Framework`.

## Release candidate scope

Included:

- Token assets and typed token values.
- Theme-owned style assets with role-based replacement.
- Theme scopes and project settings fallback.
- `UiRectShape`, `UiShadow`, `UiPanel`, `UiText`, `UiImage`, `UiButton`, `UiToggle`, `UiProgressBar`, `UiSlider`, `UiInputField`, `UiDropdown`, `UiAutoLayout`, composed `UiCard`, `UiToolbar` and scoped `UiModal`, plus `UiTab` / `UiTabs` and local `UiToastHost` / `UiToastView`.
- UI Toolkit/UXML-backed Theme Studio with token mapping, style creation, role assignment, validation, and preview-state controls.
- Generated editable prefab templates for the core and first expanded control set.
- Focused runtime/editor tests for the core workflow.

Deferred from this release candidate:

- Advanced control polish beyond Toggle, Progress Bar, Slider, Input Field, and Dropdown.
- Arbitrary window stacks, nested dialogs and drawers.
- CSS variable importer.
- Optional Localization bridge.
- Final Asset Store sample pack and no-GC profiler sign-off.

## Composed components and patterns

Create a Card or Toolbar from **GameObject > UI > Red Corp > Modular General Purpose UI Framework**. Card provides Header, Content and Footer slots; Toolbar provides Leading and Trailing action groups and a flexible Spacer. Both reuse native GPUI layout and style primitives. To exercise the real components, add **Patterns > Settings Panel Reference**, using the editable Light/Dark starter themes, a live slider/progress display and real native action navigation. Add **Patterns > Modal Reference** for the editable local modal with real opening, dismissing, native cancel and restored background focus. Add **Patterns > Settings Tabs Reference** for editable native manual-activation tabs, real theme actions and state-retaining preview controls. Add **GameObject > UI > Red Corp > Modular General Purpose UI Framework > Toast Host** to create a real local notification stack, with editable inactive view, queue/expiry and PlayMode inspector preview. See the [design-system parity map and authoring guide](Documentation~/DESIGN_SYSTEM.md).

## Requirements

- Unity 6000.5 minimum; Unity 6.7 LTS is the intended production validation target.
- The editor-matched Unity uGUI package (2.5.x for 6.5; 2.6.x for 6.6; 2.7.x for 6.7). TextMeshPro is included; do not install a separate legacy TMP package.
- Input System package `com.unity.inputsystem` 1.20.1 (installed by GPUI); set **Active Input Handling** to **Input System Package (New)** and use an `InputSystemUIInputModule` on the scene EventSystem.
- TMP Essential Resources in the project for rendered examples.

For user-editable prefab templates, use `Red Corp > Modular General Purpose UI Framework > Create Sample Prefab Templates`. Templates are generated under `Assets/RedCorp GPUI/Prefab Templates`; package contents and existing templates are not overwritten.

See the [release-candidate validation checklist](Documentation~/RELEASE_CANDIDATE.md) for clean installation, actual PlayMode/player testing and experimental CoreCLR testing. The candidate is not yet a tested compatibility or performance guarantee. The current [license](LICENSE.md) is an internal evaluation placeholder, not a commercial distribution grant.
