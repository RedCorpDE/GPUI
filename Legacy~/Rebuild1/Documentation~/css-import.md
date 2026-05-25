# CSS Import

The CSS importer is an editor tool, not a browser engine. It imports a practical subset into editable GPUI assets.

## Import a Theme

1. Open `Tools/GPUI/CSS Import Wizard`.
2. Select a CSS text asset.
3. Preview the generation report. It lists parsed variables, generated assets, unsupported CSS, and invalid values.
4. Set an output folder under `Assets/`.
5. Generate GPUI assets.

Generated assets include a palette, color tokens, typography, default shape/text/button/input/window skins, per-class component/button/text skins, optional border/shadow styles, and flex layout presets for `display:flex` classes.

Unsupported in v1: full cascade, media queries, pseudo selectors, CSS grid, browser layout, and animations.

The importer accepts unresolved or unsupported input without throwing. Unsupported properties are skipped and reported so the generated GPUI assets remain editable and predictable.
