# GPUI Greenfield Implementation Notes

This package is now treated as a greenfield implementation of the GPUI master plan.

The previous rebuild1 package has been moved to `Legacy~/Rebuild1` and remains useful only as source material for:

- procedural mesh generation algorithms, especially `GPUIShapeRect`, `GPUIShapeSector`, and related shape renderers;
- Skin Studio workflow ideas and editor interaction patterns;
- isolated tests or samples that still describe desired behavior.

Existing runtime APIs, prefab structures, palettes, sample content, and editor tools are not considered canonical unless they are reintroduced through the greenfield architecture in `Documentation~/Architecture/GPUI_GREENFIELD_MASTER_PLAN.md`.

## Current Foundation

The first implemented layer follows Phase 1 of the roadmap:

- stable `GPUISkinKey` assets;
- abstract `GPUISkin` identity;
- `GPUIPalette` with parent inheritance;
- color, float, shadow, typography, and cursor token assets;
- literal-or-token value wrappers;
- default Skin bindings;
- Skin Key replacement bindings;
- resolver tests for parent fallback, child override, replacement, default Skin lookup, and parent cycle protection.
- shared appearance data and the first greenfield Skin hierarchy;
- clean procedural `GPUIShapeRect` and `GPUIShapeSector` renderers reintroduced without rebuild1 style dependencies.

## Compatibility Boundary

The active package should stay focused on greenfield modules while the new architecture is brought online. New work should prefer the greenfield namespaces, assets, and resolver model added under `Runtime/Palettes`, `Runtime/Palettes/SkinKeys`, `Runtime/Graphics`, `Runtime/Skins/Base`, and `Runtime/Skins`.
