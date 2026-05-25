# Menu System

GPUI avoids string IDs and index-based switching. Screens, modals, and buttons reference objects directly.

## Create a Pause Menu Flow

1. Add `GPUIScreenStack` to a menu controller object.
2. Add one `GPUIScreen` per screen.
3. Wire buttons directly:
   - Options button calls `GPUIScreenStack.Open(optionsScreen)`.
   - Back button calls `GPUIScreenStack.Back()`.
   - Close button calls `GPUIScreenStack.CloseAll()`.
4. Add `GPUIModalStack` for confirmation dialogs.
5. Add `GPUIBackHandler` to route controller or keyboard back actions.

`GPUIBackHandler.CloseTopOrBack()` closes the top modal first. If there is no modal to close, it routes to `GPUIScreenStack.Back()`.

Input System support lives in the optional `GPUI.InputSystem` module.
