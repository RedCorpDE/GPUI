# GPUI Localization Integration

The Localization integration is optional and isolated in `GPUI.Localization`.

## Assembly Boundary

`GPUI.Localization` compiles only when `com.unity.localization` is available. Core GPUI assemblies do not reference Unity Localization.

## Localized Text Binder

`GPUILocalizedText` binds a Unity `LocalizedString` to a `TMP_Text` target.

It can:

- auto-resolve a local `TMP_Text` or `GPUIText` target;
- accept an explicit text target;
- refresh the localized string on enable;
- refresh GPUI appearance after localized text changes when the target is also an `IGPUIElement`.

This keeps localized content separate from Skin and Palette data. Skins style text; Localization supplies the text value.
