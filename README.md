# RedCorp GPUI

RedCorp GPUI is a greenfield Unity 6 uGUI/TextMeshPro package for designer-friendly, themeable UI. This pre-RC focuses on a complete core workflow: semantic tokens, theme-owned styles, theme scopes, procedural shapes, text/images/buttons, basic controls, visibility/tweening, layout, generated prefab templates, and a UI Toolkit/UXML Theme Studio.

## Quick Start

Open **Window > RedCorp GPUI > Setup Diagnostics**, then **Create Starter Kit**. Add the editable native control sample from **GameObject > UI > RedCorp GPUI > Starter Gallery**. The kit creates Light/Dark themes, shared roles and semantic tokens under Assets; repeat commands preserve authored assets. See the [5-minute, 30-minute and first-day quick start](Documentation~/QUICK_START.md) and [serialized asset upgrade notes](Documentation~/ASSET_UPGRADE.md).

For manual authoring:

1. Create a `UiTheme` asset from `Assets > Create > RedCorp GPUI > Theme`.
2. Create token and role assets from the `RedCorp GPUI` asset menus.
3. Open `Window > RedCorp GPUI > Theme Studio` to inspect themes, create color/spacing token assets, set or remove token mappings, create matching roles, create or replace style assets, review validation messages, and preview states.
4. Add a `UiThemeScope` to a Canvas or UI subtree and assign a theme.
5. Create objects from `GameObject > UI > RedCorp GPUI`.

## Pre-RC Scope

Included:

- Token assets and typed token values.
- Theme-owned style assets with role-based replacement.
- Theme scopes and project settings fallback.
- `UiRectShape`, `UiShadow`, `UiPanel`, `UiText`, `UiImage`, `UiButton`, `UiToggle`, `UiProgressBar`, `UiSlider`, `UiInputField`, `UiDropdown`, and `UiAutoLayout`.
- UI Toolkit/UXML-backed Theme Studio with token mapping, style creation, role assignment, validation, and preview-state controls.
- Generated editable prefab templates for the core and first expanded control set.
- Focused runtime/editor tests for the core workflow.

Deferred from this pre-RC:

- Advanced control polish beyond Toggle, Progress Bar, Slider, Input Field, and Dropdown.
- Windows/dialogs/tabs.
- CSS variable importer.
- Optional Input System and Localization bridges.
- Final Asset Store sample pack and no-GC profiler sign-off.

## Requirements

- Unity 6000.3 or newer.
- The editor-matched Unity uGUI core package (TextMeshPro is included from uGUI 2.0 onward).
- TMP Essential Resources in the project for rendered examples.

For user-editable prefab templates, use `Window > RedCorp GPUI > Create Sample Prefab Templates`. Templates are generated under `Assets/RedCorp GPUI/Prefab Templates`; package contents and existing templates are not overwritten.
