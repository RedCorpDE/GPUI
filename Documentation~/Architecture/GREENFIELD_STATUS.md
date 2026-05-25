# GPUI Greenfield Status

This file is the working reference for what has been completed in the active greenfield package. Update it whenever a milestone slice lands.

## Active Boundary

- Canonical plan: `Documentation~/Architecture/GPUI_GREENFIELD_MASTER_PLAN.md`
- Implementation notes: `Documentation~/Architecture/GREENFIELD_IMPLEMENTATION_NOTES.md`
- Legacy reference archive: `Legacy~/Rebuild1`

## Completed

### Package Boundary

- Rebuild1 runtime, editor, tests, docs, samples, and resources moved under `Legacy~/Rebuild1`.
- Active `README.md` now points contributors at the greenfield architecture and status.
- Package metadata targets Unity 6 and has no active sample entries until greenfield samples are rebuilt.

### Phase 1 Foundation

- `GPUISkinKey` stable ScriptableObject identity.
- Abstract `GPUISkin` base in `GPUI.SkinBase`.
- `GPUIPalette` with parent, tokens, cursor, default Skin bindings, keyed replacements, and imported raw token storage.
- Built-in v1 color, float, shadow, typography, and cursor tokens.
- Literal-or-token wrappers for color, float, and padding.
- Parent-safe palette resolver for tokens, defaults, and replacement skins.
- Runtime tests for child override, parent fallback, replacement, default Skin resolution, and parent cycle protection.

### Phase 2 Start

- Shared appearance data structures for visual, selectable, background, detail, shape, outline, shadow, and layout values.
- Base surface/selectable Skin classes.
- Initial component-specific Skin assets for text, image, icon, button, toggle, input, dropdown, slider, scroll view, window, tooltip, toast, badge, and progress.
- Runtime tests for Skin hierarchy identity and common appearance storage.

### Phase 3 Start

- Clean `GPUIShapeRect` and `GPUIShapeSector` procedural UGUI graphics reintroduced in `GPUI.Graphics` without rebuild1 style dependencies.
- `GPUIShapeRect` can apply greenfield `GPUIVisualAppearanceData`, including palette-resolved fill, radius, corner segments, outline, and shadow.
- Runtime test covers palette-driven shape appearance application.

### Core Runtime Start

- Greenfield `IGPUIElement` contract and shared runtime resolution helper.
- `GPUIElementResolver` implements manager-free local fallback, explicit Skin rendering, palette default opt-in, and keyed palette replacement behavior.
- Runtime tests cover local/default/explicit/replacement resolution through both direct calls and the element contract.
- Minimal `GPUIManager` owns the active scene Palette, registers/unregisters `IGPUIElement` instances, and refreshes registered elements on Palette changes.
- Runtime tests cover manager registration, Palette refresh, and unregister behavior.

### Display Elements Start

- `GPUIImage` derives from Unity `Image` and implements `IGPUIElement`.
- `GPUIText` derives from `TextMeshProUGUI` and implements `IGPUIElement`.
- `GPUIIcon` specializes image behavior for icon Skin defaults.
- `GPUIPanel` and `GPUIDivider` wrap `GPUIShapeRect` as procedural surface targets.
- Shared display appearance applier maps greenfield background/detail data onto UGUI/TMP targets.
- Runtime tests cover palette-default image skins, explicit text skins, and panel-to-shape Skin application.

### Selectable Controls Start

