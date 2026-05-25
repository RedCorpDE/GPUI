# Settings Menu Recipe

Use GPUI controls as regular UGUI components with drag-and-drop skins.

1. Create a `GPUIWindow`.
2. Add a column `GPUIFlexLayoutGroup` to the body.
3. Add rows for audio, graphics, controls, and accessibility settings.
4. Use `GPUISlider` for numeric values, `GPUToggle` for booleans, and `GPUIDropdown` for option sets.
5. Bind designer-facing callbacks through UnityEvents.
6. Put Apply and Back buttons in a separate row aligned to the end.

Keep setting persistence in your game code. GPUI should display and emit changes, not own project-specific save data.
