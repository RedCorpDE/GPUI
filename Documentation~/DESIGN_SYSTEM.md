# GPUI design-system direction

GPUI is the Unity counterpart to RedCorp React UI, not a web framework port or a gameplay system. The inspected RedCorp-React-UI source at commit [1242313c](https://github.com/RedCorpDE/RedCorp-React-UI/tree/1242313cd2e5fea013919028f9142949656663d5) provides concrete references: [Card composition](https://github.com/RedCorpDE/RedCorp-React-UI/blob/1242313cd2e5fea013919028f9142949656663d5/packages/ui-web/src/components/Card/Card.tsx), [Toolbar](https://github.com/RedCorpDE/RedCorp-React-UI/blob/1242313cd2e5fea013919028f9142949656663d5/packages/ui-web/src/components/Toolbar/Toolbar.tsx), [WorkspaceLayout](https://github.com/RedCorpDE/RedCorp-React-UI/blob/1242313cd2e5fea013919028f9142949656663d5/packages/ui-web/src/page-patterns/WorkspaceLayout/WorkspaceLayout.tsx) and [ownership/UX standards](https://github.com/RedCorpDE/RedCorp-React-UI/blob/1242313cd2e5fea013919028f9142949656663d5/docs/development-standards/standards/ui-ux.md).

| React library concept | GPUI native equivalent | Status |
|---|---|---|
| Tokens and brand scopes | Typed Unity token assets, theme-owned style assets and roles, scoped theme lookup | Existing; real Unity test pending |
| Typography / images | UiText (TMP), UiImage, authored styles | Existing |
| Stack / Inline | UiAutoLayout vertical/horizontal/wrapping | Existing; native max dimensions in RC |
| Grid / container | Native RectTransform + layout primitives; no new GPUI grid yet | Gap |
| Basic inputs/buttons | Native selectable subclasses, progress, toggle, slider, text input and dropdown | Existing |
| Card with explicit Header, Content and Footer | UiCard + UiPanel + UiAutoLayout; independently editable slots | This increment |
| Toolbar groups / flexible spacer | UiToolbar + native layout; explicit button action navigation | This increment |
| Settings layout reference | Native composed Settings Panel reference | This increment; not a settings persistence module |
| Modal/drawer / toast / transient feedback | UiModal local host and native cancel forwarding; other overlays/toasts deferred | This increment (bounded modal) |
| Collection, record, dashboard, wizard, workspace patterns | Compose audited native primitives first | Deferred |
| Icons and accessibility semantics | User-owned sprites and native selectables; no licensed shared icon import or screen-reader claim | Gap |

## Rules for Unity consumers

- Tokens and roles → native styled primitives → composed components and editable patterns → product systems. A generic component never owns gameplay, persistence or business commands. No new package simply to mirror an npm package.
- Keep one component/script with matching Unity script filename and stable metadata. Preserve prefab/asset identity. Use project-owned assets and explicit user commands.
- Use UiPanel and UiAutoLayout for layout, UiText for text, UiButton/UiSlider and other existing native controls. Assign an authored role explicitly; use local style for a structural variant while referencing semantic token assets. Do not select arbitrary styles from a theme with several roles. No global command, input or navigation manager.
- Prefer visible, labelled controls. Icons need meaningful accessible alternatives; keyboard and controller interaction should be explicit and tested. Native uGUI/TMP rendering/input constraints differ from HTML: no ARIA, CSS, browser breakpoints or WCAG compliance claim.
- Keep runtime text supplied by consumers/localization. The English settings-reference strings and editor generation labels are examples, not translated product copy. Optional Unity Localization integration, icon catalogue/licensing, screen-reader support and reduced-motion review are future gates.
- Match the actual package and Unity API, not web API names. Verify Unity 6.5/6.7 and the experimental desktop CoreCLR path using the [RC checklist](RELEASE_CANDIDATE.md).

## Card

**GameObject > UI > RedCorp GPUI > Card** creates a Panel surface with vertical Auto Layout, Header, Content and Footer regions. Slots are ordinary editable RectTransforms. Add existing GPUI controls to the relevant slot. The root shape does not block unrelated pointer events. Footer starts inactive because it has no dummy action; activate it when adding real actions. The body LayoutElement's flexible height owns the optional footer-bottom behavior. Toggle **Footer at bottom** in the Card inspector or call `SetFooterBottom`; this sets the specific body flexible-height weight to 1 or 0, not other layout parameters. Set a bounded parent height to see the flexible body grow. If using a content fitter, disable footer-bottom and configure the native fitter explicitly. Card does not create, rearrange or delete regions at runtime. Use `TrySetRegions` if assembling programmatically; it rejects foreign, duplicate, or out-of-order regions and a missing content LayoutElement.

A Card represents a local surface, not a full screen or a second global header. Use it for grouped settings, short information and context-specific actions. Long body scrolling belongs to the host's ScrollRect. For deselection/focus when hiding an interactive region use the host's explicit visibility/focus behavior rather than removing selected controls without a successor.

## Toolbar

**GameObject > UI > RedCorp GPUI > Toolbar** creates Leading, flexible Spacer, and Trailing groups. Add real existing UiButtons to either region; put a single primary action at the trailing end where appropriate. It does not own command semantics or generate filler controls. Group gaps and direction belong to UiAutoLayout; its normal horizontal arrangement expects enough width for its controls. Make a vertical variant or adjust group settings in narrow host layouts; automatic responsive overflow is not implemented.

The optional action array in the inspector contains discrete buttons in visual order. Choose **Rebuild Button Navigation** after assigning the buttons and external exits; or use `ConfigureNavigation` and `RebuildNavigation`. The latter skips inactive or non-interactable buttons, rejects detached, duplicated, foreign or nested-toolbar actions, and changes only explicit horizontal button links. Existing authored vertical links remain; set meaningful external exits and vertical links for the host. It does not select objects or modify host exits or GameObject activation. Rebuild when action availability changes. If removing buttons from the toolbar, the host owns their replacement navigation. For mixed controls (sliders, text input, dropdowns), continue to configure native navigation outside this discrete-button array so their directional input is never intercepted. No per-frame polling.

## Functional settings reference

1. **Window > RedCorp GPUI > Create Starter Kit** once, then **GameObject > UI > RedCorp GPUI > Patterns > Settings Panel Reference**. The latter reuses the project-owned kit (creates it explicitly if not yet present). The menu creates an editable scene hierarchy, never overwrites an asset. **Create Sample Prefab Templates** also includes Card and Toolbar templates with unique output paths.
2. Enter Play Mode. Move the Preview Level slider; its meter tracks the actual native value event. Use Light and Dark buttons to change the real local Theme Scope. Use native controller/keyboard movement from slider to toolbar and horizontally between buttons. The sample never persists application settings or claims to edit engine preferences.
3. Edit token and style assets in Theme Studio. Verify inherited theme colors/gaps; button/slider styles use the existing typed starter roles. The sample deliberately keeps structural direction in local layout data. Save it as your own prefab, reimport and verify references and the persistent UnityEvents survive. Create your own content and localization.
4. Test tight/wide layout, footer alignment, disabled button skipping, prefab instances and host exits. Existing EventSystems and host navigation are not replaced. The standard scene creation menu may add a Canvas/EventSystem when absent; prefab generation does not do so.

## Local modal

The Modal Reference is a genuine reusable, native composition for confirmation, pause/settings and other local overlay interactions. Use **GameObject > UI > RedCorp GPUI > Patterns > Modal Reference**, select it in the scene, enter Play Mode and choose **Open dialog**. The Close button and native bound cancel action dismiss it and focus returns to the opener. The background cannot receive pointer or normal Selectable interactions while open. The reference intentionally has no action that writes game settings or exits a game.

For your own prefab, keep exactly two direct children in the modal host: the background CanvasGroup and a last-sibling, stretched overlay RectTransform. The overlay has an enabled, raycastable rectangular Graphic (e.g. Image), an enabled, visible CanvasGroup, and a Card or another legitimate GPUI composition. Keep it inactive initially. Assign an initial selectable inside the overlay and optional restoration fallback inside the background. The active nearest Canvas must have its active GraphicRaycaster, and the scene must have an active EventSystem. Choose **TryConfigure** programmatically or assign the equivalent inspector fields. The inspector explains invalid hierarchy setup. No host EventSystem or input module is created by the runtime component.

Call Open/Close through native buttons or TryOpen from your own code. The latter returns false if prerequisites are missing; it does not activate arbitrary objects or create infrastructure. The background's original interaction and raycast flags are restored on close/disable; the original selectable is restored if still available. A native cancel forwarder (UiModalCancel) can be attached to discrete GPUI buttons when desired. Other controls retain their native directional/cancel behavior, including TMP input fields and dropdowns. The host can bind its own back action to Close; GPUI does not poll raw keys or require the Input System package. Opened/closed events allow the owning game UI to acquire/release a gameplay input lease independently. Focus is checked locally only while the host is open, and an unavailable last focus target dismisses the modal rather than creating an invisible keyboard trap.

This is local uGUI modality, not OS-level modality, global input capture, a nested stack or accessibility certification. Keep all UI to be blocked inside the single owned background; do not introduce independent raycaster/sorting canvases, change group ownership or add groups that ignore parent groups while open. Existing descendant groups ignoring the background are rejected on Open. Other UI canvases and gameplay input remain the application owner's responsibility. No destructive operation or data persistence belongs to the modal. Dismissal is immediate by design; animation and reduced-motion behavior require a later verified increment.

## Deferred roadmap

- Full overlay family: verify the bounded modal in real project input first; drawers, nested dialog stacks, animation/reduced-motion policy and queued expiring toasts only when an authored use case requires them.
- Grid/list/scroll composition, keyboard/controller-safe tabs and segmented choices, tooltip/help and accessible icon buttons; prove actual authored use before expanding.
- More page-pattern equivalents: settings sections, details and confirmation composition, pause/menu and responsive workspace layouts, then collection/grid inventory surfaces. No domain-specific gameplay logic or speculative framework.
- Expand semantic roles, localization adapter, authoring gallery, performance and accessibility verification. Native screenshot and profiler evidence still required.

No commercial-release, performance or platform verification is inferred from this source increment.
