# GPUI API and Serialization Conventions

This document records the greenfield package conventions for public APIs, serialized fields, editor tooling, and compatibility review.

## Namespaces and Assemblies

- Runtime APIs live under `RedCorp.GPUI`.
- Editor-only APIs live under `RedCorp.GPUI.Editor` or `RedCorp.GPUI.ThemeStudio.Editor`.
- Runtime assemblies must not reference editor assemblies.
- Editor assemblies may reference runtime assemblies, UnityEditor, and UI Toolkit editor controls.
- Legacy rebuild1 namespaces are reference-only and must not appear in active runtime, editor, tests, or docs except under `Legacy~`.

## Public Runtime API

- Runtime components should expose stable properties for designer-authored references and should refresh appearance when those properties change.
- Components that render GPUI Skins implement `IGPUIElement`.
- Components that participate in Back handling implement `IGPUIBackHandler`.
- Components should derive from the Unity type they naturally represent when that preserves standard UGUI behavior.
- Palette fallback and Skin replacement logic must go through `GPUIElementResolver` or `GPUIPaletteResolver`.

## Serialization

- Serialized fields are private and exposed through explicit properties when external code needs access.
- ScriptableObject assets own authored design data.
- Runtime scene components own scene wiring and local fallback data.
- Stable Skin replacement identity is stored in `GPUISkinKey` assets, not string names.
- Palette tokens are fixed enums for v1. Unknown imported values belong in Palette raw-token storage, not new runtime enum values.
- Renames must use Unity migration attributes or explicit importer/migration code before release.

## Editor UX

- Editor windows are UI Toolkit based.
- Window structure belongs in UXML and USS where practical.
- C# binds behavior and dynamic asset data into named UXML slots.
- Theme Studio UXML slot names are treated as a tested contract.

## Tests and Review

- New runtime behavior needs focused runtime tests.
- Editor asset creation, diagnostics, UXML contracts, and Theme Studio editing helpers need editor tests.
- A ticket is only marked done when the implementation, tests, and status notes all exist.
- Before release, public serialized fields, asset layouts, menu paths, and UXML slot contracts require a freeze review.
