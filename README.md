# GPUI - Designer UI Framework for UGUI/TMP

GPUI is a modular, designer-first Unity UI framework for UGUI and TextMeshPro. The v1 package focuses on procedural shape graphics, drag-and-drop skins, flex-style layout, editor skin previews, CSS-to-skin import, and clean editor tooling without hard third-party runtime dependencies.

Runtime UI is UGUI/TMP only. UI Toolkit is used only for editor tooling such as Skin Studio.

## Package Structure

- `Runtime/Core`: shared state, base behaviours, canvas/palette roots.
- `Runtime/Shapes`: MaskableGraphic-based procedural UGUI graphics.
- `Runtime/Skins`: palettes, typography, shape styles, border/shadow styles, and component skins.
- `Runtime/Components`: designer-facing UGUI/TMP controls such as buttons, toggles, text, panels, cards, inputs, sliders, tabs, windows, tooltips, toasts, context menus, progress, and safe-area panels.
- `Runtime/Layout`: flex-style layout group, layout element metadata, and layout presets.
- `Runtime/Navigation`: screen, modal, and back-handler primitives.
- `Runtime/Animation`: lightweight built-in animation helpers.
- `Runtime/Optional`: optional Localization and Input System adapters behind defines.
- `Editor`: setup, skin studio, CSS import, validation, prefab factory, and conversion tools.
- `Samples~`: generic, legally clean samples for menus, HUDs, themes, and CSS import.
- `Documentation~`: recipe-style package documentation.

## Current Package Status

This pass establishes the clean v1 foundation:

- Modular `GPUI.*` assemblies.
- A `GPUIShapeRect` procedural UGUI graphic with shape style support.
- A basic `GPUIFlexLayoutGroup` for row, column, wrapping, gaps, padding, and alignment.
- Drag-and-drop skin assets for text, buttons, windows, and components.
- `GPUIButton`, `GPUIText`, inputs, sliders, progress, tabs, tooltips, toasts, context menus, and safe-area panels through `GameObject/GPUI`.
- Palette propagation through `GPUIPaletteController`.
- CSS import generation for palettes, skins, shape/border/shadow styles, and flex layout presets, with an import report for unsupported CSS.
- Runtime/editor test scaffolding for core behavior.
- Default palette generation from Setup Wizard and UI Toolkit Skin Studio.
- GameObject factory coverage for the current component library.

Legacy source is kept out of the base v1 assemblies so the package can compile in a clean Unity project without third-party dependencies.

## Quick Start

1. Create a Canvas and EventSystem in a Unity project with UGUI and TextMeshPro installed.
2. Open `Tools/GPUI/Setup Wizard` and create a starter palette, or open `Tools/GPUI/Skin Studio`.
3. Create controls from `GameObject/GPUI`.
4. Assign skins directly in inspectors, or add `GPUIPaletteController` and apply a `GPUISkinPalette` to child GPUI components.

## Editor Tools

- `Tools/GPUI/Skin Studio`: browse palettes, create skins, create derived skins, assign palette defaults, and preview skin data.
- `Tools/GPUI/CSS Import Wizard`: import the supported design-token CSS subset into editable GPUI assets.
- `Tools/GPUI/Validator`: check scenes and assets for missing references and package issues.
- `GameObject/GPUI`: create ready-to-wire UGUI/TMP components.

## License

GPUI is licensed under the Unity Asset Store EULA. See `LICENSE.md` for the package license note.
