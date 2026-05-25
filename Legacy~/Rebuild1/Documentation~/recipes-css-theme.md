# CSS Theme Import Recipe

The CSS importer is intended for design-token CSS, not browser layout.

1. Open `Tools > GPUI > CSS Import`.
2. Paste CSS containing `:root` variables and simple class selectors.
3. Choose an `Assets/` output folder.
4. Generate the palette, component skins, text skins, button skins, shape styles, and flex layout presets.
5. Drag the generated palette onto a `GPUIPaletteController`.
6. Drag generated class skins onto matching GPUI components.

Supported class properties include colors, font size, font weight, border radius, border width, border color, padding, gap, box shadow, and basic flex alignment.
