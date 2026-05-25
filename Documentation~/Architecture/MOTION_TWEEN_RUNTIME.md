# GPUI Motion Tween Runtime

The greenfield motion layer is a package-owned UI tween runtime. It is intentionally scoped to GPUI and UGUI feedback rather than general gameplay animation.

## Runtime Shape

- `GPUI.Motion` is the active runtime assembly.
- `GPUITweenRunner` owns update execution on the GameObject where a sequence is configured.
- `GPUITweenStep` represents one sequential step.
- Each step contains parallel `GPUITweenTrack` entries.
- Calling `Play` replaces any current run, captures current values for tracks configured with `fromCurrent`, and starts at the first step.
- Calling `Cancel` stops without changing configured target values.
- Calling `CompleteImmediately` applies final values and invokes completion.

## Supported V1 Tracks

- `CanvasGroup.alpha`
- `Graphic.color`
- `RectTransform.anchoredPosition`
- `RectTransform.localScale`
- `RectTransform.localEulerAngles`
- `RectTransform.sizeDelta`
- `GPUIShapeRect.CornerRadius`
- `GPUIShapeRect.OutlineThickness`
- `GPUIProgressBar.Value`

## Allocation Boundary

The runner stores configured steps and tracks in arrays and uses index-based update loops. Starting or configuring a tween can allocate through normal authoring APIs; the active per-frame tick path does not allocate managed collections or perform component searches.

State feedback, visibility transitions, and optional third-party adapters should build on this runtime instead of introducing separate update ownership.
