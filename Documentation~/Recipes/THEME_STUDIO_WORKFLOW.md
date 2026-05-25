# Theme Studio Workflow

Theme Studio is available from `Window/GPUI/Theme Studio`.

## Palette Setup

1. Enter a Palette name in the toolbar.
2. Use `Create Palette` for a root Palette or select an existing Palette and use `Create Child`.
3. Select a Palette in the sidebar to inspect token counts, diagnostics, and managed assets.

## Skin Authoring

1. Select a Palette.
2. Use the Skin Assets section to create a Skin.
3. Enable `Bind Default` when the Skin should become the Palette default for its kind.
4. Select Skins in the sidebar to preview, inspect, reset starter presets, and edit common Surface or selectable-state tokens.

## Skin Keys and Replacements

1. Select or assign an authored Skin.
2. Create a Skin Key in the Skin Keys / Replacements section.
3. Bind a replacement Skin or create an independent Variant.
4. Use diagnostics to catch duplicate bindings, missing references, default-Skin mismatches, and replacement Skin Key mismatches.

## Preview

The preview panel renders GPUI through a hidden UGUI Canvas instead of approximating with UI Toolkit. The preview controls are UXML-owned and currently support:

- selected Skin;
- selectable preview state;
- responsive render target size;
- explicit render command.

## CSS Import

1. Select a Palette.
2. Assign a CSS `TextAsset` in the CSS Import section.
3. Use `Import Tokens` to map known custom properties into Palette tokens and preserve unknown values as raw imported tokens.
4. Use `Import Layouts` to create static `GPUILayoutPreset` assets from simple flex/grid class rules.
5. Enter a class selector, Skin name, Skin kind, and optional Skin Key, then use `Import Skin` to create a mapped Skin or replacement.

## Asset Commands

The toolbar can ping or reveal the currently selected Palette, Skin, or Skin Key. Commands disable when no valid target exists.
