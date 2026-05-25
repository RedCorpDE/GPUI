# GPUI

GPUI is being rebuilt as a greenfield Unity 6 package for UGUI and TextMeshPro.

The canonical architecture lives in `Documentation~/Architecture/GPUI_GREENFIELD_MASTER_PLAN.md`.
The active runtime currently contains only the new foundation: Skin Keys, Palette assets, token resolution, base Skin identity, shared appearance data, and the first Skin hierarchy.

## Greenfield Boundary

Rebuild1 material has been moved to `Legacy~/Rebuild1`.

Use it only as reference material for:

- procedural mesh generator ideas, especially Shape Rect, Shape Sector, and progress-style renderers;
- Skin Studio workflow ideas;
- behavior examples that still match the greenfield master plan.

Do not treat rebuild1 runtime APIs, prefabs, samples, editor windows, or asset schemas as the active package contract.

## Active Package Structure

- `Runtime/Palettes`: `GPUIPalette`, token assets, token wrappers, Skin Key/default/replacement resolution.
- `Runtime/Palettes/SkinKeys`: stable `GPUISkinKey` assets.
- `Runtime/Graphics`: greenfield procedural UGUI graphics.
- `Runtime/Skins/Base`: minimal abstract Skin identity shared by palettes and concrete Skins.
- `Runtime/Skins`: greenfield appearance data and concrete Skin hierarchy.
- `Runtime/Elements`: first native UGUI/TMP element wrappers.
- `Runtime/Motion`: package-owned UI tween runtime.
- `Runtime/Extensions`: cached lifecycle/feedback extension components and push binders.
- `Editor/PaletteCreation`: greenfield Palette folder and token asset creation.
- `Editor/ThemeStudio`: first UI Toolkit Theme Studio shell.
- `Editor/Validation`: Palette diagnostics used by Theme Studio.
- `Tests/Runtime/Palettes`: focused tests for palette resolution and Skin hierarchy contracts.
- `Tests/Editor`: focused editor tests for Palette asset creation and diagnostics.
- `Documentation~/Architecture`: canonical plan and implementation notes.
- `Documentation~/Architecture/CSS_IMPORT_SUPPORTED_SUBSET.md`: supported CSS import subset and preservation rules.
- `Documentation~/Architecture/UGUI_CONVERSION_WORKFLOW.md`: supported UGUI conversion workflow and safety boundary.
- `Documentation~/Architecture/INPUT_SYSTEM_INTEGRATION.md`: optional Input System assembly and Back bridge.
- `Documentation~/Architecture/LOCALIZATION_INTEGRATION.md`: optional Localization text binder.
- `Documentation~/Architecture/MOTION_TWEEN_RUNTIME.md`: active tween runtime scope and allocation boundary.
- `Documentation~/Architecture/EXTENSIONS_AND_BINDERS.md`: extension lifecycle, built-in feedback, and push binders.
- `Documentation~/Architecture/MOTION_NO_GC_PROFILE.md`: current no-GC audit notes and release profiling protocol.
- `Documentation~/Architecture/RELEASE_CHECKLIST.md`: API freeze, shipped-content, and release candidate gates.
- `Documentation~/Recipes`: designer/developer workflow recipes.

## Current Status

Implemented:

- Unity 6 package metadata.
- Greenfield architecture documentation.
- Parent-safe Palette resolution.
- Explicit Skin replacement resolution without mutating authored Skin references.
- Default Skin binding resolution.
- Literal-or-token value wrappers.
- Base, surface, selectable, and first component-specific Skin assets.
- Clean `GPUIShapeRect` and `GPUIShapeSector` procedural graphics, reintroduced without rebuild1 style dependencies.
- First display elements: `GPUIImage`, `GPUIText`, `GPUIIcon`, `GPUIPanel`, and `GPUIDivider`.
- First selectable controls: `GPUIButton`, `GPUIToggle`, and `GPUIToggleGroup`.
- First complex control wrappers: `GPUISlider`, `GPUIInputField`, `GPUIDropdown`, and `GPUIScrollView`.
- First feedback displays: `GPUIBadge`, `GPUIProgressBar`, `GPUIProgressRing`, `GPUIProgressSpinner`, `GPUTooltip`, and `GPUIToast`.
- First layout foundation: `GPUILayoutGroup`, `GPUILayoutItem`, and token-driven `GPUILayoutPreset`.
- First window foundation: `GPUIWindow`, `GPUIModal`, `GPUIWindowGroup`, `GPUIPopover`, `GPUIContextMenu`, and manager-mediated Back handling.
- First Theme Studio foundation: Palette folder creation, seeded token assets, managed Skin/Skin Key browsing, toolbar filtering, scene-object inspection, starter Skin presets, surface/selectable Skin editing and token actions, Skin asset creation/default binding, Skin Key/replacement variant authoring, Palette diagnostics, CSS import controls, and the UXML/USS-backed `Window/GPUI/Theme Studio` shell with toolbar asset commands, split panes, UXML-owned preview/inspector controls, UGUI ShapeRect preview rendering, selectable-state preview, and responsive render target selection.
- First CSS import foundation: CSS custom-property parsing, known Palette color/value token mapping, raw imported token preservation, manual selector-to-Skin/Key mapping, static Layout Preset mapping, and explicit import reports.
- First UGUI conversion foundation: report-first conversion preview and additive migration from common UGUI/TMP components into GPUI counterparts.
- First optional Input System foundation: Input Action Back bridge into `GPUIManager`.
- First optional Localization foundation: Unity `LocalizedString` binder for TMP/GPUI text.
- First atomic object creation foundation: `GameObject/GPUI/...` menu entries and factory-created Panel, Text, Image, Button, Toggle, and Progress Bar objects.
- First motion foundation: package-owned UI tween runner with parallel tracks, sequential steps, replay replacement, and UGUI/GPUI target tracks.
- First extension foundation: cached extension dispatch, event relay, audio/animator/cursor feedback, tween state feedback, visibility transitions, and explicit push binders.
- Formal API/serialization conventions, Theme Studio workflow notes, and a test coverage map.

Next implementation phases should continue from the master plan, not from the legacy package layout.