- `GPUIButton` derives from Unity `Button` and implements `IGPUIElement`.
- Button visuals resolve through explicit Skin, Palette replacement, Palette default, or local fallback via the shared resolver.
- Button state transitions map to greenfield selectable appearance states.
- Button can style a `GPUIShapeRect` background and optional TMP label.
- Runtime tests cover Palette default Skin application, pressed-state application, and label text color styling.
- `GPUIToggle` derives from Unity `Toggle` and implements `IGPUIElement`.
- `GPUIToggleGroup` wraps Unity `ToggleGroup` for the GPUI creation/API surface.
- Toggle visuals use the same selectable state path and can style a procedural checkmark target.
- Runtime tests cover Palette default toggle Skin application, checkmark visibility, and checkmark appearance application.
- `GPUIListItem` extends the button path with selected-state control.
- `GPUTab` and `GPUTabGroup` provide the first tab selection foundation without introducing window/navigation behavior yet.
- Runtime tests cover list item selected-state styling and tab group single-selection behavior.

### Complex Controls Start

- `GPUISlider` derives from Unity `Slider` and styles assigned track/fill/handle `GPUIShapeRect` targets.
- `GPUIInputField` derives from `TMP_InputField` and styles assigned background, value text, and placeholder targets.
- `GPUIDropdown` derives from `TMP_Dropdown` and styles assigned background, caption, and arrow targets.
- `GPUIScrollView` derives from Unity `ScrollRect` and styles assigned background, viewport, and scrollbar targets.
- Runtime tests cover skin application for slider, input field, dropdown, and scroll view wrapper targets.

### Feedback Display Start

- `GPUIBadge` styles a procedural badge surface and optional TMP label from `GPUIBadgeSkin`.
- `GPUIProgressBar` styles procedural track/fill targets from `GPUIProgressSkin` and applies normalized fill width.
- Runtime tests cover badge background/label styling and progress track/fill/value behavior.
- `GPUIProgressRing` styles a procedural sector target from `GPUIProgressSkin` and applies normalized radial progress.
- `GPUIProgressSpinner` adds a minimal rotating behavior on top of progress ring visuals.
- `GPUTooltip` and `GPUIToast` provide basic non-window feedback surfaces with TMP text targets.
- Runtime tests cover ring fill/value behavior plus tooltip/toast surface and text styling.

### Layout Foundation Start

- `GPUILayoutGroup` provides horizontal, vertical, grid, horizontal wrap, and vertical wrap modes.
- `GPUILayoutItem` stores preferred/minimum size and ignore-layout metadata.
- Runtime tests cover horizontal spacing, grid cell placement, and horizontal wrap row movement.
- `GPUILayoutPreset` stores reusable layout mode, alignment, padding, gap, and grid cell settings.
- Layout presets can resolve Palette float tokens for padding, spacing, and grid cell dimensions before applying to a `GPUILayoutGroup`.
- Runtime tests cover token-driven layout preset application.

### Window Foundation Start

- `IGPUIBackHandler` and `GPUIManager` back-handler registration provide the first manager-mediated Back flow.
- `GPUIWindow` styles a procedural window surface and optional TMP title from `GPUIWindowSkin`.
- `GPUIModal` extends `GPUIWindow` with modal scrim styling.
- Runtime tests cover window skin application, manager Back closing, and modal scrim appearance.
- `GPUIWindowGroup` provides explicit window registration, single active window display, and simple history-backed Back restoration.
- `GPUIPopover` provides a standalone closeable surface that participates in manager Back handling.
- `GPUIContextMenu` extends popover behavior with list-item registration and single selection.
- Runtime tests cover window-group selection/history, popover Back closing, and context-menu item selection.

### Theme Studio Foundation Start

