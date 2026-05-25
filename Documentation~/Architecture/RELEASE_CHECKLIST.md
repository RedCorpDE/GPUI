# GPUI Release Checklist

This checklist is the release gate for the greenfield package.

## API Freeze

- Public runtime namespaces remain under `RedCorp.GPUI`.
- Public editor namespaces remain under `RedCorp.GPUI.Editor` and `RedCorp.GPUI.ThemeStudio.Editor`.
- Runtime dependencies are limited to UGUI/TextMeshPro and greenfield optional assemblies.
- Optional Input System and Localization integrations remain isolated in optional assemblies.
- Legacy rebuild1 API names remain outside active Runtime, Editor, Tests, README, and Architecture/Recipes docs.

## Shipped Content Validation

- Atomic creation menu entries instantiate usable scene objects.
- Theme Studio can create a Palette and starter Skins in a clean project.
- CSS import preserves unsupported tokens and reports mapping results.
- UGUI conversion remains additive and report-first.
- Samples must be opened in Unity before release and checked for missing scripts, missing assets, and console errors.

## Release Candidate Verification

- Run `git diff --check`.
- Run the legacy active API scan from `GREENFIELD_STATUS.md` notes.
- Run Unity batchmode compile with no editor instance holding the project open.
- Run runtime and editor test assemblies.
- Run the no-GC profile protocol in `MOTION_NO_GC_PROFILE.md`.
