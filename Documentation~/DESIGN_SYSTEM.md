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
| Tabs / segmented navigation | UiTab and UiTabs, button-based manual activation with explicit selected indicators and owned panels | This increment (tabs; segmented-control variants deferred) |
| Settings layout reference | Native Settings Panel and Settings Tabs references | Existing references; not settings persistence |
| Modal / drawer and transient feedback | UiModal, local UiToastHost and editable UiToastView | Bounded local modal and toast; drawers deferred |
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

**GameObject > UI > RedCorp GPUI > Toolbar** creates Leading, flexible Spacer, and Trailing groups. Add real existing native uGUI Buttons or styled UiButtons to either region; put a single primary action at the trailing end where appropriate. It does not own command semantics or generate filler controls. Group gaps and direction belong to UiAutoLayout; its normal horizontal arrangement expects enough width for its controls. Make a vertical variant or adjust group settings in narrow host layouts; automatic responsive overflow is not implemented.

The optional action array in the inspector contains discrete buttons in visual order. Choose **Rebuild Button Navigation** after assigning the buttons and external exits; or use `ConfigureNavigation` and `RebuildNavigation`. The latter skips inactive or non-interactable buttons, rejects detached, duplicated, foreign or nested-toolbar actions, and changes only explicit horizontal button links. Existing authored vertical links remain; set meaningful external exits and vertical links for the host. It does not select objects or modify host exits or GameObject activation. Rebuild when action availability changes. If removing buttons from the toolbar, the host owns their replacement navigation. For mixed controls (sliders, text input, dropdowns), continue to configure native navigation outside this discrete-button array so their directional input is never intercepted. No per-frame polling.

## Functional settings reference

1. **Window > RedCorp GPUI > Create Starter Kit** once, then **GameObject > UI > RedCorp GPUI > Patterns > Settings Panel Reference**. The latter reuses the project-owned kit (creates it explicitly if not yet present). The menu creates an editable scene hierarchy, never overwrites an asset. **Create Sample Prefab Templates** also includes Card and Toolbar templates with unique output paths.
2. Enter Play Mode. Move the Preview Level slider; its meter tracks the actual native value event. Use Light and Dark buttons to change the real local Theme Scope. Use native controller/keyboard movement from slider to toolbar and horizontally between buttons. The sample never persists application settings or claims to edit engine preferences.
3. Edit token and style assets in Theme Studio. Verify inherited theme colors/gaps; button/slider styles use the existing typed starter roles. The sample deliberately keeps structural direction in local layout data. Save it as your own prefab, reimport and verify references and the persistent UnityEvents survive. Create your own content and localization.
4. Test tight/wide layout, footer alignment, disabled button skipping, prefab instances and host exits. Existing EventSystems and host navigation are not replaced. The standard scene creation menu may add a Canvas/EventSystem when absent; prefab generation does not do so.

## Local modal

The Modal Reference is a genuine reusable, native composition for confirmation, pause/settings and other local overlay interactions. Use **GameObject > UI > RedCorp GPUI > Patterns > Modal Reference**, select it in the scene, enter Play Mode and choose **Open dialog**. The Close button and native bound cancel action dismiss it and focus returns to the opener. The background cannot receive pointer or normal Selectable interactions while open. The reference intentionally has no action that writes game settings or exits a game.

For your own prefab, keep exactly two direct children in the modal host: the background CanvasGroup and a last-sibling, stretched overlay RectTransform. The overlay has an enabled, raycastable rectangular Graphic (e.g. Image), an enabled, visible CanvasGroup, and a Card or another legitimate GPUI composition. Keep it inactive initially. Assign an initial selectable inside the overlay and optional restoration fallback inside the background. The active nearest Canvas must have its active GraphicRaycaster, and the scene must have an active EventSystem. Choose **TryConfigure** programmatically or assign the equivalent inspector fields. The inspector explains invalid hierarchy setup. No host EventSystem or input module is created by the runtime component.

