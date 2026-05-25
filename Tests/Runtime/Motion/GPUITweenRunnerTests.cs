using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUITweenRunnerTests
    {
        [Test]
        public void TweenRunner_AppliesParallelRectAndCanvasTracks()
        {
            GameObject go = new GameObject("Tween", typeof(RectTransform), typeof(CanvasGroup));
            try
            {
                RectTransform rect = (RectTransform)go.transform;
                CanvasGroup canvasGroup = go.GetComponent<CanvasGroup>();
                GPUITweenRunner runner = go.AddComponent<GPUITweenRunner>();
                rect.anchoredPosition = Vector2.zero;
                canvasGroup.alpha = 0f;

                runner.SetSteps(GPUITweenStep.Parallel(
                    1f,
                    GPUITweenTrack.AnchoredPosition(rect, new Vector2(100f, 50f)),
                    GPUITweenTrack.CanvasGroupAlpha(canvasGroup, 1f)));

                runner.Play();
                runner.Tick(0.5f);

                Assert.That(rect.anchoredPosition, Is.EqualTo(new Vector2(50f, 25f)));
                Assert.That(canvasGroup.alpha, Is.EqualTo(0.5f));
                Assert.That(runner.IsPlaying, Is.True);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void TweenRunner_RunsSequentialSteps()
        {
            GameObject go = new GameObject("Tween", typeof(RectTransform));
            try
            {
                RectTransform rect = (RectTransform)go.transform;
                GPUITweenRunner runner = go.AddComponent<GPUITweenRunner>();

                runner.SetSteps(
                    GPUITweenStep.Parallel(0.25f, GPUITweenTrack.AnchoredPosition(rect, new Vector2(10f, 0f))),
                    GPUITweenStep.Parallel(0.25f, GPUITweenTrack.SizeDelta(rect, new Vector2(80f, 20f), false, Vector2.zero)));

                runner.Play();
                runner.Tick(0.25f);
                runner.Tick(0.125f);

                Assert.That(rect.anchoredPosition, Is.EqualTo(new Vector2(10f, 0f)));
                Assert.That(rect.sizeDelta, Is.EqualTo(new Vector2(40f, 10f)));
                Assert.That(runner.IsPlaying, Is.True);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void TweenRunner_ReplayReplacesFromCurrentValue()
        {
            GameObject go = new GameObject("Tween", typeof(RectTransform));
            try
            {
                RectTransform rect = (RectTransform)go.transform;
                GPUITweenRunner runner = go.AddComponent<GPUITweenRunner>();
                runner.SetSteps(GPUITweenStep.Parallel(1f, GPUITweenTrack.Scale(rect, new Vector3(2f, 2f, 1f))));

                runner.Play();
                runner.Tick(0.5f);
                runner.Play();
                runner.Tick(0.5f);

                Assert.That(rect.localScale.x, Is.EqualTo(1.75f).Within(0.0001f));
                Assert.That(rect.localScale.y, Is.EqualTo(1.75f).Within(0.0001f));
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void TweenTracks_ApplyGraphicShapeAndProgressValues()
        {
            GameObject go = new GameObject("Tween", typeof(RectTransform), typeof(Image), typeof(GPUIShapeRect), typeof(GPUIProgressBar));
            GameObject fillObject = new GameObject("Fill", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                Image image = go.GetComponent<Image>();
                GPUIShapeRect shape = go.GetComponent<GPUIShapeRect>();
                GPUIProgressBar progress = go.GetComponent<GPUIProgressBar>();
                progress.Fill = fillObject.GetComponent<GPUIShapeRect>();
                GPUITweenRunner runner = go.AddComponent<GPUITweenRunner>();

                image.color = Color.black;
                shape.CornerRadius = Vector4.zero;
                progress.Value = 0f;
                runner.SetSteps(GPUITweenStep.Parallel(
                    1f,
                    GPUITweenTrack.GraphicColor(image, Color.white),
                    GPUITweenTrack.ShapeCornerRadius(shape, new Vector4(8f, 8f, 8f, 8f)),
                    GPUITweenTrack.ProgressValue(progress, 1f)));

                runner.Play();
                runner.Tick(0.5f);

                Assert.That(image.color.r, Is.EqualTo(0.5f).Within(0.0001f));
                Assert.That(shape.CornerRadius.x, Is.EqualTo(4f).Within(0.0001f));
                Assert.That(progress.Value, Is.EqualTo(0.5f).Within(0.0001f));
            }
            finally
            {
                Object.DestroyImmediate(go);
                Object.DestroyImmediate(fillObject);
            }
        }
    }
}
