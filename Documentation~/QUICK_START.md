# GPUI Quick Start

## First five minutes

1. Install the pinned GPUI package in a supported Unity 6 editor (minimum manifest: 6000.5; intended production validation: 6.7 LTS). The editor's uGUI core package contains TextMeshPro; do not install a separate legacy TMP package.
2. Open **Window > RedCorp GPUI > Setup Diagnostics**. Check the actual uGUI/TMP assembly and package names. If no TMP default font is configured, use **Window > TextMeshPro > Import TMP Essential Resources** or provide your own TMP setup. Diagnostics never silently install a package or alter your input configuration.
3. Open **Window > RedCorp GPUI > Create Starter Kit**. It creates editable Light/Dark themes, shared semantic color/spacing tokens, ten typed style roles and an actual GPUI Control Gallery prefab in `Assets/RedCorp GPUI/Starter Kit`. The same command reopens that kit without overwriting edits. Generation builds the prefab in a temporary scene and restores the active scene; create a new kit outside Prefab Stage. If an incomplete or unrelated folder already exists, GPUI refuses to rewrite it.
4. In a scene, choose **GameObject > UI > RedCorp GPUI > Starter Gallery**. It instantiates the generated prefab under an appropriate UI parent; a missing Canvas/EventSystem is created when appropriate for a scene. Existing scene EventSystems are preserved. When GPUI creates a new EventSystem, the gallery's first button becomes its initial selectable.
5. Enter Play Mode. Switch Light/Dark, toggle a checkbox, move the slider (the progress bar follows), type text, and choose Option B from the dropdown. Use up/down navigation and the configured submit/cancel controls. Inspect the actual scene UI, not just the Theme Studio preview.

## First thirty minutes

- In **Theme Studio**, select the Light theme and load a color token into its editable value field using **Edit** beside its swatch. Set a new value and inspect the color change in the gallery. Use Undo for token edits.
- Select a Button style. Choose Normal, Highlighted, Pressed, Selected or Disabled to preview resolved colors and text. The preview is an approximate UI Toolkit swatch, including an opaque solid-color contrast estimate; it is not the actual uGUI renderer or an accessibility audit.
- Add an individual GPUI control through the GameObject menus, or create independent editable prefab templates with **Window > RedCorp GPUI > Create Sample Prefab Templates**. The latter saves into `Assets/RedCorp GPUI/Prefab Templates`; repeated generation uses unique paths rather than replacing your existing files.
- Select a theme on a `UiThemeScope`, assign an authored style to a new control, and test local style overrides. A matching role in another active theme replaces the effective style without rewriting the authored reference.
- Create a new style role of the matching type before creating its theme-owned style. Package assets are not authoring targets; create project-owned assets under Assets instead.

- Create **GameObject > UI > RedCorp GPUI > Card** or **Toolbar**. Build with editable native slots, not a bespoke hierarchy. Add **Patterns > Settings Panel Reference** for the real composition with starter token/style assets and working controls. See [Design System](DESIGN_SYSTEM.md).

## First day

- Build a menu or settings screen with the generated controls and standard uGUI components. Use the gallery as a reference, then copy individual prefabs or create new controls. Keep the existing project's Canvas and input backend.
- Open **Edit > Project Settings > RedCorp GPUI** and choose **Create GPUI project settings** if no settings asset exists; simply viewing the settings does not create it. Configure project default and editor preview themes. Enable **Use this default theme in players** explicitly to register the settings asset in Unity's preloaded assets, preserving existing entries. Scene Theme Scopes override the project default; preview theme is editor-only.
- Test authored styles across multiple canvases and nested scopes. Inspector changes refresh on the next editor tick. `UiThemeScope.OnThemeChanged` fires on programmatic `SetTheme`, not Inspector validation. Moving a styled control or its ancestor between themed parents refreshes its effective style. Runtime ancestor notifications use non-serialized, inspector-hidden shared observers with no frame poller or global registry. Disabling a scope or clearing its assigned theme falls back to the next enabled, configured scope. An empty nested scope is transparent. Independent nested scopes with assigned themes retain their own styling.
- Auto Layout uses native layout min/preferred/flexible metadata (plus native maximum dimensions on 6.6+) for straight horizontal/vertical runs. Constrain the wrapping axis (width for horizontal wrapping, height for vertical wrapping) rather than fitting that axis from itself; a fitter may size the cross-axis. Wrapping uses preferred sizes and fixed gaps, without flex-fill across wrapped lines.
- Run the package's editor and runtime regression tests in a clean Unity project. Test actual keyboard/controller, mouse, touch and the selected player target. See [Serialized asset upgrade notes](ASSET_UPGRADE.md).

This candidate intentionally focuses on themed native controls and authoring. Windows, dialogs, advanced scrolling/layout polish, CSS import and optional localization remain separate future work. No clean Unity import, target-platform or performance guarantee should be inferred from the source-only review.

For a floating panel or menu, set the optional **Focus On Hide** selectable on `UiVisibilityController` to an active control outside the hidden group. If focus was inside the hidden subtree GPUI transfers it there, otherwise clears it; unrelated focus is left alone. Authored raycast, interactability and layout-ignore flags are restored on show.

For bounded modal/pause/settings UI, create **GameObject > UI > RedCorp GPUI > Patterns > Modal Reference**, open it in Play Mode and exercise Close/native cancel. The reference reuses Card/Toolbar and the starter theme. The owning game still controls gameplay input, pause state, and any separate UI canvases; see [Local modal](DESIGN_SYSTEM.md#local-modal).

For a real multi-section game screen use **GameObject > UI > RedCorp GPUI > Patterns > Settings Tabs Reference**. Switch Appearance and Preview Level in Play Mode by native buttons/Submit; check both the marker and retained slider state. To save an editable project-owned prefab, choose **Window > RedCorp GPUI > Create Settings Tabs Reference Prefab**; repeated generation creates a unique asset, without overwriting existing work. Select the UiTabs component and use **Add Empty Tab** with a stable key and visible label to create a blank panel and a wired button; add existing GPUI controls to the new panel. See [Native tabs](DESIGN_SYSTEM.md#native-tabs) for explicit owned panels and focus behavior.

For local feedback, create **GameObject > UI > RedCorp GPUI > Toast Host**, edit its inactive Toast View with GPUI style roles/token references, then test in Play Mode with the host inspector's Show Toast button. Wire product success/error notifications to this specific host, not a global singleton.
