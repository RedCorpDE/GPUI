# Migration

The old GPUI package is kept as legacy source but excluded from the clean v1 assemblies unless `GPUI_LEGACY` is defined.

## Recommended Migration Path

1. Convert Unity `Image` components to `GPUIShapeRect`.
2. Convert Unity `Button` components to `GPUIButton`.
3. Convert `TextMeshProUGUI` components to `GPUIText`.
4. Replace old skin lookup strings with direct skin asset references.
5. Replace old manager-driven window indexes with `GPUIScreenStack` and `GPUIModalStack`.
6. Move client-specific samples out of package distribution.
