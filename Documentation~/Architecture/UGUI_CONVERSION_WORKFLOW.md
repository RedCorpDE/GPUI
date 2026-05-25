# GPUI UGUI Conversion Workflow

UGUI conversion is report-first. The converter previews supported components, then performs explicit additive migration so existing authoring data is not silently removed.

## Supported Sources

- `Image` -> `GPUIImage`
- `TextMeshProUGUI` -> `GPUIText`
- `Button` -> `GPUIButton`
- `Toggle` -> `GPUIToggle`
- `Slider` -> `GPUISlider`
- `TMP_InputField` -> `GPUIInputField`
- `TMP_Dropdown` -> `GPUIDropdown`
- `ScrollRect` -> `GPUIScrollView`
- `HorizontalLayoutGroup` and `VerticalLayoutGroup` -> `GPUILayoutGroup`

## Preservation Scope

The converter copies compatible public values and references:

- Graphic color, material, raycast, sprite, fill, and image mode data.
- TMP text content, font, alignment, wrapping, overflow, raycast, and color data.
- Selectable interactability, transition, colors, sprite state, animation triggers, navigation, and target graphic.
- Button, toggle, slider, dropdown, input, and scroll events where equivalent event fields exist.
- Layout padding, spacing, alignment, and orientation.

## Current Safety Boundary

The first greenfield converter adds GPUI counterparts and reports every converted or skipped component. It does not remove source components yet. Replacement/removal UI should remain explicit and Undo-backed.
