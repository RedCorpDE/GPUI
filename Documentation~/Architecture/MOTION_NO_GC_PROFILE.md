# GPUI Motion No-GC Profile Notes

This note records the current no-GC interaction and animation audit for the greenfield runtime.

## Current Hot Paths

- `GPUITweenRunner.Tick` uses index-based loops over configured arrays.
- `GPUITweenRunner.PlaySingle` reuses a one-step sequence array.
- `GPUITweenStateFeedback` and `GPUIVisibilityTransition` reuse fixed track buffers before handing them to the runner.
- `GPUIElementExtensions` caches extension arrays at registration/cache-refresh time.
- Selectable state, pointer, submit, click, and value callbacks dispatch through cached arrays.

## Allowed Allocation Points

- Authoring-time configuration.
- `GPUIElementExtensions.RefreshCache` or element registration.
- Creating or changing configured tween arrays through public setup APIs.
- UnityEvent listener changes.

## Follow-Up Profiling Protocol

Before release candidate, run the Unity Profiler in Play Mode with deep profiling disabled and confirm no managed allocations for:

- Repeated button hover/press/release.
- Repeated toggle on/off.
- `GPUITweenRunner.Tick` with active state feedback.
- Visibility show/hide replay.
- Progress value updates driven by `GPUIProgressBinder`.

Any Unity-internal allocations discovered there should be documented with exact Unity version and callstack.
