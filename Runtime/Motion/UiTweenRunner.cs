using System.Collections.Generic;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace RedCorp.GPUI.Runtime
{
    // This private immutable-in-use fallback curve has no scene or session owner.
    [NoAutoStaticsCleanup]
    [DisallowMultipleComponent]
    [AddComponentMenu("")]
    public sealed class UiTweenRunner : MonoBehaviour
    {
        private static readonly AnimationCurve LinearCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        private readonly List<Track> tracks = new List<Track>();

        public static void PlayScale(RectTransform target, Vector3 scale, float duration, AnimationCurve curve)
        {
            if (target == null)
                return;

            if (!Application.IsPlaying(target.gameObject) || !target.gameObject.activeInHierarchy || !IsPositiveDuration(duration))
            {
                CancelScale(target);
                target.localScale = scale;
                return;
            }

            For(target).Replace(new Track
            {
                target = target,
                property = UiTweenProperty.Scale,
                startVector3 = target.localScale,
                endVector3 = scale,
                duration = duration,
                curve = curve ?? LinearCurve
            });
        }

        public static void PlayAlpha(CanvasGroup target, float alpha, float duration, AnimationCurve curve)
        {
            if (target == null)
                return;

            if (!Application.IsPlaying(target.gameObject) || !target.gameObject.activeInHierarchy || !IsPositiveDuration(duration))
            {
                CancelAlpha(target);
                target.alpha = alpha;
                return;
            }

            For(target).Replace(new Track
            {
                target = target,
                property = UiTweenProperty.Alpha,
                startFloat = target.alpha,
                endFloat = alpha,
                duration = duration,
                curve = curve ?? LinearCurve
            });
        }

        private static bool IsPositiveDuration(float duration) =>
            duration > 0f && !float.IsInfinity(duration) && !float.IsNaN(duration);

        private void Awake()
        {
            // Idle controls must not leave one enabled Update callback each.
            enabled = false;
        }

        internal static void CancelScale(RectTransform target) => Cancel(target, UiTweenProperty.Scale);
        internal static void CancelAlpha(CanvasGroup target) => Cancel(target, UiTweenProperty.Alpha);

        private static void Cancel(Component target, UiTweenProperty property)
        {
            if (target != null && target.TryGetComponent(out UiTweenRunner runner))
            {
                runner.Remove(target, property);
                runner.SleepIfIdle();
            }
        }

        private static UiTweenRunner For(Component target)
        {
            if (!target.TryGetComponent(out UiTweenRunner runner))
            {
                runner = target.gameObject.AddComponent<UiTweenRunner>();
                runner.hideFlags = HideFlags.HideInInspector | HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
            }

            return runner;
        }

        private void Replace(Track track)
        {
            Remove(track.target, track.property);
            tracks.Add(track);
            if (!enabled)
                enabled = true;

            if (!isActiveAndEnabled)
            {
                Apply(track, 1f);
                tracks.Clear();
                SleepIfIdle();
            }
        }

        private void Remove(Component target, UiTweenProperty property)
        {
            for (int i = tracks.Count - 1; i >= 0; i--)
            {
                if (tracks[i].target == target && tracks[i].property == property)
                    tracks.RemoveAt(i);
            }
        }

        private void OnDisable()
        {
            // Complete to the latest destination. Re-enabling must not replay old transitions.
            for (int i = tracks.Count - 1; i >= 0; i--)
            {
                if (tracks[i].target != null)
                    Apply(tracks[i], 1f);
            }

            tracks.Clear();
        }

        private void Update()
        {
            float delta = Time.unscaledDeltaTime;
            for (int i = tracks.Count - 1; i >= 0; i--)
            {
                Track track = tracks[i];
                if (track.target == null)
                {
                    tracks.RemoveAt(i);
                    continue;
                }

                track.elapsed += delta;
                float t = Mathf.Clamp01(track.elapsed / track.duration);
                Apply(track, t >= 1f ? 1f : track.curve.Evaluate(t));
                if (t >= 1f)
                    tracks.RemoveAt(i);
                else
                    tracks[i] = track;
            }

            SleepIfIdle();
        }

        private void SleepIfIdle()
        {
            if (tracks.Count == 0 && enabled)
                enabled = false;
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
