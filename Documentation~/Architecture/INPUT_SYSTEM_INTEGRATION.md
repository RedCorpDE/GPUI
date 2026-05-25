# GPUI Input System Integration

The Input System integration is optional and isolated in `GPUI.InputSystem`.

## Assembly Boundary

`GPUI.InputSystem` compiles only when `com.unity.inputsystem` is available. Core GPUI assemblies do not reference the Input System package.

## Back Bridge

`GPUIInputSystemBackBridge` connects an `InputActionReference` to `GPUIManager.HandleBack()`.

It can:

- subscribe to an assigned Back/Cancel action while active;
- enable and disable that action with the bridge lifecycle;
- trigger the manager's Back route;
- optionally consume an unhandled Back action.

The bridge is intentionally small. It does not replace Unity's UGUI input module or own focus/navigation behavior.
