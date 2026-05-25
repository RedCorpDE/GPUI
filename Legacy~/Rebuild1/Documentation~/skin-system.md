# Skin System

GPUI skins are drag-and-drop ScriptableObjects. Components keep direct references to skins or receive defaults from a `GPUISkinPalette` through a `GPUIPaletteController`.

## Create a Basic Palette

1. Create `GPUIColorTokenSet`, `GPUITypographySet`, and `GPUIShapeStyle` assets from `Assets/Create/GPUI`.
2. Create `GPUITextSkin`, `GPUIButtonSkin`, and `GPUIInputSkin` assets.
3. Create a `GPUISkinPalette` and assign the default text, button, input, window, and shape assets.
4. Add `GPUIPaletteController` to your UI canvas root.
5. Assign the palette and run `Apply Palette To Children`.

Components with local skin overrides keep their explicit references. Components without overrides use palette defaults.

## Skin Studio

Open `Tools/GPUI/Skin Studio` to browse every `GPUISkinPalette` in the project. The left sidebar groups palette-folder assets by type, including empty groups so new skins can be created in the right folder immediately.

The Skin Studio shell is built from `Editor/SkinStudio/SkinStudioWindow.uxml` and `SkinStudioWindow.uss`, so designers can rearrange the editor layout in Unity's UI Builder. Toolbar buttons, search, tree, preview controls, details slot, and preview slot are UXML-owned; C# only binds data and actions into those named elements.

The details pane edits the selected asset with Unity's default inspector. The preview pane is an editor-only UI Toolkit approximation of GPUI skins; use `Open Scene Theme Board` for exact UGUI/TMP rendering.

Use `Create Derived Skin From Selected` to make richer skins that inherit from a simpler `GPUIComponentSkin`. Use `Set As Palette Default` when a selected color set, typography set, shape, text skin, button skin, input skin, or window skin should become the palette default.
