# Optional Integrations

GPUI base runtime does not require Unity Localization or Input System.

## Localization

Enable the Localization package and define `GPUI_LOCALIZATION` to compile `GPUILocalizedText`.

## Input System

Enable the Input System package and define `GPUI_INPUT_SYSTEM` to compile `GPUIInputSystemBackHandler`.

Both modules are reference-based and can be omitted from clean UGUI/TMP projects.
