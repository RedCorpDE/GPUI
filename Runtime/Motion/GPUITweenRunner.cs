using System;
using UnityEngine;
using UnityEngine.Events;

namespace RedCorp.GPUI
{
    [Serializable]
    public struct GPUITweenStep
    {
        [Min(0f)] public float Duration;
        public GPUITweenEase Ease;
        public bool UseUnscaledTime;
        [NonSerialized] public int TrackCount;
        public GPUITweenTrack[] Tracks;

        public static GPUITweenStep Parallel(float duration, params GPUITweenTrack[] tracks)
        {
            return new GPUITweenStep
            {
                Duration = duration,
                Ease = GPUITweenEase.Linear,
                TrackCount = tracks != null ? tracks.Length : 0,
                Tracks = tracks
            };
        }
    }

    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Motion/Tween Runner")]
    public sealed class GPUITweenRunner : MonoBehaviour
    {
        [SerializeField] private bool playOnEnable;
        [SerializeField] private bool loop;
        [SerializeField] private GPUITweenStep[] steps = Array.Empty<GPUITweenStep>();
        [SerializeField] private UnityEvent completed = new UnityEvent();

        private int stepIndex;
        private float elapsed;
        private bool isPlaying;
        private readonly GPUITweenStep[] singleStep = new GPUITweenStep[1];

        public bool IsPlaying => isPlaying;
        public UnityEvent Completed => completed;

        public void SetSteps(params GPUITweenStep[] configuredSteps)
        {
            steps = configuredSteps ?? Array.Empty<GPUITweenStep>();
        }

        public void Play()
        {
            if (steps.Length == 0)
            {
                isPlaying = false;
                return;
            }

            stepIndex = 0;
            elapsed = 0f;
            isPlaying = true;
            BeginStep();
        }

        public void PlaySingle(GPUITweenStep step)
        {
            singleStep[0] = step;
            steps = singleStep;
            Play();
        }

        public void CompleteImmediately()
        {
            if (steps.Length == 0)
                return;

            for (int i = 0; i < steps.Length; i++)
                ApplyStep(i, 1f);

            isPlaying = false;
            completed.Invoke();
        }

        public void Cancel()
        {
            isPlaying = false;
        }

        public void Tick(float deltaTime)
        {
            if (!isPlaying || steps.Length == 0)
                return;

            float remaining = Mathf.Max(0f, deltaTime);
            while (isPlaying)
            {
                GPUITweenStep step = steps[stepIndex];
                float duration = Mathf.Max(0f, step.Duration);
                elapsed += remaining;
                float normalized = duration <= 0f ? 1f : elapsed / duration;
                ApplyStep(stepIndex, GPUITweenUtility.Evaluate(step.Ease, normalized));

                if (normalized < 1f)
                    return;

                remaining = duration <= 0f ? 0f : Mathf.Max(0f, elapsed - duration);
                AdvanceStep();

                if (remaining <= 0f)
                    return;
            }
        }

        private void OnEnable()
        {
            if (playOnEnable)
                Play();
        }

        private void Update()
        {
            if (!isPlaying || steps.Length == 0)
                return;

            GPUITweenStep step = steps[stepIndex];
            Tick(step.UseUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
        }

        private void BeginStep()
        {
            if (stepIndex < 0 || stepIndex >= steps.Length)
                return;

            GPUITweenTrack[] tracks = steps[stepIndex].Tracks;
            if (tracks == null)
                return;

            int count = TrackCount(steps[stepIndex], tracks);
            for (int i = 0; i < count; i++)
                tracks[i].CaptureStart();
        }

        private void ApplyStep(int index, float t)
        {
            GPUITweenTrack[] tracks = steps[index].Tracks;
            if (tracks == null)
                return;

            int count = TrackCount(steps[index], tracks);
            for (int i = 0; i < count; i++)
                tracks[i].Apply(t);
        }

        private static int TrackCount(GPUITweenStep step, GPUITweenTrack[] tracks)
        {
            return step.TrackCount > 0 ? Mathf.Min(step.TrackCount, tracks.Length) : tracks.Length;
        }

        private void AdvanceStep()
        {
            stepIndex++;
            elapsed = 0f;

            if (stepIndex < steps.Length)
            {
                BeginStep();
                return;
            }

            if (loop)
            {
                stepIndex = 0;
                BeginStep();
                return;
            }

            isPlaying = false;
            completed.Invoke();
        }
    }
}
