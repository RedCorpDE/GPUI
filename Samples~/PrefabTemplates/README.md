# GPUI Prefab Templates

This pre-RC sample group contains the workflow for the first editable prefab templates expected for v1. Run `Window > RedCorp GPUI > Create Sample Prefab Templates` after Unity imports the package to generate the editable prefab assets with correct script references.

## Starter Templates

- Panel: `UiPanel` with a `UiRectShape` background.
- Text: `UiText` using TextMeshPro.
- Image/Icon: `UiImage` for sprite/tint/material styling.
- Button: `UiButton` with `UiRectShape` background and `UiText` label slots.
- Auto Layout Container: `UiAutoLayout` for horizontal, vertical, and wrapped layouts.
- Toggle: `UiToggle` with background, checkmark, and label slots.
- Progress Bar: `UiProgressBar` with background, fill, and optional label slots.
- Slider: `UiSlider` with track, fill, and handle shape slots.
- Input Field: `UiInputField` with background, text, and placeholder slots.
- Dropdown: `UiDropdown` with caption and arrow slots.

`GameObject > UI > RedCorp GPUI` instantiates generated sample prefabs when they exist and falls back to factory-created scene objects when they are missing.

## Quick Theme Workflow

1. Create a theme with `Assets > Create > RedCorp GPUI > Theme`.
2. Create token assets and role assets from the `RedCorp GPUI` create menus.
3. Create token mappings and add styles to the theme from `Window > RedCorp GPUI > Theme Studio`.
4. Place a `UiThemeScope` on the Canvas or subtree.
5. Assign styles to GPUI components or use local style mode for one-off objects.
