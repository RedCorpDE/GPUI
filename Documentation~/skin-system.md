# Skin System

GPUI skins are drag-and-drop ScriptableObjects. Components keep direct references to skins or receive defaults from a `GPUISkinPalette` through a `GPUIPaletteController`.

## Create a Basic Palette

1. Create `GPUIColorTokenSet`, `GPUITypographySet`, and `GPUIShapeStyle` assets from `Assets/Create/GPUI`.
2. Create `GPUITextSkin`, `GPUIButtonSkin`, and `GPUIInputSkin` assets.
3. Create a `GPUISkinPalette` and assign the default text, button, input, window, and shape assets.
4. Add `GPUIPaletteController` to your UI canvas root.
5. Assign the palette and run `Apply Palette To Children`.

Components with local skin overrides keep their explicit references. Components without overrides use palette defaults.
