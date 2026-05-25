# GPUI Test Coverage Map

This map tracks the current focused test coverage used while rebuilding the package.

## Runtime

- Palette inheritance, token fallback, default Skin resolution, replacement Skin resolution, and cycle protection.
- Skin hierarchy identity and common appearance storage.
- Shape Rect palette-driven appearance application.
- Element resolver local/default/explicit/replacement paths.
- Manager registration, Palette refresh, scene discovery, cursor token state, and unregister behavior.
- Display elements: image, text, icon, panel, divider.
- Selectable controls: button, toggle/group, list item, tab/group.
- Complex controls: slider, input, dropdown, scroll view.
- Feedback displays: badge, progress bar/ring/spinner, tooltip, toast.
- Layout group: horizontal, grid, wrapped placement, ignored children, larger child-set regression, and token-driven layout preset application.
- Windows: window, modal, group history, popover Back behavior, context-menu selection, and window group child discovery.
- Motion tween runner interpolation for parallel tracks, sequential steps, replay replacement, and graphic/shape/progress targets.
- Extensions and binders: cached selectable state dispatch, tween state feedback, visibility transition completion, value-to-text binding, and progress binding.

## Editor

- Palette folder hierarchy creation.
- Child Palette inheritance-first token setup.
- Skin creation/default binding.
- Starter Skin presets.
- Skin Key assignment, Variant creation, and replacement binding.
- Palette diagnostics for parent cycles, duplicate/missing bindings, default Skin type mismatch, and replacement Skin Key mismatch.
- Theme Studio asset indexing and filtering.
- Theme Studio UXML/USS layout contract, including responsive preview control slots.
- Theme Studio Skin editing helpers for reset, selectable-state copy, selectable-state token editing, and surface token editing.
- CSS import token mapping, raw-token preservation, unsupported known-token reporting, selector-to-Skin/Key mapping, replacement binding, static Layout Preset mapping, and Theme Studio UXML slot coverage.
- UGUI conversion preview, button/image migration, and horizontal/vertical layout group mapping.
- Atomic Button, Toggle, and Progress Bar factory wiring.
- Optional Input System Back bridge routing and consume-unhandled behavior.
- Optional Localization text binding to explicit and local GPUI text targets.

## Remaining Coverage

- Full packaged prefab asset validation.
- Full no-GC profiling in Unity Profiler.
- Release-wide shipped content and sample validation.
