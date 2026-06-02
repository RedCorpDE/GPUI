using System.Collections.Generic;
using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    public sealed class UiTweenRunner : MonoBehaviour
    {
        private static readonly Dictionary<Component, UiTweenRunner> Runners = new Dictionary<Component, UiTweenRunner>();
        private readonly List<Track> tracks = new List<Track>();

        public static void PlayScale(RectTransform target, Vector3 scale, float duration, AnimationCurve curve)
        {
            if (target == null)
                return;

            UiTweenRunner runner = For(target);
            runner.tracks.Add(new Track
            {
                target = target,
                property = UiTweenProperty.Scale,
                startVector3 = target.localScale,
                endVector3 = scale,
                duration = Mathf.Max(0.001f, duration),
                curve = curve ?? AnimationCurve.Linear(0f, 0f, 1f, 1f)
            });
        }

        public static void PlayAlpha(CanvasGroup target, float alpha, float duration, AnimationCurve curve)
        {
            if (target == null)
                return;

            UiTweenRunner runner = For(target);
            runner.tracks.Add(new Track
            {
                target = target,
                property = UiTweenProperty.Alpha,
                startFloat = target.alpha,
                endFloat = alpha,
                duration = Mathf.Max(0.001f, duration),
                curve = curve ?? AnimationCurve.Linear(0f, 0f, 1f, 1f)
            });
        }

        private static UiTweenRunner For(Component target)
        {
            if (Runners.TryGetValue(target, out UiTweenRunner runner) && runner != null)
                return runner;

            runner = target.gameObject.GetComponent<UiTweenRunner>();
            if (runner == null)
                runner = target.gameObject.AddComponent<UiTweenRunner>();
            Runners[target] = runner;
            return runner;
        }

        private void Update()
        {
            float delta = Time.unscaledDeltaTime;
            for (int i = tracks.Count - 1; i >= 0; i--)
            {
                Track track = tracks[i];
                track.elapsed += delta;
                float t = Mathf.Clamp01(track.elapsed / track.duration);
                float eased = track.curve.Evaluate(t);
                Apply(track, eased);
                if (t >= 1f)
                    tracks.RemoveAt(i);
                else
                    tracks[i] = track;
            }
        }

        private static void Apply(Track track, float t)
        {
            if (track.target is RectTransform rect && track.property == UiTweenProperty.Scale)
                rect.localScale = Vector3.LerpUnclamped(track.startVector3, track.endVector3, t);
            else if (track.target is CanvasGroup group && track.property == UiTweenProperty.Alpha)
                group.alpha = Mathf.LerpUnclamped(track.startFloat, track.endFloat, t);
        }

        private struct Track
        {
            public Component target;
            public UiTweenProperty property;
            public float elapsed;
            public float duration;
            public AnimationCurve curve;
            public float startFloat;
            public float endFloat;
            public Vector3 startVector3;
            public Vector3 endVector3;
        }
    }
}
