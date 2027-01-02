# Changelog

## 1.0.0-rc.1

- Extend the existing UiAutoLayout group with Grid, independent token-backed horizontal/vertical spacing, native-style child force expansion, opt-in child scale and reverse arrangement. Uniform cells support fixed rows/columns, flexible wrapping, fill sizing and native start axis/corner. Existing direction values, style assets, serialized fields, wrap reflow and sizing behaviors remain unchanged by default. Added dedicated conditional style controls and grid/linear runtime regression coverage.

- Add dedicated GPUI inspectors for all native-derived controls and graphics, panel, progress bar, toast view and tab. Named GPUI style and component-reference sections preserve native Unity/TMP content, navigation and event editors, support multi-object serialized editing, and expose actual layout style sources rather than editable resolved caches. No runtime assembly, serialized field or package dependency changes.

- Retire native dropdown popups and blockers on disable before deferred destruction can reactivate them during a same-frame reopen. Move the latest-request tween regression into the actual Player test assembly and wait for bounded native update completion rather than a fixed wall-clock sleep across Editor/Play Mode transitions.

- Existing Gradient, Corner Radius, Border and Shadow token mappings now drive actual shared GPUI surface styles and control states, with unchanged literal fallbacks for unmapped or unset tokens. Theme Studio exposes the native surface/asset token mappings and previews resolved border/radius and gradient midpoint.

- Local modality now rejects active independent background Canvas sorting boundaries which bypass native CanvasGroup raycast filtering. Revalidates synchronous opening callbacks and closes on a later unsafe native background change, without modifying unrelated canvases or inactive dropdown templates.

- Unified editor tools, scene creation, asset creation, components and project settings under the Red Corp / Modular General Purpose UI Framework menu hierarchy. Existing namespaces, type identities, generated-asset paths and saved references are unchanged.

- UiText and native TMP control slots share text styling, including the native named TMP style selector. Theme stylesheet swaps, missing names and clearing a binding now restore the previous authored native selection instead of retaining the last theme sheet; raw dropdown options carry the template baseline.

- Tabs, toolbar action links and modal cancel forwarding accept ordinary native uGUI Buttons as well as styled UiButtons, retaining native submit, navigation and cancel events. UiTab.Button, UiToolbar.Actions and ConfigureNavigation use the native Button type; see the asset upgrade notes for explicit API typing.

- Button, Slider and Toggle styling now derives active selection/disabled state from native uGUI Selectable instead of maintaining separate cached state. Native instant-clear behavior and GPUI theme/scale/checkmark visual ownership remain intact.

- Visibility Controller now recaptures current author-owned interaction/raycast/layout flags when refreshed or re-enabled while visible, retaining its original snapshot while hidden. Synchronous native CanvasGroup/focus callbacks can reverse a visibility transition without capturing partial state or leaving a stale tween/focus release; repeated reversals are bounded and the newest pending request is deferred.

- Native dropdowns now keep the actual expanded popup option text and authored item-background slots synchronized with their current theme and style. Native selection/navigation, scrolling and closing remain unchanged; temporary option references are released through TMP's native list lifecycle and disable hooks.

- Input System 1.20.1 is now a required package dependency. Scene authoring adds a typed InputSystemUIInputModule, preserves existing host action bindings and diagnoses missing/disabled modules. The legacy input fallback and reflective optional module selection are removed; GPUI controls keep native uGUI event dispatch without private action maps.

- Corrected EditMode-to-PlayMode fixtures to restore unique asset paths after domain reload, and allocate the native Toggle callback closure only once Play mode is entered. Preview isolation now explicitly moves hidden temporary objects into the owned scene before attaching controls, including the existing Settings Tabs reference. Ignore only stale deleted-asset GUIDs when checking Project Settings collisions. Defer Toggle authoring lifecycle refreshes to the editor update queue, persist the configured CanvasGroup on generated checkmarks, and keep native runtime ownership unchanged.

- Fixed Unity 6.7 test fixture composition: each native Selectable/Graphic gets its own GameObject, and failed assertions cannot leave the fixture alive to trigger later validation. A Panel on an incompatible Graphic reports a bounded diagnostic instead of dereferencing a failed background creation. Existing starter gallery and menu tests use a true isolated preview scene with Unity's explicit-scene ObjectFactory (6.5+), so an untitled unsaved host scene no longer blocks authoring or requires saving it.

- Classified capture-free layout selectors, the private fallback tween curve and editor-owned validation subscriptions as intentionally domain-lifetime state for Unity 6.5+. Discard queued authoring refreshes across mode transitions, restore the configured project default (including no asset) after play, and make authoring subscription registration idempotent. Added focused Editor lifecycle callback regressions; actual consecutive domain-reload-off Play sessions remain a verification gate.

- Made modal opening/closing atomic across synchronous native CanvasGroup and activation callbacks, preserving externally assigned focus during dismissal and closing if the host raycaster disappears. Deferred replacement after externally destroyed toast views so scene teardown does not instantiate queued notifications. Restored a pressed slider handle's original scale when its native handle reference is removed.

