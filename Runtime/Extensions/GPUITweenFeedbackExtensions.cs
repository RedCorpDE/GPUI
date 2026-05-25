using System;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    [Serializable]
    public struct GPUITweenFeedbackState
    {
        public bool Enabled;
        [Min(0f)] public float Duration;
        public GPUITweenEase Ease;
        public bool UseUnscaledTime;
        public bool AnimateAlpha;
        [Range(0f, 1f)] public float Alpha;
        public bool AnimateScale;
        public Vector3 Scale;
        public bool AnimateAnchoredPosition;
        public Vector2 AnchoredPosition;
        public bool AnimateGraphicColor;
        public Color GraphicColor;
    }

    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Extensions/Tween State Feedback")]
    public sealed class GPUITweenStateFeedback : MonoBehaviour, IGPUIStateChangedExtension
    {
        [SerializeField] private GPUITweenRunner runner;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Graphic graphic;
        [SerializeField] private RectTransform rectTransform;
        [SerializeField] private GPUITweenFeedbackState normal = DefaultState(1f);
        [SerializeField] private GPUITweenFeedbackState highlighted = DefaultState(1.03f);
        [SerializeField] private GPUITweenFeedbackState pressed = DefaultState(0.97f);
        [SerializeField] private GPUITweenFeedbackState selected = DefaultState(1.02f);
        [SerializeField] private GPUITweenFeedbackState disabled = DisabledState();

        private readonly GPUITweenTrack[] tracks = new GPUITweenTrack[4];
        private bool targetsResolved;

        public void OnStateChanged(IGPUIElement element, GPUISelectableVisualState state)
        {
            EnsureTargets();
            Play(StateConfig(state));
        }

        private void Reset()
        {
            runner = GetComponent<GPUITweenRunner>();
            canvasGroup = GetComponent<CanvasGroup>();
            graphic = GetComponent<Graphic>();
            rectTransform = transform as RectTransform;
        }

        private void Play(GPUITweenFeedbackState state)
        {
            if (!state.Enabled || runner == null)
                return;

            int count = 0;
            if (state.AnimateAlpha && canvasGroup != null)
                tracks[count++] = GPUITweenTrack.CanvasGroupAlpha(canvasGroup, state.Alpha);
            if (state.AnimateScale && rectTransform != null)
                tracks[count++] = GPUITweenTrack.Scale(rectTransform, state.Scale);
            if (state.AnimateAnchoredPosition && rectTransform != null)
                tracks[count++] = GPUITweenTrack.AnchoredPosition(rectTransform, state.AnchoredPosition);
            if (state.AnimateGraphicColor && graphic != null)
                tracks[count++] = GPUITweenTrack.GraphicColor(graphic, state.GraphicColor);

            if (count == 0)
                return;

            runner.PlaySingle(new GPUITweenStep
            {
                Duration = state.Duration,
                Ease = state.Ease,
                UseUnscaledTime = state.UseUnscaledTime,
                TrackCount = count,
                Tracks = tracks
            });
        }

        private void EnsureTargets()
        {
            if (targetsResolved)
                return;

            if (runner == null)
                runner = GetComponent<GPUITweenRunner>();
            if (runner == null)
                runner = gameObject.AddComponent<GPUITweenRunner>();
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();
            if (graphic == null)
                graphic = GetComponent<Graphic>();
            if (rectTransform == null)
                rectTransform = transform as RectTransform;
            targetsResolved = true;
        }

        private GPUITweenFeedbackState StateConfig(GPUISelectableVisualState state)
        {
            switch (state)
            {
                case GPUISelectableVisualState.Highlighted:
                    return highlighted;
                case GPUISelectableVisualState.Pressed:
                    return pressed;
                case GPUISelectableVisualState.Selected:
                    return selected;
                case GPUISelectableVisualState.Disabled:
                    return disabled;
                default:
                    return normal;
            }
        }

        private static GPUITweenFeedbackState DefaultState(float scale)
        {
            return new GPUITweenFeedbackState
            {
                Enabled = true,
                Duration = 0.12f,
                Ease = GPUITweenEase.EaseOut,
                AnimateScale = true,
                Scale = new Vector3(scale, scale, 1f)
            };
        }

        private static GPUITweenFeedbackState DisabledState()
        {
            GPUITweenFeedbackState state = DefaultState(1f);
            state.AnimateAlpha = true;
            state.Alpha = 0.55f;
            return state;
        }
    }

    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Extensions/Visibility Transition")]
    public sealed class GPUIVisibilityTransition : MonoBehaviour
    {
        [SerializeField] private GPUITweenRunner runner;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private RectTransform rectTransform;
        [SerializeField] private GPUIWindow window;
        [SerializeField] private GameObject targetObject;
        [SerializeField] private GPUITweenFeedbackState show = ShowState();
        [SerializeField] private GPUITweenFeedbackState hide = HideState();

        private readonly GPUITweenTrack[] tracks = new GPUITweenTrack[3];
        private bool deactivateAfterTween;
        private bool targetsResolved;

        public void Show()
        {
            EnsureTargets();
            deactivateAfterTween = false;
            targetObject?.SetActive(true);
            Play(show);
        }

        public void Hide()
        {
            EnsureTargets();
            deactivateAfterTween = true;
            Play(hide);
        }

        public void SetVisible(bool visible)
        {
            if (visible)
                Show();
            else
                Hide();
        }

        private void OnEnable()
        {
            EnsureTargets();
            if (runner != null)
                runner.Completed.AddListener(OnTweenCompleted);
        }

        private void OnDisable()
        {
            if (runner != null)
                runner.Completed.RemoveListener(OnTweenCompleted);
        }

        private void Reset()
        {
            runner = GetComponent<GPUITweenRunner>();
            canvasGroup = GetComponent<CanvasGroup>();
            rectTransform = transform as RectTransform;
            window = GetComponent<GPUIWindow>();
            targetObject = gameObject;
        }

        private void Play(GPUITweenFeedbackState state)
        {
            if (!state.Enabled || runner == null)
                return;

            int count = 0;
            if (state.AnimateAlpha && canvasGroup != null)
                tracks[count++] = GPUITweenTrack.CanvasGroupAlpha(canvasGroup, state.Alpha);
            if (state.AnimateScale && rectTransform != null)
                tracks[count++] = GPUITweenTrack.Scale(rectTransform, state.Scale);
            if (state.AnimateAnchoredPosition && rectTransform != null)
                tracks[count++] = GPUITweenTrack.AnchoredPosition(rectTransform, state.AnchoredPosition);

            if (count == 0)
            {
                OnTweenCompleted();
                return;
            }

            runner.PlaySingle(new GPUITweenStep
            {
                Duration = state.Duration,
                Ease = state.Ease,
                UseUnscaledTime = state.UseUnscaledTime,
                TrackCount = count,
                Tracks = tracks
            });
        }

        private void EnsureTargets()
        {
            if (targetsResolved)
                return;

            if (runner == null)
                runner = GetComponent<GPUITweenRunner>();
            if (runner == null)
                runner = gameObject.AddComponent<GPUITweenRunner>();
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();
            if (rectTransform == null)
                rectTransform = transform as RectTransform;
            if (window == null)
                window = GetComponent<GPUIWindow>();
            if (targetObject == null)
                targetObject = gameObject;
            targetsResolved = true;
        }

        private void OnTweenCompleted()
        {
            if (!deactivateAfterTween)
                return;

            if (window != null)
                window.Hide();
            else
                targetObject?.SetActive(false);
        }

        private static GPUITweenFeedbackState ShowState()
        {
            return new GPUITweenFeedbackState
            {
                Enabled = true,
                Duration = 0.16f,
                Ease = GPUITweenEase.EaseOut,
                AnimateAlpha = true,
                Alpha = 1f,
                AnimateScale = true,
                Scale = Vector3.one
            };
        }

        private static GPUITweenFeedbackState HideState()
        {
            return new GPUITweenFeedbackState
            {
                Enabled = true,
                Duration = 0.12f,
                Ease = GPUITweenEase.EaseIn,
                AnimateAlpha = true,
                Alpha = 0f,
                AnimateScale = true,
                Scale = new Vector3(0.98f, 0.98f, 1f)
            };
        }
    }
}
