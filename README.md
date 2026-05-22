# GPUI - Designer UI Framework for UGUI

GPUI is being rebuilt as a modular, designer-first Unity UI framework for UGUI and TextMeshPro. The v1 direction is procedural shape graphics, drag-and-drop skins, flex-style layout, live editor previews, CSS-to-skin import, and clean editor tooling without required Odin, LitMotion, Hextant, DOTween, Localization, Input System, or Git URL package dependencies.

## Package Structure

- `Runtime/Core`: shared state, base behaviours, canvas/palette roots.
- `Runtime/Shapes`: MaskableGraphic-based procedural UGUI graphics.
- `Runtime/Skins`: palettes, typography, shape styles, border/shadow styles, and component skins.
- `Runtime/Components`: designer-facing UGUI/TMP controls such as buttons, toggles, text, panels, and cards.
- `Runtime/Layout`: flex-style layout group, layout element metadata, and layout presets.
- `Runtime/Navigation`: screen, modal, and back-handler primitives.
- `Runtime/Animation`: lightweight built-in animation helpers.
- `Runtime/Optional`: optional Localization and Input System adapters behind defines.
- `Editor`: setup, skin studio, CSS import, validation, prefab factory, and conversion tools.
- `Samples~`: generic, legally clean samples for menus, HUDs, themes, and CSS import.
- `Documentation~`: recipe-style package documentation.

## First Pass Status

This pass establishes the clean v1 foundation:

- Modular `GPUI.*` assemblies.
- A `GPUIShapeRect` procedural UGUI graphic with shape style support.
- A basic `GPUIFlexLayoutGroup` for row, column, wrapping, gaps, padding, and alignment.
- Drag-and-drop skin assets for text, buttons, windows, and components.
- `GPUIButton`, `GPUIText`, inputs, sliders, progress, tabs, tooltips, toasts, context menus, and safe-area panels through `GameObject/GPUI`.
- Palette propagation through `GPUIPaletteController`.
- CSS import generation for palettes, basic skins, and flex layout presets.
- Runtime/editor test scaffolding for core behavior.
- Default palette generation from Setup Wizard and Skin Studio.
- GameObject factory coverage for the current core component library.

Legacy source is kept out of the base v1 assemblies so the package can compile in a clean Unity project without third-party dependencies.