- Corrected native uncontrolled child measurement and maximum dimensions, flexible-only shrink/grow reflow, finite provider priority resolution and capped flex redistribution. Vertical wrapping retains the horizontal column partition when a parent drives height during the vertical pass, then requests native reflow instead of overlapping columns or writing horizontal geometry in the vertical pass.

- Corrected empty nested theme-scope inheritance and same-role replacement fallback for controls referencing retired theme-owned style assets. Explicit sprite-token null values now clear the prior image instead of retaining a previous theme's sprite.
- Preserved the native Toggle animator callback's prior logical state while GPUI owns checkmark opacity. Added nested-scope, asset reimport, sprite-token and unchanged native animation-state regressions.

- Added bounded local UiToastHost/UiToastView with FIFO acceptance, unscaled visible-time expiry, focused-toast pause, dismiss/clear, host disable cleanup, plain text, semantic tone token references and optional existing tween entrance. No global input or gameplay dependencies.
- Added actual editable Toast Host menu/template, inspector configuration and PlayMode preview; authored Player queue/expiry/focus and Editor prefab regression tests. Unity execution remains a release gate.

- Added native UiTab/UiTabs composition with stable unique tab keys, explicit owned panels, independent selected indicators, manual button activation, scoped focus handoff and listener cleanup. Existing Card, Toolbar, native navigation and theme tokens remain the foundation.
- Added editable Settings Tabs Reference with real theme and preview controls, inspector validation and actual prefab/PlayMode regression specifications. Removed the deprecated FindObjectsSortMode overload from Editor scene refresh. Actual Unity execution of this increment remains a release gate.

- Added an explicit single-overlay UiModal host for bounded local uGUI interactions. It blocks the owned background, preserves interaction/raycast settings, restores focus, and has optional native button cancel forwarding—without global input, gameplay or overlay managers.
- Added editable Card/Toolbar-based Modal Reference with actual Button UnityEvents and inspector validation. Added player lifecycle/focus/cancel and editor prefab-reference regression tests; actual Unity execution remains a release gate.

- Added composable Card regions and Toolbar action groups with native layout and explicit, opt-in horizontal button navigation. Shared theme roles and spacing remain the single source of styling; no separate window framework or input manager.
- Added validated inspector controls, editable menu/template authoring and a functional Settings Panel reference using the real starter themes, slider and meter. Added source-level and Unity test coverage for prefab persistence, layout and navigation; see release gates.

- Raised the package floor to Unity 6000.5, with editor-matched bundled uGUI/TMP. Added the versioned native layout maximum-size contract introduced by uGUI 2.6, including capped flexible-space redistribution.
- Idle tween runners no longer update each frame; overlapping and nonfinite transitions are bounded. Control transitions preserve the authored scale and restore it on disable.
- Visibility transitions preserve authored interaction and layout-ignore flags, and support explicit focus handoff when hiding a selected subtree.
- Reused procedural mesh buffers and excluded decorative shadows from layout and raycasts. Added a real Player-compatible smoke test assembly; editor/player/runtime profiling remain release gates.
- Documented the exact Unity 6.5 and 6.7 rehearsal matrix and experimental CoreCLR scope. No commercial licensing or compatibility guarantee is implied.

- Added one-click project-owned starter kit with editable shared tokens/roles, Light/Dark themes and native interactive gallery; repeated creation never overwrites existing assets.
- Added setup diagnostics, explicit project default/preload configuration, and color swatches, token editing, typed role filtering and state/contrast previews in Theme Studio.
- Established matching script identities for concrete token/role/style assets while preserving original aggregate metadata and the original settings script GUID. Added asset identity/reimport tests and documented external pre-RC migration gates.

- Corrected uGUI assembly references and removed the separate legacy TMP dependency.
- Unified native dropdown template generation and hierarchy-menu creation, including the scrollable option list, caption and target graphics.
- Preserved user-generated templates in the project's Assets folder instead of writing to a package cache.
- Selected the enabled input backend when creating a scene EventSystem; reusable prefab stages do not create scene input infrastructure.
- Made new scale/alpha requests replace earlier requests on the same target/property and removed static runner retention.
- Deferred GPUI validation-triggered preview work and events to the main editor thread, refreshed controls when directly reparented and avoided re-resolving independent nested scopes.
- Corrected horizontal/vertical auto-layout min/preferred/flexible metrics, padding, alignment, single-axis placement and constrained wrapping; enabled scope fallback and ancestor movement notifications without a per-frame runtime manager.
- Added regression tests for generated dropdown structure, actual option selection, and overlapping transitions. Unity execution is required before release.

## 1.0.0-pre.1

- Added the greenfield RedCorp GPUI package shell.
- Added runtime foundations for tokens, themes, roles, styles, theme scopes, shapes, simple components, visibility, tweening, and layout.
- Added UI Toolkit/UXML Theme Studio shell.
- Added GameObject creation menus and pre-RC sample guidance.
- Added focused runtime and editor tests.
- Added first expanded control styles/components for Toggle, Progress Bar, Slider, Input Field, and Dropdown.
- Hardened Theme Studio role creation, role validation, style replacement, runtime behavior tests, and menu fallback coverage.
