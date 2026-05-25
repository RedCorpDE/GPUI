# Shape System

GPUI shapes are procedural UGUI graphics built on `MaskableGraphic`.

## Create a Sprite-Free Panel

1. Use `GameObject/GPUI/Panel`.
2. Create a `GPUIShapeStyle`.
3. Set fill colors, corner radius, border, and shadow.
4. Assign the shape style through a `GPUIComponentSkin` or palette default.

`GPUIShapeRect` is the main v1 shape for buttons, cards, panels, tracks, and modal backgrounds. `GPUIShapeSector` and `GPUIProgressRing` cover radial progress visuals.
