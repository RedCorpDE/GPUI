using NUnit.Framework;
using RedCorp.GPUI.Runtime;
using UnityEngine;

namespace RedCorp.GPUI.Tests.Player
{
    public sealed class GPUIControlIntegrityPlayerTests
    {
        [Test]
        public void AutoLayout_NonFiniteGapNeverReachesNativeLayout()
        {
            GameObject root = new GameObject("Layout", typeof(RectTransform), typeof(UiAutoLayout));
            try
            {
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                layout.LocalStyle.gap = UiFloatReference.Literal(float.NaN);
                layout.RefreshStyle();
                Assert.AreEqual(0f, layout.Gap);
                layout.LocalStyle.gap = UiFloatReference.Literal(float.PositiveInfinity);
                layout.RefreshStyle();
                Assert.AreEqual(0f, layout.Gap);
                layout.LocalStyle.gap = UiFloatReference.Literal(12f);
                layout.RefreshStyle();
                Assert.AreEqual(12f, layout.Gap);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
            }
        }

        [Test]
        public void ProgressBar_NonFiniteInputNeverCorruptsNativeAnchors()
        {
            GameObject root = new GameObject("Progress", typeof(RectTransform), typeof(UiProgressBar));
            try
            {
                UiProgressBar progress = root.GetComponent<UiProgressBar>();
                GameObject fillObject = new GameObject("Fill", typeof(RectTransform));
                fillObject.transform.SetParent(root.transform, false);
                RectTransform fill = fillObject.GetComponent<RectTransform>();
                progress.SetFillRect(fill);
                progress.SetValue(0.4f);
                progress.SetValue(float.NaN);
                Assert.AreEqual(0.4f, progress.Value, 0.001f);
                Assert.AreEqual(0.4f, fill.anchorMax.x, 0.001f);
                progress.SetValue(float.PositiveInfinity);
                Assert.AreEqual(1f, progress.Value);
                Assert.AreEqual(Vector2.one, fill.anchorMax);
                progress.SetValue(float.NegativeInfinity);
                Assert.AreEqual(0f, progress.Value);
                Assert.AreEqual(Vector2.up, fill.anchorMax);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
            }
        }
    }
}
