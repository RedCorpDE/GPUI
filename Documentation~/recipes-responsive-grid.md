# Responsive Grid Recipe

Use `GPUIFlexLayoutGroup` for responsive rows that wrap.

1. Add `GPUIFlexLayoutGroup` to the container.
2. Set Direction to Row.
3. Set Wrap to Wrap.
4. Set Main Gap and Cross Gap.
5. Add `GPUILayoutElement` to each item.
6. Set preferred width and height on each item.
7. Use `Order` for designer-controlled sorting.

Set child width mode to Stretch when the row should consume leftover space. Use the Debug Layout Bounds toggle to inspect the container in the scene view.
