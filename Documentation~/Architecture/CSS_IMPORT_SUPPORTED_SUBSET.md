# GPUI CSS Import Supported Subset

CSS import is an editor workflow that maps design input into editable GPUI assets. It is not a runtime CSS engine.

## Supported In This Slice

The importer reads CSS custom properties from any rule body:

```css
:root {
    --gpui-color-primary: #3366ff;
    --gpui-gap-standard: 14px;
}
```

Known variable names map to built-in Palette tokens when their normalized name matches a token:

- `--gpui-color-primary` maps to `GPUIColorToken.Primary`.
- `--gpui-surface-raised` maps to `GPUIColorToken.SurfaceRaised`.
- `--gpui-gap-standard` maps to `GPUIFloatToken.GapStandard`.
- `--gpui-grid-cell-standard` maps to `GPUIFloatToken.GridCellStandard`.

The importer also accepts `ui`, `gpui`, `color`, `value`, `float`, `space`, and `layout` prefixes before matching the token name.

## Value Parsing

Color tokens support:

- hex colors accepted by Unity `ColorUtility`;
- `rgb(r, g, b)`;
- `rgba(r, g, b, a)`;
- percentage RGB/A channels.

Float tokens support:

- bare numbers;
- values with `px`, `pt`, `rem`, or `em` suffixes.

## Preservation Rules

Unmapped variables are stored in `GPUIPalette.ImportedRawTokens`.

Known variables with unsupported values are also stored as raw tokens and reported as unsupported. This keeps import review explicit and avoids silently discarding source design information.

## Selector-To-Skin Mapping

Class selector import is manual and explicit. A tool or caller supplies a selector mapping such as:

```text
.button-primary -> GPUIButtonSkin
```

For mapped selectors, the importer can create a greenfield Skin asset, assign an existing Skin Key, and bind the Skin as a Palette replacement.

Supported Skin declarations:

- `background-color`
- `color`
- `border-radius`
- `border-width`
- `border-color`

Color declarations support literals and `var(--known-token)` references.

## Static Layout Mapping

Simple class selectors with `display: flex` or `display: grid` can create `GPUILayoutPreset` assets.

Supported layout declarations:

- `display`
- `flex-direction`
- `flex-wrap`
- `align-items`
- `gap`
- `row-gap`
- `column-gap`
- `padding`
- `width`
- `height`

Spacing and size declarations support literals and `var(--known-float-token)` references.

## Not Supported Yet

- CSS cascade or selector specificity.
- Arbitrary `var()` resolution beyond direct references to known GPUI tokens.
- Media queries or breakpoint authoring.
- Runtime CSS rendering.
