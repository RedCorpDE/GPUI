using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUIExtensionTests
    {
        [Test]
        public void EventRelay_ReceivesSelectableStateChanges()
        {
            GameObject go = new GameObject("Button", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                GPUIButton button = go.AddComponent<GPUIButton>();
                GPUIEventRelay relay = go.AddComponent<GPUIEventRelay>();
                GPUISelectableVisualState received = GPUISelectableVisualState.Normal;
                relay.StateChanged.AddListener(state => received = state);
                GPUIElementExtensions.RefreshCache(button);

                button.ApplyVisualState(GPUISelectableVisualState.Pressed, null);

                Assert.That(received, Is.EqualTo(GPUISelectableVisualState.Pressed));
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void TweenStateFeedback_PlaysConfiguredStateTween()
        {
            GameObject go = new GameObject("Button", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                GPUIButton button = go.AddComponent<GPUIButton>();
                GPUITweenRunner runner = go.AddComponent<GPUITweenRunner>();
                go.AddComponent<GPUITweenStateFeedback>();
                GPUIElementExtensions.RefreshCache(button);

                button.ApplyVisualState(GPUISelectableVisualState.Highlighted, null);
                runner.Tick(0.12f);

                Assert.That(go.transform.localScale.x, Is.GreaterThan(1f));
                Assert.That(runner.IsPlaying, Is.False);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void VisibilityTransition_DeactivatesAfterHideTweenCompletes()
        {
            GameObject go = new GameObject("Panel", typeof(RectTransform), typeof(CanvasGroup), typeof(GPUITweenRunner));
            try
            {
                GPUITweenRunner runner = go.GetComponent<GPUITweenRunner>();
                GPUIVisibilityTransition transition = go.AddComponent<GPUIVisibilityTransition>();

                transition.Hide();
                runner.CompleteImmediately();

                Assert.That(go.activeSelf, Is.False);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void ValueToTextBinder_AppliesFormattedValue()
        {
            GameObject go = new GameObject("Text", typeof(RectTransform));
            try
            {
                TMP_Text text = go.AddComponent<TextMeshProUGUI>();
                GPUIValueToTextBinder binder = go.AddComponent<GPUIValueToTextBinder>();

                binder.SetValue(12);

                Assert.That(text.text, Is.EqualTo("12"));
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void ProgressBinder_AppliesNormalizedValue()
        {
            GameObject progressObject = new GameObject("Progress", typeof(RectTransform), typeof(GPUIShapeRect));
            GameObject fillObject = new GameObject("Fill", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                GPUIProgressBar progress = progressObject.AddComponent<GPUIProgressBar>();
                progress.Fill = fillObject.GetComponent<GPUIShapeRect>();
                GPUIProgressBinder binder = progressObject.AddComponent<GPUIProgressBinder>();

                binder.SetNormalizedValue(0.75f);

                Assert.That(progress.Value, Is.EqualTo(0.75f));
                Assert.That(fillObject.GetComponent<RectTransform>().anchorMax.x, Is.EqualTo(0.75f));
            }
            finally
            {
                Object.DestroyImmediate(progressObject);
                Object.DestroyImmediate(fillObject);
            }
        }
    }
}
