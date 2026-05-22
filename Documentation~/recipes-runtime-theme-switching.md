# Runtime Theme Switching Recipe

Runtime theme switching is handled by `GPUIPaletteController`.

1. Add `GPUIPaletteController` to the canvas root or screen root.
2. Create two or more `GPUISkinPalette` assets.
3. Assign direct skin references to reusable components where they need overrides.
4. Call `ApplyPalette(nextPalette)` from a button, dropdown, or game setting.

The controller walks child components implementing `IGPUIThemeable` and asks them to apply the new palette. It does not restructure the hierarchy.