Call Open/Close through native buttons or TryOpen from your own code. The latter returns false if prerequisites are missing; it does not activate arbitrary objects or create infrastructure. The background's original interaction and raycast flags are restored on close/disable; the original selectable is restored if still available. A native cancel forwarder (UiModalCancel) can be attached to discrete native uGUI Buttons or styled UiButtons when desired. Other controls retain their native directional/cancel behavior, including TMP input fields and dropdowns. The host can bind its own back action to Close; GPUI requires the Input System package and consumes native uGUI events from the host Input System UI Input Module; it does not poll raw keys or create a separate action map. Opened/closed events allow the owning game UI to acquire/release a gameplay input lease independently. Focus is checked locally only while the host is open, and an unavailable last focus target dismisses the modal rather than creating an invisible keyboard trap.

This is local uGUI modality, not OS-level modality, global input capture, a nested stack or accessibility certification. Keep all UI to be blocked inside the single owned background; do not introduce independent raycaster/sorting canvases, change group ownership or add groups that ignore parent groups while open. Existing descendant groups ignoring the background are rejected on Open. Other UI canvases and gameplay input remain the application owner's responsibility. No destructive operation or data persistence belongs to the modal. Dismissal is immediate by design; animation and reduced-motion behavior require a later verified increment.

Dropdowns use the native TMP popup lifecycle. Changing an active theme or refreshing the dropdown style updates the expanded option labels and the explicitly assigned item-background slots in place, without rebuilding the list or altering focus and selection.

## Native tabs

**GameObject > UI > RedCorp GPUI > Patterns > Settings Tabs Reference** creates a real working settings reference on the existing starter theme. Open Appearance and press Light or Dark to change the theme; open Preview level and move the native slider. Switch back and forth: each panel is retained, not rebuilt, and the meter tracks the actual slider value. The selected indicator is a separate decorative shape, not the native button's focused or pressed treatment. Arrow movement is native button navigation; Submit or Click activates the focused tab (manual activation). The reference uses the existing Toolbar for horizontal navigation, and explicit vertical links for panel controls. To create an actual reusable project-owned prefab, choose **Window > RedCorp GPUI > Create Settings Tabs Reference Prefab**; it saves a unique path under `Assets/RedCorp GPUI/Prefab Templates`, never overwrites an earlier prefab, creates no scene input system and restores the active scene. The scene creation menu will instantiate your generated first template if present. Drag the prefab into any supported Canvas or replace its content with your own controls.

For a new screen, create a UiTabs host with an ordered direct Tab Bar RectTransform and Panel Host RectTransform. Add ordinary native uGUI Buttons or styled UiButtons in the bar (a UiToolbar action group works well), then a UiTab on each. Provide a stable nonblank key, a distinct direct child panel of Panel Host, and a visible non-raycastable Graphic marker inside the button. Make the marker decorative and avoid any Selectable children; give it an ignored layout element if using a layout-driven button. Every direct panel is registered exactly once, keys are ordinal and unique, and buttons under another nested UiTabs are rejected. Set an initial tab and use Apply Selected Tab to Hierarchy in the inspector to preview the real active panels before saving a prefab. On the toolbar-based reference, the UiTabs inspector also offers **New tab key**, **New tab label** and **Add Empty Tab**: this creates a blank panel and new native tab button/marker, preserves selection and external navigation exits, reuses the selected tab's authored Button role when available (otherwise its new button uses default local style), and is undoable. It never clones a user's persistent button commands or panel contents. This convenience action expects the reference's leading-group tab order and a selected styled UiButton; custom layouts can register their own native controls manually. Select the new tab in the inspector, apply its selection, then add controls from **GameObject > UI > RedCorp GPUI** with the blank panel selected. `TryConfigure` validates the entire set before changing it.

Use `TrySelect(key)` or `TrySelect(tab)`; the selected key and `OnSelectionChanged` event are presentation coordination only. An unavailable tab is not activated at runtime. If the owner hides/disables a tab, call `TrySelectFirstAvailable` as appropriate and rebuild the existing Toolbar links after availability changes. Panels are enabled/disabled in place, so their components are retained; owners are responsible for any behavior in their OnEnable/OnDisable. Selection changes initiated inside the old panel return focus to the new tab button if focus would otherwise remain in a hidden panel; unrelated or newly assigned focus is not stolen. Runtime click listeners are owned by this host and removed on disable; no per-frame input polling or global manager. Native UI controller layouts may use vertical links instead of the horizontal Toolbar, but automatic responsive overflow is not implemented.