- Active editor assemblies reintroduced as greenfield `GPUI.Editor` and `GPUI.ThemeStudio.Editor`.
- `GPUIPaletteAssetFactory` creates the managed Palette folder hierarchy from the plan, including token assets, Skin category folders, and layout folder.
- Root Palette creation seeds built-in color, value, shadow, typography, and cursor token entries with neutral defaults.
- Child Palette creation supports parent assignment with token entries present but overrides disabled for inheritance-first editing.
- `GPUIPaletteDiagnostics` reports parent cycles, missing token assets, duplicate/default replacement bindings, and empty binding slots.
- `GPUIThemeStudioWindow` provides the first UI Toolkit shell at `Window/GPUI/Theme Studio` with Palette discovery, Palette/child creation, selection, inspector hosting, token summary, color swatches, and diagnostics.
- Theme Studio's editor UX shell is now owned by `GPUIThemeStudioWindow.uxml` and `GPUIThemeStudioWindow.uss`, with C# binding behavior into named designer-editable slots.
- Theme Studio layout has been reworked from rebuild1 Skin Studio reference ideas into a greenfield toolbar, resizable split panes, sidebar asset navigation, details/editing column, and dedicated preview column.
- Theme Studio toolbar can ping or reveal the currently selected Palette, Skin, or Skin Key asset.
- Theme Studio inspector targeting now includes Skin Keys, so selected keys can be edited directly in the workbench.
- Theme Studio managed asset filters now use UXML-owned toolbar search fields, and toolbar commands disable when their target is unavailable.
- Theme Studio preview controls for Skin selection, preview state, and render command are now UXML-owned header controls.
- Theme Studio inspector target selector, Skin edit action area, scene selection area, and inspector host are now UXML-owned details-column slots.
- Theme Studio can pick the current Unity selection or a dragged scene object, resolve GPUI scene components, inspect them, and refresh their appearance against the selected Palette.
- Theme Studio Palette editing includes a focused color-token override editor backed by `GPUIPaletteEditingTools`.
- Theme Studio Skin editing now has explicit edit modes for preset actions, surface token editing, and selectable-state editing.
- Theme Studio CSS Import section can import token variables, static Layout Presets, and manually mapped selector Skins from a CSS `TextAsset`.
- `GPUISkinAssetFactory` creates concrete greenfield Skin assets in the managed Palette Skin folders and can bind them to Palette default Skin ids.
- Theme Studio can create Skin assets for the current Palette and optionally assign them as defaults.
- `GPUISkinKeyAssetFactory` creates managed Skin Key assets, assigns keys to authored Skins, creates independent Skin Variant copies, and upserts Palette replacement bindings.
- Theme Studio can create/assign Skin Keys, bind replacements, and create replacement variants for the selected Palette.
- `GPUIThemeStudioPreviewRenderer` renders a selected Skin through a hidden UGUI Canvas and greenfield `GPUIShapeRect` into an editor preview texture.
- Theme Studio can request an actual UGUI Skin preview for the selected Palette/Skin pair.
- Theme Studio preview state selection supports normal, highlighted, pressed, selected, and disabled selectable states.
- Theme Studio responsive preview selection supports phone portrait, phone landscape, tablet, desktop, and wide render targets.
- Theme Studio inspector targeting can switch between the selected Palette and selected preview Skin for direct asset editing.
- `GPUISkinPresetLibrary` seeds newly created Skins with token-driven starter appearances for text, images, surfaces, selectables, controls, windows, feedback, and progress.
- Editor tests cover selectable and progress Skin starter presets.
- `GPUIThemeStudioAssetIndex` scans the selected Palette folder for managed Skins and Skin Keys.
- Theme Studio asset tree now lists Skins and Skin Keys for the selected Palette and can select them into preview/inspector/replacement fields.
- Theme Studio asset tree search filters Skins by asset name, Skin type, and Skin Key metadata, and filters Skin Keys by name/display/category/description.
- `GPUISkinEditingTools` provides editor-safe Skin preset reset and selectable normal-state copy operations.
- Theme Studio Skin inspector actions can reset the selected Skin to its starter preset and copy normal state data across selectable preview states.
- `GPUISkinEditingTools` can copy any selectable state into any other selectable state, and the preview renderer reuses the same state lookup.
- Theme Studio Skin inspector actions expose selectable source/target state copy controls.
- `GPUISkinEditingTools` can apply Palette color tokens to a selectable state's background and detail/text/icon fields.
- Theme Studio Skin inspector actions expose focused selectable state fill/text token editing controls.
- `GPUISkinEditingTools` can apply Palette color tokens to base surface Skin background and detail/text/icon fields.
- Theme Studio Skin inspector actions expose focused surface Skin fill/text token editing controls.
- `GPUIManager` can discover scene GPUI elements/back handlers, tracks active cursor token state, and can apply Palette cursor definitions.
- `GPUIWindowGroup` can discover child windows for scene-authored groups.
- Palette diagnostics report default Skin type mismatches and replacement Skin Key mismatches.
- Formal API/serialization conventions, Theme Studio workflow recipe, and test coverage map docs have been added.
- Supported CSS import subset documentation has been added.
- `GPUICssImporter` parses CSS custom properties, maps known Palette color/value variables, stores unknown or unsupported variables as raw imported tokens, and returns an explicit import report.
- `GPUIUguiConverter` previews supported UGUI/TMP components and additively migrates compatible values/events into greenfield GPUI counterparts with a conversion report.
- UGUI conversion workflow documentation has been added.
- Optional `GPUI.InputSystem` assembly adds `GPUIInputSystemBackBridge` for Input Action driven manager Back routing without adding a core dependency.
- Input System integration documentation has been added.
- Optional `GPUI.Localization` assembly adds `GPUILocalizedText` for Unity `LocalizedString` to TMP/GPUI text binding without adding a core dependency.
- Localization integration documentation has been added.
- `GPUIAtomicElementFactory` creates greenfield Panel, Text, Image, Button, Toggle, and Progress Bar scene objects with visible local fallback appearances and wired UGUI/TMP targets.
- `GameObject/GPUI/...` creation menu entries instantiate the first atomic GPUI objects for designers.
- `GPUI.Motion` adds the first package-owned UI tween runtime with serializable parallel tracks, sequential steps, replacement on replay, completion events, unscaled-time support, and immediate completion.
- Tween tracks cover CanvasGroup alpha, Graphic color, RectTransform position/scale/rotation/size, ShapeRect radius/outline thickness, and ProgressBar value.
- `GPUIElementExtensions` caches element-adjacent extension implementations at registration/cache-refresh time and dispatches lifecycle, appearance, selectable state, interaction, and value callbacks without repeated hot-path component searches.
- `GPUI.Extensions` adds `GPUIEventRelay`, `GPUIAudioFeedback`, `GPUIAnimatorStateFeedback`, `GPUICursorHoverFeedback`, `GPUITweenStateFeedback`, and `GPUIVisibilityTransition`.
- Push-based binders now cover value-to-text, interactability, progress, and visibility updates through explicit methods and UnityEvent-friendly components.
- Extension/binder documentation, motion no-GC audit notes, release checklist, and a binders/feedback recipe have been added.
- Editor tests cover managed Theme Studio asset indexing.
- Editor tests cover Theme Studio asset filtering behavior.
- Editor tests cover the Theme Studio UXML layout asset and required slot contract, including toolbar command buttons and split-pane regions.
- Editor tests cover Skin preset reset and selectable normal-state copy editing actions.
- Editor tests cover arbitrary selectable state copy editing actions.
- Editor tests cover selectable state token editing actions.
- Editor tests cover surface Skin token editing actions.
- Editor tests cover CSS variable-to-Palette token import, unsupported raw-token preservation, selector-to-Skin replacement binding, and static Layout Preset creation.
- Editor tests cover UGUI conversion preview, button/image migration, and layout group mapping.
- Editor tests cover Palette folder creation, child Palette override behavior, Skin default binding, Skin Key assignment, replacement variant binding, and parent-cycle diagnostics.
- Editor tests cover atomic Button, Toggle, and Progress Bar factory wiring.
- Runtime tests cover tween parallel track interpolation, sequential step progression, replay replacement from current values, and graphic/shape/progress target tracks.
- Runtime tests cover cached extension state dispatch, tween state feedback, visibility transition completion, value-to-text binding, and progress binding.
- Optional runtime tests cover Input System Back bridge routing and unhandled-consume behavior.
- Optional runtime tests cover localized text application to explicit and local GPUI text targets.

