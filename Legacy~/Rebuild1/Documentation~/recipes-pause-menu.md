# Pause Menu Recipe

Build the pause menu from scene references instead of lookup strings.

1. Create `GameObject > GPUI > Modal`.
2. Assign a `GPUIWindowSkin` or `GPUIComponentSkin` to the modal background.
3. Add a vertical `GPUIFlexLayoutGroup` to the body container.
4. Add `GPUIButton` children for Resume, Settings, Main Menu, and Quit.
5. Wire each button through its UnityEvent in the inspector.
6. Add the modal to a `GPUIModalStack` and call `Show(modal)` from your pause action.

Use `GPUIBackHandler` to close the top modal first, then fall back to your game-specific pause logic.
