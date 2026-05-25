using System;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    public enum GPUITweenEase
    {
        Linear,
        EaseIn,
        EaseOut,
        EaseInOut
    }

    public enum GPUITweenTrackTarget
    {
        CanvasGroupAlpha,
        GraphicColor,
        RectTransformAnchoredPosition,
        RectTransformScale,
        RectTransformRotation,
        RectTransformSizeDelta,
        ShapeCornerRadius,
        ShapeOutlineThickness,
        ProgressValue
    }

    [Serializable]
    public struct GPUITweenTrack
    {
        [SerializeField] private GPUITweenTrackTarget target;
        [SerializeField] private bool useCurrentAsFrom;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Graphic graphic;
        [SerializeField] private RectTransform rectTransform;
        [SerializeField] private GPUIShapeRect shape;
        [SerializeField] private GPUIProgressBar progress;
        [SerializeField] private float fromFloat;
        [SerializeField] private float toFloat;
        [SerializeField] private Color fromColor;
        [SerializeField] private Color toColor;
        [SerializeField] private Vector2 fromVector2;
        [SerializeField] private Vector2 toVector2;
        [SerializeField] private Vector3 fromVector3;
        [SerializeField] private Vector3 toVector3;
        [SerializeField] private Vector4 fromVector4;
        [SerializeField] private Vector4 toVector4;

        public GPUITweenTrackTarget Target => target;

        public static GPUITweenTrack CanvasGroupAlpha(CanvasGroup target, float to, bool fromCurrent = true, float from = 0f)
        {
            return new GPUITweenTrack
            {
                target = GPUITweenTrackTarget.CanvasGroupAlpha,
                useCurrentAsFrom = fromCurrent,
                canvasGroup = target,
                fromFloat = from,
                toFloat = to
            };
        }

        public static GPUITweenTrack GraphicColor(Graphic target, Color to, bool fromCurrent = true, Color from = default)
        {
            return new GPUITweenTrack
            {
                target = GPUITweenTrackTarget.GraphicColor,
                useCurrentAsFrom = fromCurrent,
                graphic = target,
                fromColor = from,
                toColor = to
            };
        }

        public static GPUITweenTrack AnchoredPosition(RectTransform target, Vector2 to, bool fromCurrent = true, Vector2 from = default)
        {
            return new GPUITweenTrack
            {
                target = GPUITweenTrackTarget.RectTransformAnchoredPosition,
                useCurrentAsFrom = fromCurrent,
                rectTransform = target,
                fromVector2 = from,
                toVector2 = to
            };
        }

        public static GPUITweenTrack Scale(RectTransform target, Vector3 to, bool fromCurrent = true, Vector3 from = default)
        {
            return new GPUITweenTrack
            {
                target = GPUITweenTrackTarget.RectTransformScale,
                useCurrentAsFrom = fromCurrent,
                rectTransform = target,
                fromVector3 = from,
                toVector3 = to
            };
        }

        public static GPUITweenTrack Rotation(RectTransform target, Vector3 toEuler, bool fromCurrent = true, Vector3 fromEuler = default)
        {
            return new GPUITweenTrack
            {
                target = GPUITweenTrackTarget.RectTransformRotation,
                useCurrentAsFrom = fromCurrent,
                rectTransform = target,
                fromVector3 = fromEuler,
                toVector3 = toEuler
            };
        }

        public static GPUITweenTrack SizeDelta(RectTransform target, Vector2 to, bool fromCurrent = true, Vector2 from = default)
        {
            return new GPUITweenTrack
            {
                target = GPUITweenTrackTarget.RectTransformSizeDelta,
                useCurrentAsFrom = fromCurrent,
                rectTransform = target,
                fromVector2 = from,
                toVector2 = to
            };
        }

        public static GPUITweenTrack ShapeCornerRadius(GPUIShapeRect target, Vector4 to, bool fromCurrent = true, Vector4 from = default)
        {
            return new GPUITweenTrack
            {
                target = GPUITweenTrackTarget.ShapeCornerRadius,
                useCurrentAsFrom = fromCurrent,
                shape = target,
                fromVector4 = from,
                toVector4 = to
            };
        }

        public static GPUITweenTrack ShapeOutlineThickness(GPUIShapeRect target, float to, bool fromCurrent = true, float from = 0f)
        {
            return new GPUITweenTrack
            {
                target = GPUITweenTrackTarget.ShapeOutlineThickness,
                useCurrentAsFrom = fromCurrent,
                shape = target,
                fromFloat = from,
                toFloat = to
            };
        }

        public static GPUITweenTrack ProgressValue(GPUIProgressBar target, float to, bool fromCurrent = true, float from = 0f)
        {
            return new GPUITweenTrack
            {
                target = GPUITweenTrackTarget.ProgressValue,
                useCurrentAsFrom = fromCurrent,
                progress = target,
                fromFloat = from,
                toFloat = Mathf.Clamp01(to)
            };
        }

        public void CaptureStart()
        {
            if (!useCurrentAsFrom)
                return;

            switch (target)
            {
                case GPUITweenTrackTarget.CanvasGroupAlpha:
                    if (canvasGroup != null)
                        fromFloat = canvasGroup.alpha;
                    break;
                case GPUITweenTrackTarget.GraphicColor:
                    if (graphic != null)
                        fromColor = graphic.color;
                    break;
                case GPUITweenTrackTarget.RectTransformAnchoredPosition:
                    if (rectTransform != null)
                        fromVector2 = rectTransform.anchoredPosition;
                    break;
                case GPUITweenTrackTarget.RectTransformScale:
                    if (rectTransform != null)
                        fromVector3 = rectTransform.localScale;
                    break;
                case GPUITweenTrackTarget.RectTransformRotation:
                    if (rectTransform != null)
                        fromVector3 = rectTransform.localEulerAngles;
                    break;
                case GPUITweenTrackTarget.RectTransformSizeDelta:
                    if (rectTransform != null)
                        fromVector2 = rectTransform.sizeDelta;
                    break;
                case GPUITweenTrackTarget.ShapeCornerRadius:
                    if (shape != null)
                        fromVector4 = shape.CornerRadius;
                    break;
                case GPUITweenTrackTarget.ShapeOutlineThickness:
                    if (shape != null)
                        fromFloat = shape.OutlineThickness;
                    break;
                case GPUITweenTrackTarget.ProgressValue:
                    if (progress != null)
                        fromFloat = progress.Value;
                    break;
            }
        }

        public void Apply(float t)
        {
            switch (target)
            {
                case GPUITweenTrackTarget.CanvasGroupAlpha:
                    if (canvasGroup != null)
                        canvasGroup.alpha = Mathf.LerpUnclamped(fromFloat, toFloat, t);
                    break;
                case GPUITweenTrackTarget.GraphicColor:
                    if (graphic != null)
                        graphic.color = Color.LerpUnclamped(fromColor, toColor, t);
                    break;
                case GPUITweenTrackTarget.RectTransformAnchoredPosition:
                    if (rectTransform != null)
                        rectTransform.anchoredPosition = Vector2.LerpUnclamped(fromVector2, toVector2, t);
                    break;
                case GPUITweenTrackTarget.RectTransformScale:
                    if (rectTransform != null)
                        rectTransform.localScale = Vector3.LerpUnclamped(fromVector3, toVector3, t);
                    break;
                case GPUITweenTrackTarget.RectTransformRotation:
                    if (rectTransform != null)
                        rectTransform.localEulerAngles = Vector3.LerpUnclamped(fromVector3, toVector3, t);
                    break;
                case GPUITweenTrackTarget.RectTransformSizeDelta:
                    if (rectTransform != null)
                        rectTransform.sizeDelta = Vector2.LerpUnclamped(fromVector2, toVector2, t);
                    break;
                case GPUITweenTrackTarget.ShapeCornerRadius:
                    if (shape != null)
                        shape.CornerRadius = Vector4.LerpUnclamped(fromVector4, toVector4, t);
                    break;
                case GPUITweenTrackTarget.ShapeOutlineThickness:
                    if (shape != null)
                        shape.OutlineThickness = Mathf.LerpUnclamped(fromFloat, toFloat, t);
                    break;
                case GPUITweenTrackTarget.ProgressValue:
                    if (progress != null)
                        progress.Value = Mathf.LerpUnclamped(fromFloat, toFloat, t);
                    break;
            }
        }
    }

    public static class GPUITweenUtility
    {
        public static float Evaluate(GPUITweenEase ease, float t)
        {
            t = Mathf.Clamp01(t);
            switch (ease)
            {
                case GPUITweenEase.EaseIn:
                    return t * t;
                case GPUITweenEase.EaseOut:
                    return 1f - (1f - t) * (1f - t);
                case GPUITweenEase.EaseInOut:
                    return t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) * 0.5f;
                default:
                    return t;
            }
        }
    }
}
