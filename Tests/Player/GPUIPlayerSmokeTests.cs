using System.Collections;
using NUnit.Framework;
using RedCorp.GPUI.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.UI;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace RedCorp.GPUI.Tests.Player
{
    // A real PlayMode/player test assembly: no UnityEditor or EnterPlayMode command.
    public sealed class GPUIPlayerSmokeTests
    {
        [UnityTest]
        public IEnumerator InputSystemModule_DeliversNativeNavigationAndSubmit()
        {
            EventSystem previous = EventSystem.current;
            GameObject eventRoot = new GameObject("GPUI Input System Events");
            eventRoot.SetActive(false);
            GameObject root = new GameObject("GPUI Input System Test", typeof(RectTransform), typeof(Canvas));
            InputActionAsset actions = ScriptableObject.CreateInstance<InputActionAsset>();
            InputActionReference navigateReference = null;
            InputActionReference submitReference = null;
            Keyboard keyboard = null;
            InputSettings settings = InputSystem.settings;
            InputSettings.BackgroundBehavior previousBackgroundBehavior = settings.backgroundBehavior;
            InputSettings.UpdateMode previousUpdateMode = settings.updateMode;
#if UNITY_EDITOR
            InputSettings.EditorInputBehaviorInPlayMode previousEditorInputBehavior = settings.editorInputBehaviorInPlayMode;
#endif
            try
            {
                // Input System 1.20 routes keyboard events into Editor state
                // when the Game View lacks focus unless BOTH focus settings
                // allow player input. Native UI submit also samples the
                // dynamic update. Scope these settings to the test only.
                settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
                settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
                settings.updateMode = InputSettings.UpdateMode.ProcessEventsInDynamicUpdate;
                keyboard = InputSystem.AddDevice<Keyboard>();
                var map = new InputActionMap("UI");
                actions.AddActionMap(map);
                map.devices = new InputDevice[] { keyboard };
                InputAction navigate = map.AddAction("Navigate", InputActionType.PassThrough, expectedControlLayout: "Vector2");
                navigate.AddCompositeBinding("2DVector")
                    .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
                    .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
                InputAction submit = map.AddAction("Submit", InputActionType.Button, "<Keyboard>/enter");
                Vector2 deliveredMove = Vector2.zero;
                int deliveredSubmit = 0;
                navigate.performed += context => deliveredMove = context.ReadValue<Vector2>();
                submit.performed += _ => deliveredSubmit++;
                navigateReference = InputActionReference.Create(navigate);
                submitReference = InputActionReference.Create(submit);

                EventSystem events = eventRoot.AddComponent<EventSystem>();
                InputSystemUIInputModule module = eventRoot.AddComponent<InputSystemUIInputModule>();
                module.actionsAsset = actions;
                module.move = navigateReference;
                module.submit = submitReference;
                eventRoot.SetActive(true);
                EventSystem.current = events;

                var firstObject = new GameObject("First", typeof(RectTransform), typeof(UiButton));
                firstObject.transform.SetParent(root.transform, false);
                var secondObject = new GameObject("Second", typeof(RectTransform), typeof(UiButton));
                secondObject.transform.SetParent(root.transform, false);
                UiButton first = firstObject.GetComponent<UiButton>();
                UiButton second = secondObject.GetComponent<UiButton>();
                first.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnDown = second };
                second.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = first };
                int submitted = 0;
                second.onClick.AddListener(() => submitted++);
                events.SetSelectedGameObject(firstObject);
                yield return null;
                // The native EventSystem chooses its active module on an update.
                yield return null;
                Assert.AreSame(module, events.currentInputModule);
                Assert.IsTrue(navigate.enabled);
                Assert.IsTrue(submit.enabled);
                Assert.AreSame(navigate, module.move.action);
                Assert.AreSame(submit, module.submit.action);
                Assert.IsTrue(events.sendNavigationEvents);
                Assert.AreSame(firstObject, events.currentSelectedGameObject);

                // InputSystem.Update is explicitly supported in tests. Process the
                // actual native module synchronously to avoid frame-rate races.
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.DownArrow));
                InputSystem.Update();
                Assert.IsTrue(keyboard.downArrowKey.isPressed, "Synthetic keyboard state must reach the player update.");
                Assert.AreEqual(Vector2.down, deliveredMove, "The private native navigation action must receive the keyboard event.");
                module.Process();
                Assert.AreSame(secondObject, events.currentSelectedGameObject, "Input System navigation should reach the native GPUI selectable.");

                InputSystem.QueueStateEvent(keyboard, new KeyboardState());
                InputSystem.Update();
                Assert.IsFalse(keyboard.downArrowKey.isPressed);
                Assert.AreEqual(Vector2.zero, deliveredMove);
                module.Process();
                InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Enter));
                InputSystem.Update();
                Assert.IsTrue(keyboard.enterKey.isPressed);
                Assert.AreEqual(1, deliveredSubmit, "The private native submit action must receive the keyboard event exactly once.");
                module.Process();
                Assert.AreEqual(1, submitted, "Input System submit should invoke the native GPUI button exactly once.");
            }
            finally
            {
                eventRoot.SetActive(false);
                root.SetActive(false);
                if (previous != null)
                    EventSystem.current = previous;
                if (keyboard != null && keyboard.added)
                    InputSystem.RemoveDevice(keyboard);
                settings.updateMode = previousUpdateMode;
#if UNITY_EDITOR
                settings.editorInputBehaviorInPlayMode = previousEditorInputBehavior;
#endif
                settings.backgroundBehavior = previousBackgroundBehavior;
                if (navigateReference != null)
                    Object.Destroy(navigateReference);
                if (submitReference != null)
                    Object.Destroy(submitReference);
                Object.Destroy(actions);
                Object.Destroy(eventRoot);
                Object.Destroy(root);
            }
        }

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
        public IEnumerator TweenRunner_LatestRequestWinsInPlayMode()
        {
            GameObject root = new GameObject("Tween", typeof(RectTransform), typeof(CanvasGroup));
            CanvasGroup group = root.GetComponent<CanvasGroup>();
            RectTransform rect = root.GetComponent<RectTransform>();
            try
            {
                group.alpha = 1f;
                UiTweenRunner.PlayAlpha(group, 0f, 5f, null);
                UiTweenRunner.PlayAlpha(group, 0.75f, 0.01f, null);
                UiTweenRunner.PlayScale(rect, Vector3.one * 2f, 0.01f, null);
                UiTweenRunner runner = root.GetComponent<UiTweenRunner>();
                Assert.NotNull(runner);
                Assert.True(runner.enabled);
                // Wait for actual player Updates and the latest track's
                // completion, not a wall-clock sleep across EnterPlayMode.
                double deadline = Time.realtimeSinceStartupAsDouble + 2.0;
                while (runner.enabled && Time.realtimeSinceStartupAsDouble < deadline)
                    yield return null;
                Assert.False(runner.enabled, "The latest tracks must complete before the superseded five-second track.");
                Assert.AreEqual(0.75f, group.alpha, 0.001f);
                Assert.AreEqual(Vector3.one * 2f, rect.localScale);
                Assert.AreEqual(1, root.GetComponents<UiTweenRunner>().Length);

                UiTweenRunner.PlayAlpha(group, 0f, 5f, null);
                root.SetActive(false);
                root.SetActive(true);
                Assert.AreEqual(0f, group.alpha, 0.001f);
                UiTweenRunner.PlayAlpha(group, 1f, 0f, null);
                yield return null;
                Assert.AreEqual(1f, group.alpha, 0.001f);
                Assert.False(runner.enabled);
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
        public void NativeSelectable_RefreshUsesCurrentFocusPressAndAncestorInteraction()
        {
            EventSystem events = EventSystem.current;
            GameObject temporaryEvents = null;
            if (events == null)
            {
                temporaryEvents = new GameObject("Native state events", typeof(EventSystem));
                events = temporaryEvents.GetComponent<EventSystem>();
            }
            GameObject previousSelection = events.currentSelectedGameObject;
            GameObject root = new GameObject("Native state host", typeof(RectTransform), typeof(CanvasGroup));
            CanvasGroup ancestor = root.GetComponent<CanvasGroup>();
            try
            {
                var buttonObject = new GameObject("Button", typeof(RectTransform));
                buttonObject.SetActive(false);
                buttonObject.transform.SetParent(root.transform, false);
                Vector3 authoredButtonScale = new Vector3(2f, 1.5f, 1f);
                buttonObject.transform.localScale = authoredButtonScale;
                UiButton button = buttonObject.AddComponent<UiButton>();
                button.LocalStyle.transitionDuration = 0f;
                button.LocalStyle.normal.scale = 1f;
                button.LocalStyle.selected.scale = 1.2f;
                button.LocalStyle.pressed.scale = 0.8f;
                button.LocalStyle.disabled.scale = 0.6f;
                buttonObject.SetActive(true);

                events.SetSelectedGameObject(buttonObject);
                button.RefreshStyle();
                Assert.AreEqual(authoredButtonScale * 1.2f, button.transform.localScale);

                var pointer = new PointerEventData(events) { button = PointerEventData.InputButton.Left };
                button.OnPointerDown(pointer);
                button.RefreshStyle();
                Assert.AreEqual(authoredButtonScale * 0.8f, button.transform.localScale);
                ancestor.interactable = false;
                Assert.IsFalse(button.IsInteractable());
                button.RefreshStyle();
                Assert.AreEqual(authoredButtonScale * 0.6f, button.transform.localScale);
                button.OnPointerUp(pointer);
                ancestor.interactable = true;
                button.RefreshStyle();
                Assert.AreSame(buttonObject, events.currentSelectedGameObject);
                Assert.AreEqual(authoredButtonScale * 1.2f, button.transform.localScale);
                events.SetSelectedGameObject(null);
                button.RefreshStyle();
                Assert.AreEqual(authoredButtonScale, button.transform.localScale);

                // Component disable retains native instant-clear behavior;
                // enabling an authored non-interactable control uses Disabled.
                button.enabled = false;
                button.interactable = false;
                button.RefreshStyle();
                Assert.AreEqual(authoredButtonScale, button.transform.localScale);
                button.enabled = true;
                button.RefreshStyle();
                Assert.AreEqual(authoredButtonScale * 0.6f, button.transform.localScale);

                GameObject sliderObject = new GameObject("Slider", typeof(RectTransform));
                sliderObject.SetActive(false);
                sliderObject.transform.SetParent(root.transform, false);
                UiSlider slider = sliderObject.AddComponent<UiSlider>();
                GameObject handleObject = new GameObject("Handle", typeof(RectTransform));
                handleObject.transform.SetParent(sliderObject.transform, false);
                RectTransform handle = handleObject.GetComponent<RectTransform>();
                Vector3 authoredHandleScale = new Vector3(1.5f, 2f, 1f);
                handle.localScale = authoredHandleScale;
                slider.handleRect = handle;
                slider.LocalStyle.transitionDuration = 0f;
                slider.LocalStyle.handlePressedScale = 0.5f;
                sliderObject.SetActive(true);
                slider.OnPointerDown(pointer);
                slider.RefreshStyle();
                Assert.AreEqual(authoredHandleScale * 0.5f, handle.localScale);
                ancestor.interactable = false;
                Assert.IsFalse(slider.IsInteractable());
                slider.RefreshStyle();
                Assert.AreEqual(authoredHandleScale, handle.localScale);
                ancestor.interactable = true;
                slider.OnPointerUp(pointer);
                slider.RefreshStyle();
                Assert.AreEqual(authoredHandleScale, handle.localScale);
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
        public void Visibility_RefreshAndReenablePreserveNewAuthoredVisibleFlags()
        {
            GameObject root = new GameObject("Visibility ownership", typeof(RectTransform), typeof(CanvasGroup), typeof(LayoutElement));
            try
            {
                CanvasGroup group = root.GetComponent<CanvasGroup>();
                LayoutElement layout = root.GetComponent<LayoutElement>();
                UiVisibilityController visibility = root.AddComponent<UiVisibilityController>();
                Assert.True(group.interactable);
                Assert.True(group.blocksRaycasts);
                Assert.False(layout.ignoreLayout);

                // A host can legitimately author new visible-state flags
                // while the visibility controller itself is disabled.
                visibility.enabled = false;
                group.interactable = false;
                group.blocksRaycasts = false;
                layout.ignoreLayout = true;
                visibility.enabled = true;
                Assert.False(group.interactable);
                Assert.False(group.blocksRaycasts);
                Assert.True(layout.ignoreLayout);
                visibility.Hide();
                visibility.Show();
                Assert.False(group.interactable);
                Assert.False(group.blocksRaycasts);
                Assert.True(layout.ignoreLayout);

                // Explicit refresh while visible must likewise adopt current
                // host values rather than restoring an earlier snapshot.
                group.interactable = true;
                group.blocksRaycasts = true;
                layout.ignoreLayout = false;
                visibility.ApplyInstant();
                Assert.True(group.interactable);
                Assert.True(group.blocksRaycasts);
                Assert.False(layout.ignoreLayout);

                // Re-enabling while hidden must not capture the controller's
                // own false/false/ignored override as authored visible state.
                visibility.Hide();
                visibility.enabled = false;
                visibility.enabled = true;
                Assert.True(visibility.Hidden);
                Assert.False(group.interactable);
                Assert.False(group.blocksRaycasts);
                Assert.True(layout.ignoreLayout);
                visibility.Show();
                Assert.True(group.interactable);
                Assert.True(group.blocksRaycasts);
                Assert.False(layout.ignoreLayout);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
            }
        }

        [UnityTest]
        public IEnumerator Visibility_ReentrantCanvasGroupCallbacksKeepLatestStateAndFocus()
        {
            EventSystem events = EventSystem.current;
            GameObject temporaryEvents = null;
            if (events == null)
            {
                temporaryEvents = new GameObject("Visibility callback events", typeof(EventSystem));
                events = temporaryEvents.GetComponent<EventSystem>();
            }
            GameObject previousSelection = events.currentSelectedGameObject;
            GameObject root = new GameObject("Visibility callback host", typeof(RectTransform), typeof(CanvasGroup), typeof(LayoutElement));
            GameObject item = new GameObject("Selected child", typeof(RectTransform), typeof(UiButton), typeof(GPUIReentrantLifecycleProbe));
            item.transform.SetParent(root.transform, false);
            GameObject outside = new GameObject("Outside fallback", typeof(RectTransform), typeof(UiButton));
            GPUIReentrantLifecycleProbe probe = item.GetComponent<GPUIReentrantLifecycleProbe>();
            try
            {
                CanvasGroup group = root.GetComponent<CanvasGroup>();
                LayoutElement layout = root.GetComponent<LayoutElement>();
                UiVisibilityController visibility = root.AddComponent<UiVisibilityController>();
                visibility.FocusOnHide = outside.GetComponent<UiButton>();
                events.SetSelectedGameObject(item);

                bool requestedShow = false;
                probe.GroupChanged = () =>
                {
                    if (requestedShow || group.interactable)
                        return;
                    requestedShow = true;
                    visibility.Show();
                };

                visibility.Hide();
                Assert.True(requestedShow, "The native CanvasGroup callback must exercise the hide boundary.");
                Assert.False(visibility.Hidden);
                Assert.True(group.interactable);
                Assert.True(group.blocksRaycasts);
                Assert.False(layout.ignoreLayout);
                Assert.AreSame(item, events.currentSelectedGameObject, "A superseded hide must not transfer focus.");
                yield return new WaitForSecondsRealtime(0.2f);
                Assert.AreEqual(1f, group.alpha, 0.001f);

                probe.GroupChanged = null;
                visibility.Hide();
                yield return new WaitForSecondsRealtime(0.2f);
                Assert.AreEqual(0f, group.alpha, 0.001f);
                Assert.AreSame(outside, events.currentSelectedGameObject);

                bool requestedHide = false;
                probe.GroupChanged = () =>
                {
                    if (requestedHide || !group.interactable)
                        return;
                    requestedHide = true;
                    visibility.Hide();
                };

                visibility.Show();
                Assert.True(requestedHide, "The native CanvasGroup callback must exercise the show boundary.");
                Assert.True(visibility.Hidden);
                Assert.False(group.interactable);
                Assert.False(group.blocksRaycasts);
                Assert.True(layout.ignoreLayout);
                Assert.AreSame(outside, events.currentSelectedGameObject);
                yield return new WaitForSecondsRealtime(0.2f);
                Assert.AreEqual(0f, group.alpha, 0.001f);
            }
            finally
            {
                probe.GroupChanged = null;
                events.SetSelectedGameObject(previousSelection);
                root.SetActive(false);
                outside.SetActive(false);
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
