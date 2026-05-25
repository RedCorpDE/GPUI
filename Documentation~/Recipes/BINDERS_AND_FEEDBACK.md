# Binders and Feedback Recipe

## Interaction Feedback

1. Add a GPUI selectable element such as `GPUIButton` or `GPUIToggle`.
2. Add `GPUITweenStateFeedback` for scale/alpha/color state motion.
3. Add `GPUIAudioFeedback` when hover/click clips are needed.
4. Add `GPUICursorHoverFeedback` to switch to a Palette cursor token while hovered.
5. Add `GPUIEventRelay` when designers need UnityEvents for state, click, submit, or value changes.

## Push Binding

Use explicit binder methods from gameplay code or UnityEvents:

```csharp
scoreTextBinder.SetValue(score);
buyButtonBinder.SetInteractable(canBuy);
progressBinder.SetNormalizedValue(loadProgress);
settingsPanelBinder.SetVisible(isOpen);
```

This keeps v1 binding predictable: no reflection paths, no polling, and no hidden scene-wide binding service.
