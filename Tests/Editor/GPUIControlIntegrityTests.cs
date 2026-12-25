using System.Collections;
using NUnit.Framework;
using RedCorp.GPUI.Editor;
using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace RedCorp.GPUI.Tests.Editor
{
    public sealed class GPUIControlIntegrityTests
    {
        [UnityTearDown]
        public IEnumerator CleanupPlayModeFixture()
        {
            if (string.IsNullOrEmpty(SessionState.GetString("RedCorp.GPUI.Tests.NativeSilentToggleChangesKeepExactlyOneCheckmarkAlphaOwner", string.Empty)))
                yield break;
            if (EditorApplication.isPlaying)
                yield return new ExitPlayMode();
            GPUIPlayModeTestAssets.Cleanup("RedCorp.GPUI.Tests.NativeSilentToggleChangesKeepExactlyOneCheckmarkAlphaOwner");
        }

        [UnityTest]
        public IEnumerator NativeSilentToggleChangesKeepExactlyOneCheckmarkAlphaOwner()
        {
            string folder = GPUIPlayModeTestAssets.Begin("RedCorp.GPUI.Tests.NativeSilentToggleChangesKeepExactlyOneCheckmarkAlphaOwner", "GPUIControlIntegrityToggleTest");
            GPUIPrefabTemplateUtility.CreateTemplatePrefabs(folder);
            AssetDatabase.SaveAssets();
            yield return new EnterPlayMode();
            folder = GPUIPlayModeTestAssets.Resume("RedCorp.GPUI.Tests.NativeSilentToggleChangesKeepExactlyOneCheckmarkAlphaOwner");

            VerifyNativeToggle(folder);
            yield return new ExitPlayMode();
            GPUIPlayModeTestAssets.Cleanup("RedCorp.GPUI.Tests.NativeSilentToggleChangesKeepExactlyOneCheckmarkAlphaOwner");
        }

        private static void VerifyNativeToggle(string folder)
        {
            GameObject canvas = new GameObject("Toggle Test Canvas", typeof(Canvas), typeof(GraphicRaycaster), typeof(ToggleGroup), typeof(CanvasGroup));
            try
            {
                canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
                ToggleGroup group = canvas.GetComponent<ToggleGroup>();
                group.allowSwitchOff = true;
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{folder}/Toggle.prefab");
                Assert.NotNull(prefab);
                UiToggle first = Object.Instantiate(prefab, canvas.transform).GetComponent<UiToggle>();
                UiToggle second = Object.Instantiate(prefab, canvas.transform).GetComponent<UiToggle>();
                ConfigureToggle(first, group);
                ConfigureToggle(second, group);
                int callbacks = 0;
                first.onValueChanged.AddListener(_ => callbacks++);
                second.onValueChanged.AddListener(_ => callbacks++);

                // Call through the actual native base API, not a hidden wrapper.
                Toggle nativeFirst = first;
                Toggle nativeSecond = second;
                nativeFirst.SetIsOnWithoutNotify(true);
                AssertVisual(first, true, 0.75f);
                nativeSecond.SetIsOnWithoutNotify(true);
                AssertVisual(first, false, 0.25f);
                AssertVisual(second, true, 0.75f);
                nativeSecond.SetIsOnWithoutNotify(false);
                AssertVisual(second, false, 0.25f);
                first.enabled = false;
                nativeFirst.SetIsOnWithoutNotify(true);
                AssertVisual(first, true, 0.75f);
                first.enabled = true;
                nativeFirst.SetIsOnWithoutNotify(false);
                AssertVisual(first, false, 0.25f);
                Assert.AreEqual(0, callbacks);

                // The native animation callback checks the prior renderer alpha.
                // With GPUI's unified alpha owner, an unchanged off value must
                // not look like a new animation-driven off transition.
                var animationCallback = typeof(UiToggle).GetMethod("OnDidApplyAnimationProperties",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                Assert.NotNull(animationCallback);
                animationCallback.Invoke(first, null);
                AssertVisual(first, false, 0.25f);
                Assert.AreEqual(0, callbacks);

                // The native ancestor CanvasGroup is the authority for disabled
                // state. A silent native value change must apply the themed alpha
                // immediately while disabled, even with a fading toggle style.
                CanvasGroup ancestor = canvas.GetComponent<CanvasGroup>();
                first.toggleTransition = Toggle.ToggleTransition.Fade;
                first.LocalStyle.transitionDuration = 0.2f;
                ancestor.interactable = false;
                Assert.IsFalse(first.IsInteractable());
                nativeFirst.SetIsOnWithoutNotify(true);
                AssertVisual(first, true, 0.75f);
                ancestor.interactable = true;
                first.toggleTransition = Toggle.ToggleTransition.None;
                nativeFirst.SetIsOnWithoutNotify(false);
                first.RefreshStyle();
                AssertVisual(first, false, 0.25f);
                Assert.AreEqual(0, callbacks);

                // An ordinary native graphic with no configured GPUI checkmark
                // keeps Unity's normal effect, rather than a second alpha owner.
                GameObject rawRoot = new GameObject("Native Graphic Toggle", typeof(RectTransform), typeof(UiToggle));
                rawRoot.transform.SetParent(canvas.transform, false);
                GameObject rawGraphic = new GameObject("Raw Graphic", typeof(RectTransform), typeof(Image));
                rawGraphic.transform.SetParent(rawRoot.transform, false);
                UiToggle raw = rawRoot.GetComponent<UiToggle>();
                raw.graphic = rawGraphic.GetComponent<Image>();
                raw.toggleTransition = Toggle.ToggleTransition.None;
                raw.SetIsOnWithoutNotify(true);
                raw.SetIsOnWithoutNotify(false);
                Assert.AreEqual(0f, raw.graphic.canvasRenderer.GetColor().a, 0.001f);
                raw.SetIsOnWithoutNotify(true);
                Assert.AreEqual(1f, raw.graphic.canvasRenderer.GetColor().a, 0.001f);
                Assert.IsNull(rawGraphic.GetComponent<CanvasGroup>());
            }
            finally
            {
                canvas.SetActive(false);
                Object.Destroy(canvas);
            }
        }

        [Test]
        public void InputCaretAndLabelOnlyProgressRespectConfiguredState()
        {
            string folder = AssetDatabase.GenerateUniqueAssetPath("Assets/GPUIControlIntegrityStyleTest");
            GameObject inputInstance = null;
            GameObject progressInstance = null;
            try
            {
                GPUIPrefabTemplateUtility.CreateTemplatePrefabs(folder);
                inputInstance = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>($"{folder}/Input Field.prefab"));
                UiInputField input = inputInstance.GetComponent<UiInputField>();
                input.LocalStyle.text.color = UiColorReference.Literal(Color.cyan);
                input.LocalStyle.caretColor = UiColorReference.Literal(Color.magenta);
                input.LocalStyle.selectionColor = UiColorReference.Literal(Color.yellow);
                input.RefreshThemeScope();
                input.RefreshStyle();
                Assert.True(input.customCaretColor);
                Assert.AreEqual(Color.magenta, input.caretColor);
                Assert.AreEqual(Color.yellow, input.selectionColor);
                Assert.AreEqual(Color.cyan, input.textComponent.color);

                progressInstance = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>($"{folder}/Progress Bar.prefab"));
                UiProgressBar progress = progressInstance.GetComponent<UiProgressBar>();
                // A custom surface may use the percentage label without a
                // fill graphic. The value display must remain independent.
                SerializedObject serialized = new SerializedObject(progress);
                serialized.FindProperty("fill").objectReferenceValue = null;
                serialized.FindProperty("fillRect").objectReferenceValue = null;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                UiText label = progressInstance.GetComponentInChildren<UiText>(true);
                progress.SetValue(0.42f);
                Assert.IsNull(progress.FillRect);
                Assert.AreEqual("42%", label.text);
                progress.SetValue(float.NaN);
                Assert.AreEqual(0.42f, progress.Value, 0.001f);
                Assert.AreEqual("42%", label.text);
            }
            finally
            {
                if (inputInstance != null)
                    Object.DestroyImmediate(inputInstance);
                if (progressInstance != null)
                    Object.DestroyImmediate(progressInstance);
                AssetDatabase.DeleteAsset(folder);
            }
        }

        private static void ConfigureToggle(UiToggle toggle, ToggleGroup group)
        {
            toggle.toggleTransition = Toggle.ToggleTransition.None;
            toggle.LocalStyle.onAlpha = 0.75f;
            toggle.LocalStyle.offAlpha = 0.25f;
            toggle.group = group;
            toggle.RefreshThemeScope();
            toggle.RefreshStyle();
            toggle.SetIsOnWithoutNotify(false);
        }

        private static void AssertVisual(UiToggle toggle, bool expected, float alpha)
        {
            Assert.AreEqual(expected, toggle.isOn);
            Assert.IsInstanceOf<UiImage>(toggle.graphic);
            Assert.AreEqual(1f, toggle.graphic.canvasRenderer.GetColor().a, 0.001f);
            CanvasGroup group = toggle.graphic.GetComponent<CanvasGroup>();
            Assert.NotNull(group);
            Assert.AreEqual(alpha, group.alpha, 0.001f);
        }
    }
}
