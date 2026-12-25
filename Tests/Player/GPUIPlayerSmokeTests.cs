using System.Collections;
using NUnit.Framework;
using RedCorp.GPUI.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace RedCorp.GPUI.Tests.Player
{
    // A real PlayMode/player test assembly: no UnityEditor or EnterPlayMode command.
    public sealed class GPUIPlayerSmokeTests
    {
        [Test]
        public void Layout_UsesNativeVersionedMeasurementsAndFlexLimits()
        {
            GameObject root = new GameObject("GPUI Layout Smoke", typeof(RectTransform), typeof(UiAutoLayout));
            try
            {
                RectTransform rect = root.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(200f, 100f);
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                layout.LocalStyle.gap = UiFloatReference.Literal(10f);
                layout.LocalStyle.childAlignment = TextAnchor.MiddleCenter;
                layout.RefreshStyle();
                LayoutElement first = AddLayoutChild(root.transform, 40f, 20f);
                LayoutElement second = AddLayoutChild(root.transform, 40f, 20f);
#if UNITY_6000_6_OR_NEWER
                first.maxWidth = 50f;
                second.maxWidth = 200f;
#endif
                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(90f, layout.preferredWidth, 0.001f);
                Assert.AreEqual(2f, layout.flexibleWidth, 0.001f);
#if UNITY_6000_6_OR_NEWER
                Assert.AreEqual(260f, layout.maxWidth, 0.001f);
                Assert.AreEqual(50f, first.GetComponent<RectTransform>().rect.width, 0.001f);
                Assert.AreEqual(140f, second.GetComponent<RectTransform>().rect.width, 0.001f);

                second.maxWidth = 80f;
                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(140f, layout.maxWidth, 0.001f);
                Assert.AreEqual(80f, second.GetComponent<RectTransform>().rect.width, 0.001f);
                RectTransform firstRect = first.GetComponent<RectTransform>();
                Assert.AreEqual(30f, firstRect.anchoredPosition.x - firstRect.rect.width * firstRect.pivot.x, 0.001f);
#else
                Assert.AreEqual(95f, first.GetComponent<RectTransform>().rect.width, 0.001f);
                Assert.AreEqual(95f, second.GetComponent<RectTransform>().rect.width, 0.001f);
#endif
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
            }
        }

        [UnityTest]
        public IEnumerator Tween_SleepsAfterCompletionAndWakesForNextRequest()
        {
            GameObject root = new GameObject("GPUI Tween Smoke", typeof(CanvasGroup));
            CanvasGroup group = root.GetComponent<CanvasGroup>();
            try
            {
                UiTweenRunner.PlayAlpha(group, 0.25f, 0.02f, null);
                UiTweenRunner runner = root.GetComponent<UiTweenRunner>();
                Assert.NotNull(runner);
                Assert.True(runner.enabled);
                yield return new WaitForSecondsRealtime(0.1f);

                Assert.AreEqual(0.25f, group.alpha, 0.001f);
                Assert.False(runner.enabled);
                UiTweenRunner.PlayAlpha(group, 0.75f, 0.02f, null);
                Assert.True(runner.enabled);
                Assert.AreEqual(1, root.GetComponents<UiTweenRunner>().Length);
                yield return new WaitForSecondsRealtime(0.1f);

                Assert.AreEqual(0.75f, group.alpha, 0.001f);
                Assert.False(runner.enabled);
                UiTweenRunner.PlayAlpha(group, 1f, float.PositiveInfinity, null);
                Assert.AreEqual(1f, group.alpha, 0.001f);
                Assert.False(runner.enabled);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
            }
        }

        [Test]
        public void Slider_RemovingPressedHandleRestoresItsAuthoredScale()
        {
            EventSystem events = EventSystem.current;
            GameObject temporaryEvents = null;
            if (events == null)
            {
                temporaryEvents = new GameObject("GPUI Slider Events", typeof(EventSystem));
                events = temporaryEvents.GetComponent<EventSystem>();
            }
            GameObject previousSelection = events.currentSelectedGameObject;
            GameObject root = new GameObject("Slider", typeof(RectTransform), typeof(UiSlider));
            try
            {
                UiSlider slider = root.GetComponent<UiSlider>();
                GameObject handleObject = new GameObject("Handle", typeof(RectTransform));
                handleObject.transform.SetParent(root.transform, false);
                RectTransform handle = handleObject.GetComponent<RectTransform>();
                Vector3 authored = new Vector3(2f, 1.5f, 1f);
                handle.localScale = authored;
                slider.handleRect = handle;
                slider.LocalStyle.handlePressedScale = 0.5f;
                slider.LocalStyle.transitionDuration = 0f;
                slider.RefreshStyle();
                var pointer = new PointerEventData(events) { button = PointerEventData.InputButton.Left };
                slider.OnPointerDown(pointer);
                Assert.AreEqual(authored * 0.5f, handle.localScale);

                slider.handleRect = null;
                slider.RefreshStyle();
                Assert.AreEqual(authored, handle.localScale);
                slider.OnPointerUp(pointer);
                Assert.AreEqual(authored, handle.localScale);
            }
            finally
            {
                root.SetActive(false);
                if (events != null)
                    events.SetSelectedGameObject(previousSelection);
                Object.Destroy(root);
                if (temporaryEvents != null)
                {
                    temporaryEvents.SetActive(false);
                    Object.Destroy(temporaryEvents);
                }
            }
        }

        [Test]
        public void Button_PressAndDisablePreserveAuthoredScale()
        {
            EventSystem events = EventSystem.current;
            GameObject temporaryEvents = null;
            if (events == null)
            {
                temporaryEvents = new GameObject("GPUI Events Smoke", typeof(EventSystem));
                events = temporaryEvents.GetComponent<EventSystem>();
            }

            GameObject previousSelection = events.currentSelectedGameObject;
            GameObject root = new GameObject("GPUI Button Smoke", typeof(RectTransform), typeof(UiRectShape));
            try
            {
                root.SetActive(false);
                Vector3 authored = new Vector3(2f, 1.5f, 1f);
                root.transform.localScale = authored;
                UiButton button = root.AddComponent<UiButton>();
                button.targetGraphic = root.GetComponent<UiRectShape>();
                button.LocalStyle.transitionDuration = 0f;
                button.LocalStyle.pressed.scale = 0.8f;
                button.LocalStyle.normal.scale = 1f;
                root.SetActive(true);

                var pointer = new PointerEventData(events) { button = PointerEventData.InputButton.Left };
                button.OnPointerDown(pointer);
                Assert.AreEqual(authored * 0.8f, root.transform.localScale);
                button.enabled = false;
                Assert.AreEqual(authored, root.transform.localScale);
                button.enabled = true;
                Assert.AreEqual(authored, root.transform.localScale);
            }
            finally
            {
                events.SetSelectedGameObject(previousSelection);
                root.SetActive(false);
                Object.Destroy(root);
                if (temporaryEvents != null)
                {
                    temporaryEvents.SetActive(false);
                    Object.Destroy(temporaryEvents);
                }
            }
        }

        [Test]
        public void Visibility_ClearsHiddenFocusAndRestoresAuthoredInteraction()
        {
            EventSystem events = EventSystem.current;
            GameObject temporaryEvents = null;
            if (events == null)
            {
                temporaryEvents = new GameObject("GPUI Focus Smoke", typeof(EventSystem));
                events = temporaryEvents.GetComponent<EventSystem>();
            }

            GameObject previousSelection = events.currentSelectedGameObject;
            GameObject root = new GameObject("GPUI Visibility Smoke", typeof(RectTransform), typeof(CanvasGroup), typeof(LayoutElement));
            GameObject item = new GameObject("Inside", typeof(RectTransform), typeof(Button));
            item.transform.SetParent(root.transform, false);
            GameObject outside = new GameObject("Outside", typeof(RectTransform), typeof(Button));
            try
            {
                CanvasGroup group = root.GetComponent<CanvasGroup>();
                group.blocksRaycasts = false;
                LayoutElement layout = root.GetComponent<LayoutElement>();
                layout.ignoreLayout = true;
                UiVisibilityController visibility = root.AddComponent<UiVisibilityController>();
                visibility.FocusOnHide = outside.GetComponent<Button>();
                events.SetSelectedGameObject(item);

                visibility.Hide();
                Assert.AreSame(outside, events.currentSelectedGameObject);
                Assert.False(group.interactable);
                Assert.False(group.blocksRaycasts);
                visibility.Show();
                Assert.True(group.interactable);
                Assert.False(group.blocksRaycasts);
                Assert.True(layout.ignoreLayout);

                // An existing selection unrelated to the hidden subtree remains untouched.
                events.SetSelectedGameObject(outside);
                visibility.Hide();
                Assert.AreSame(outside, events.currentSelectedGameObject);
            }
            finally
            {
                events.SetSelectedGameObject(previousSelection);
                root.SetActive(false);
                Object.Destroy(root);
                Object.Destroy(outside);
                if (temporaryEvents != null)
                {
                    temporaryEvents.SetActive(false);
                    Object.Destroy(temporaryEvents);
                }
            }
        }

        [Test]
        public void Shadow_IsDecorativeAndDoesNotConsumeLayoutSpace()
        {
            GameObject root = new GameObject("GPUI Shadow Smoke", typeof(RectTransform), typeof(UiRectShape), typeof(UiAutoLayout));
            try
            {
                UiRectShape shape = root.GetComponent<UiRectShape>();
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                UiPanelStyleData style = new UiPanelStyleData
                {
                    shadow = new UiShadowDefinition { color = Color.black, spread = 8f, softness = 4f }
                };
                shape.Apply(style, null);
                UiShadow shadow = shape.Shadow;
                Assert.NotNull(shadow);
                Assert.False(shadow.raycastTarget);
                Assert.True(shadow.GetComponent<LayoutElement>().ignoreLayout);
                AddLayoutChild(root.transform, 40f, 20f);
                LayoutRebuilder.ForceRebuildLayoutImmediate(root.GetComponent<RectTransform>());
                Assert.AreEqual(40f, layout.preferredWidth, 0.001f);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
            }
        }

        private static LayoutElement AddLayoutChild(Transform parent, float width, float height)
        {
            GameObject child = new GameObject("Child", typeof(RectTransform), typeof(LayoutElement));
            child.transform.SetParent(parent, false);
            LayoutElement element = child.GetComponent<LayoutElement>();
            element.preferredWidth = width;
            element.preferredHeight = height;
            element.flexibleWidth = 1f;
            return element;
        }
    }
}