Use for settings sections, inventory categories and context-related conversation information. Do not treat it as a route manager, inventory system, dialogue controller or persistence API. Scope external/gameplay input and host exits explicitly. The current component is discrete button tabs, not a radio group or arbitrary segmented value control.

## Local toast feedback

**GameObject > UI > RedCorp GPUI > Toast Host** adds the actual reusable stack with an inactive, editable Toast View template. **Window > RedCorp GPUI > Create Sample Prefab Templates** also creates a project-owned Toast Host prefab at a unique path; existing assets are never overwritten. There is no demo screen or global provider. In Play Mode select the host and use its inspector **Show Toast** / **Clear Toasts** to exercise native behavior.

Edit the inactive template's panel, title/details, non-raycastable tone marker and native dismiss button using existing GPUI styles and tokens. It may be temporarily activated for editing, but must be inactive before runtime use. The generator reuses the known typed starter roles only if that kit already exists; otherwise controls have editable local styles. The four tone colors are UiColorReferences (can point to semantic tokens); the title must communicate the meaning independently of color. The runtime never interprets supplied text as TMP rich markup. Supply localized text yourself, including the dismiss label on the authored template. The host owns explicit clones, not other scene controls; keep separate stacks for separate canvases or local HUD contexts.

Default: three visible and twelve pending entries, each shown in FIFO order. Limits are configurable (visible 1–8, queued 0–64). Title limit 256 characters, details 1024. The queue rejects overflow rather than evicting earlier notices. Default convenience methods show five-second dismissible notices; `TryShow` returns whether the request was accepted and its host-specific ID. A pending notice starts timing only when shown; expiry uses unscaled time and pauses if the native selection is inside that view. Duration zero is sticky and must be dismissible. Negative/nonfinite durations and empty or oversized messages are rejected. Disable/clear cancels visible and queued work; it does not restore stale notifications on re-enable. Do not manually mutate owned clones or replace the template while items exist.

```csharp
[SerializeField] private UiToastHost feedback;

public void NotifySaved()
{
    feedback.ShowSuccess("Settings saved"); // Product code calls only after real success.
}

public bool TryNotify(string title, string details)
{
    return feedback.TryShow(title, details, UiToastTone.Info, 4f, true, out long notificationId);
}
```

Use `Dismiss(id)` for a visible or queued request, or `Clear()` for this host. The host never selects a new toast. If a selected toast is dismissed, it clears selection or restores the explicitly assigned active external fallback, without stealing unrelated focus. The dismiss button retains native navigation; choose host navigation in your project. The default entrance is immediate (no animation); an optional nonnegative entrance fade uses the existing UiTweenRunner and a CanvasGroup on the template. Expiry/dismissal is immediate to avoid stale input and layout during an exit animation. Host layout/position and narrow-screen bounds are authored via native RectTransform/Auto Layout. Rich stacked overlays, hover-specific expansion, notification action callbacks and screen-reader announcements are deferred; no accessibility or performance guarantee.

## Deferred roadmap

- Full overlay family: verify the bounded modal and toast in real project input first; drawers, nested dialog stacks and richer animation/reduced-motion policies only when an authored use case requires them.
- Grid/list/scroll composition, segmented choices beyond native tabs, tooltip/help and accessible icon buttons; prove actual authored use before expanding.
- More page-pattern equivalents: settings sections, details and confirmation composition, pause/menu and responsive workspace layouts, then collection/grid inventory surfaces. No domain-specific gameplay logic or speculative framework.
- Expand semantic roles, localization adapter, authoring gallery, performance and accessibility verification. Native screenshot and profiler evidence still required.

No commercial-release, performance or platform verification is inferred from this source increment.
