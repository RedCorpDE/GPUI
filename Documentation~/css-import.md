# CSS Import

The CSS importer is an editor tool, not a browser engine. It imports a practical subset into editable GPUI assets.

## Import a Theme

1. Open `Tools/GPUI/CSS Import Wizard`.
2. Select a CSS text asset.
3. Preview parsed `:root` variables and class rules.
4. Set an output folder under `Assets/`.
5. Generate GPUI assets.

Generated assets include a palette, color tokens, typography, a default shape style, text/button skins, and flex layout presets for `display:flex` classes.

Unsupported in v1: full cascade, media queries, pseudo selectors, CSS grid, browser layout, and animations.
