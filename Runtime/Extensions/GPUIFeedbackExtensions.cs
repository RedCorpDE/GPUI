using System;
using UnityEngine;
using UnityEngine.Events;

namespace RedCorp.GPUI
{
    [Serializable]
    public sealed class GPUIStateUnityEvent : UnityEvent<GPUISelectableVisualState> { }

    [Serializable]
    public sealed class GPUIObjectUnityEvent : UnityEvent<object> { }

    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Extensions/Event Relay")]
    public sealed class GPUIEventRelay : MonoBehaviour, IGPUIElementInitializedExtension, IGPUIAppearanceAppliedExtension, IGPUIStateChangedExtension, IGPUIInteractionExtension, IGPUIValueChangedExtension
    {
        [SerializeField] private UnityEvent initialized = new UnityEvent();
        [SerializeField] private UnityEvent appearanceApplied = new UnityEvent();
        [SerializeField] private GPUIStateUnityEvent stateChanged = new GPUIStateUnityEvent();
        [SerializeField] private UnityEvent pointerEntered = new UnityEvent();
        [SerializeField] private UnityEvent pointerExited = new UnityEvent();
        [SerializeField] private UnityEvent submitted = new UnityEvent();
        [SerializeField] private UnityEvent clicked = new UnityEvent();
        [SerializeField] private GPUIObjectUnityEvent valueChanged = new GPUIObjectUnityEvent();

        public UnityEvent Initialized => initialized;
        public UnityEvent AppearanceApplied => appearanceApplied;
        public GPUIStateUnityEvent StateChanged => stateChanged;
        public UnityEvent PointerEntered => pointerEntered;
        public UnityEvent PointerExited => pointerExited;
        public UnityEvent Submitted => submitted;
        public UnityEvent Clicked => clicked;
        public GPUIObjectUnityEvent ValueChanged => valueChanged;

        public void OnElementInitialized(IGPUIElement element) => initialized.Invoke();
        public void OnAppearanceApplied(IGPUIElement element) => appearanceApplied.Invoke();
        public void OnStateChanged(IGPUIElement element, GPUISelectableVisualState state) => stateChanged.Invoke(state);
        public void OnPointerEntered(IGPUIElement element) => pointerEntered.Invoke();
        public void OnPointerExited(IGPUIElement element) => pointerExited.Invoke();
        public void OnSubmitted(IGPUIElement element) => submitted.Invoke();
        public void OnClicked(IGPUIElement element) => clicked.Invoke();
        public void OnValueChanged(IGPUIElement element, object value) => valueChanged.Invoke(value);
    }

    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Extensions/Audio Feedback")]
    public sealed class GPUIAudioFeedback : MonoBehaviour, IGPUIInteractionExtension, IGPUIStateChangedExtension
    {
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip pointerEnterClip;
        [SerializeField] private AudioClip pointerExitClip;
        [SerializeField] private AudioClip submitClip;
        [SerializeField] private AudioClip clickClip;
        [SerializeField] private AudioClip highlightedClip;
        [SerializeField] private AudioClip pressedClip;
        [SerializeField] private AudioClip selectedClip;
        [SerializeField] private AudioClip disabledClip;
        [Range(0f, 1f)]
        [SerializeField] private float volume = 1f;

        public void OnPointerEntered(IGPUIElement element) => Play(pointerEnterClip);
        public void OnPointerExited(IGPUIElement element) => Play(pointerExitClip);
        public void OnSubmitted(IGPUIElement element) => Play(submitClip);
        public void OnClicked(IGPUIElement element) => Play(clickClip);

        public void OnStateChanged(IGPUIElement element, GPUISelectableVisualState state)
        {
            switch (state)
            {
                case GPUISelectableVisualState.Highlighted:
                    Play(highlightedClip);
                    break;
                case GPUISelectableVisualState.Pressed:
                    Play(pressedClip);
                    break;
                case GPUISelectableVisualState.Selected:
                    Play(selectedClip);
                    break;
                case GPUISelectableVisualState.Disabled:
                    Play(disabledClip);
                    break;
            }
        }

        private void Reset()
        {
            audioSource = GetComponent<AudioSource>();
        }

        private void Play(AudioClip clip)
        {
            if (clip == null)
                return;

            if (audioSource == null)
                audioSource = GetComponent<AudioSource>();

            audioSource?.PlayOneShot(clip, volume);
        }
    }

    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Extensions/Animator State Feedback")]
    public sealed class GPUIAnimatorStateFeedback : MonoBehaviour, IGPUIStateChangedExtension, IGPUIInteractionExtension
    {
        [SerializeField] private Animator animator;
        [SerializeField] private string stateParameter = "GPUIState";
        [SerializeField] private string pointerEnterTrigger = "PointerEnter";
        [SerializeField] private string pointerExitTrigger = "PointerExit";
        [SerializeField] private string submitTrigger = "Submit";
        [SerializeField] private string clickTrigger = "Click";

        public void OnStateChanged(IGPUIElement element, GPUISelectableVisualState state)
        {
            EnsureAnimator();
            if (animator != null && !string.IsNullOrEmpty(stateParameter))
                animator.SetInteger(stateParameter, (int)state);
        }

        public void OnPointerEntered(IGPUIElement element) => SetTrigger(pointerEnterTrigger);
        public void OnPointerExited(IGPUIElement element) => SetTrigger(pointerExitTrigger);
        public void OnSubmitted(IGPUIElement element) => SetTrigger(submitTrigger);
        public void OnClicked(IGPUIElement element) => SetTrigger(clickTrigger);

        private void Reset()
        {
            animator = GetComponent<Animator>();
        }

        private void SetTrigger(string trigger)
        {
            EnsureAnimator();
            if (animator != null && !string.IsNullOrEmpty(trigger))
                animator.SetTrigger(trigger);
        }

        private void EnsureAnimator()
        {
            if (animator == null)
                animator = GetComponent<Animator>();
        }
    }

    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Extensions/Cursor Hover Feedback")]
    public sealed class GPUICursorHoverFeedback : MonoBehaviour, IGPUIInteractionExtension
    {
        [SerializeField] private GPUICursorToken hoverCursor = GPUICursorToken.Interactable;
        [SerializeField] private GPUICursorToken exitCursor = GPUICursorToken.Default;

        public void OnPointerEntered(IGPUIElement element)
        {
            GPUIManager.Instance?.ApplyCursor(hoverCursor);
        }

        public void OnPointerExited(IGPUIElement element)
        {
            GPUIManager.Instance?.ApplyCursor(exitCursor);
        }

        public void OnSubmitted(IGPUIElement element) { }
        public void OnClicked(IGPUIElement element) { }
    }
}
