# GPUI Extensions and Binders

GPUI extensions are lightweight components that sit beside a GPUI element and receive cached lifecycle, state, interaction, or value callbacks.

## Extension Lifecycle

The active contracts are:

- `IGPUIElementInitializedExtension`
- `IGPUIAppearanceAppliedExtension`
- `IGPUIStateChangedExtension`
- `IGPUIInteractionExtension`
- `IGPUIValueChangedExtension`

`GPUIElementExtensions` builds a cache when an element registers with `GPUIManager` or falls back to local registration. Hot interaction callbacks dispatch through cached arrays rather than repeated component searches.

## Built-In Feedback Extensions

- `GPUIEventRelay`: exposes initialized, appearance, state, interaction, and value events as UnityEvents.
- `GPUIAudioFeedback`: plays configured one-shot clips for interaction and selectable state changes.
- `GPUIAnimatorStateFeedback`: writes a selectable state integer and fires interaction triggers.
- `GPUICursorHoverFeedback`: applies Palette cursor tokens on pointer enter/exit.
- `GPUITweenStateFeedback`: uses `GPUITweenRunner` for selectable state motion.
- `GPUIVisibilityTransition`: uses `GPUITweenRunner` for show/hide transitions.

## Push-Based Binders

Binders are explicit method receivers. They do not use reflection, property paths, or polling.

- `GPUIValueToTextBinder.SetValue(...)`
- `GPUIInteractableBinder.SetInteractable(bool)`
- `GPUIProgressBinder.SetNormalizedValue(float)`
- `GPUIVisibilityBinder.SetVisible(bool)`

They can be driven directly from gameplay code, UnityEvents, or future generated binding layers.