## In Progress

- Release-gate validation in Unity.

## Sprint Ticket Snapshot

### Done

- GPUI-001: UPM package, assemblies, and test skeleton.
- GPUI-002: Naming, API, serialization, editor UX, and test conventions documented.
- GPUI-003: `IGPUIElement` contract and shared runtime resolver.
- GPUI-004 and GPUI-005: Unity-derived selectable and native UGUI/TMP component prototypes.
- GPUI-006: UGUI-rendered preview inside UI Toolkit Theme Studio.
- GPUI-010 through GPUI-018: Palette inheritance, tokens, Skin Keys, default/replacement resolution, wrapper values, appearance data, Skin hierarchy, Variant copy, and managed Palette folder creation.
- GPUI-019: Palette and Skin compatibility diagnostics.
- GPUI-020 through GPUI-026: Shape Rect, Shape Sector, text/image/icon/panel/divider display elements.
- GPUI-030 through GPUI-033: Theme Studio shell, UXML/USS layout, asset tree, toolbar commands, Palette/default/replacement editing, Skin edit modes, managed asset filtering, inspector hosting, and UGUI state/responsive preview.
- GPUI-034: Selected scene object local appearance inspection and refresh foundation.
- GPUI-035: Palette diagnostics foundation.
- GPUI-040 through GPUI-044: Selectable state foundation, button, toggle/group, list item, and tab/group.
- GPUI-060 through GPUI-065: Slider, dropdown, input, scroll view, badge, progress bar/ring/spinner.
- GPUI-070 through GPUI-072 and GPUI-074: Layout group modes, wrapped modes, layout item metadata, Palette-token layout values, reusable layout presets, and layout regression coverage.
- GPUI-073: Responsive preview.
- GPUI-080 through GPUI-087: Manager cursor/back/window responsibilities, scene discovery helpers, Window Groups, windows/modals, popover/context menu, tooltip/toast, and focus/back/history tests.
- GPUI-090 through GPUI-094: CSS subset docs, token/raw-token import, selector-to-Skin/Key mapping, static Layout Preset mapping, and explicit import reporting.
- GPUI-095: UGUI conversion preview and additive migration foundation.
- GPUI-096: Input System optional Back bridge.
- GPUI-097: Localization optional text binder.
- GPUI-027: Atomic object factory and `GameObject/GPUI/...` creation menu foundation.
- GPUI-007, GPUI-050, and GPUI-051: No-GC UI tween execution model, supported tween tracks, and direct parallel/sequential configuration foundation.
- GPUI-045 and GPUI-046: Extension caching/lifecycle plus Animator, Audio, Cursor, and Event feedback extensions.
- GPUI-052 and GPUI-053: Tween state feedback and visibility transition extensions.
- GPUI-054: No-GC motion/interaction audit notes and release profiling protocol.
- GPUI-066: Explicit push-based binder extensions.
- GPUI-103: Public architecture docs and first recipe suite for active greenfield workflows.

### Partial / Active

- None. Items previously listed here have either been completed for their current greenfield scope or reclassified as release-gate open work.

### Open

- GPUI-101: Full release-wide runtime/editor coverage and shipped-content validation.
- GPUI-100, GPUI-102, GPUI-104, and GPUI-105: Baseline shipped content, samples, API freeze, and release candidate work.

## Not Yet Done

- Baseline shipped prefab assets and sample content.
- Full Unity editor compile/test pass, no-GC Profiler capture, sample validation, API freeze sign-off, and release-candidate packaging.

## Verification Notes

- `git diff --check` has passed after each active slice.
- Unity batch compile is currently blocked while another Unity instance has `C:/Users/Redsh/PackageTestProject` open.
