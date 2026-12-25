# RedCorp GPUI Quick Start

Use Unity 6000.3 or later with its editor-matched uGUI core package. TMP is included in uGUI 2.x; do not install the standalone TMP package. If text fonts are absent, import TMP Essential Resources from the TextMeshPro menu. Keep the project's existing EventSystem/input module; GPUI only creates one if needed in a scene, not when editing a prefab.

To generate editable component templates, use `Window > RedCorp GPUI > Create Sample Prefab Templates`. The assets are saved in `Assets/RedCorp GPUI/Prefab Templates`; existing files are preserved with unique names for newly generated copies.

1. Create a `UiTheme` asset with `Assets > Create > RedCorp GPUI > Theme`.
2. Create token assets, such as `UiColorToken`, from the `RedCorp GPUI/Tokens` create menu.
3. Create role assets, such as `ButtonStyleRole`, from the `RedCorp GPUI/Roles` create menu.
4. Open `Window > RedCorp GPUI > Theme Studio`.
5. Select the theme, create or assign color/spacing token assets, set or remove token mappings, create matching roles, create or replace starter styles, choose a preview state, and review validation messages.
6. Add `UiThemeScope` to a Canvas or UI subtree and assign the theme.
7. Create UI objects from `GameObject > UI > RedCorp GPUI`.
8. Switch the scope theme at runtime with `UiThemeScope.SetTheme(nextTheme)`.

In a fresh scene, create a Dropdown under `GameObject > UI > RedCorp GPUI`, enter Play Mode and select Option B. The caption should update. You can also create a prefab instance from the generated Dropdown template and verify the same behavior.

Theme and style Inspector edits refresh on the next editor tick. `UiThemeScope.OnThemeChanged` is a runtime/programmatic `SetTheme` event rather than an Inspector validation event. Moving a styled control or its ancestor between themed parents refreshes its effective style. Runtime ancestor notifications use editor-inspector-hidden, non-serialized event components shared across the observed ancestor chain, without a frame poller or global registry. Disabling a scope falls back to the next enabled scope. Nested enabled scopes retain their own styling.

Auto Layout uses native layout min/preferred/flexible metadata for straight horizontal/vertical runs. For wrapped layouts, constrain the wrapping axis (width for horizontal wrapping, height for vertical wrapping) rather than using Content Size Fitter to size the wrapping axis from itself; a fitter may size the cross-axis. Wrapping uses preferred sizes and fixed gaps, with no flex-fill across wrapped lines.

The pre-RC build intentionally focuses on the first complete authoring loop. Toggle, Progress Bar, Slider, Input Field, and Dropdown are included as the first expanded controls, while windows, dialogs, tabs, CSS import, Input System, Localization, and final sample polish remain deferred.
