# Progress Indicators Recipe

Use `GPUIProgressBar` for linear progress and `GPUIProgressRing` for radial progress.

1. Create `GameObject > GPUI > Progress Bar` or `Progress Ring`.
2. Assign a track skin and fill skin.
3. Drive the `Value` property from gameplay, loading, or async operations.
4. Keep labels as separate `GPUIText` children when percentages should be visible.

Skins control the visual states. Progress components only change fill amount.
