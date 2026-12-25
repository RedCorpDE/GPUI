using NUnit.Framework;
using RedCorp.GPUI.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Tests.Player
{
    public sealed class GPUILayoutReflowPlayerTests
    {
        [Test]
        public void FlexibleOnlyProvider_GrowsAndShrinksInsteadOfLatchingOldSize()
        {
            GameObject root = new GameObject("Flexible Layout", typeof(RectTransform), typeof(UiAutoLayout));
            try
            {
                RectTransform rect = root.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(200f, 100f);
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                layout.LocalStyle.gap = UiFloatReference.Literal(0f);
                layout.RefreshStyle();
                RectTransform child = Child(root.transform, 40f, 20f);
                LayoutElement element = child.gameObject.AddComponent<LayoutElement>();
                element.flexibleWidth = element.flexibleHeight = 1f;

                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(0f, layout.minWidth, 0.001f);
                Assert.AreEqual(0f, layout.preferredWidth, 0.001f);
                Assert.AreEqual(200f, child.rect.width, 0.001f);
                Assert.AreEqual(100f, child.rect.height, 0.001f);

                rect.sizeDelta = new Vector2(80f, 50f);
                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(0f, layout.minHeight, 0.001f);
                Assert.AreEqual(0f, layout.preferredHeight, 0.001f);
                Assert.AreEqual(80f, child.rect.width, 0.001f);
                Assert.AreEqual(50f, child.rect.height, 0.001f);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
            }
        }

        [Test]
        public void InvalidHighPriorityMetrics_CannotMaskValidLowerPriorityLayout()
        {
            GameObject root = new GameObject("Layout", typeof(RectTransform), typeof(UiAutoLayout));
            try
            {
                RectTransform rect = root.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(200f, 100f);
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                layout.RefreshStyle();
                RectTransform child = Child(root.transform, 100f, 20f);
                LayoutElement valid = child.gameObject.AddComponent<LayoutElement>();
                valid.minWidth = 10f;
                valid.preferredWidth = 40f;
                valid.preferredHeight = 20f;
                valid.flexibleWidth = 0f;
                valid.layoutPriority = 1;
                LayoutElement malformed = child.gameObject.AddComponent<LayoutElement>();
                malformed.minWidth = float.NaN;
                malformed.preferredWidth = float.PositiveInfinity;
                malformed.flexibleWidth = float.NaN;
                malformed.layoutPriority = 2;

                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(10f, layout.minWidth, 0.001f);
                Assert.AreEqual(40f, layout.preferredWidth, 0.001f);
                Assert.AreEqual(0f, layout.flexibleWidth, 0.001f);
                Assert.AreEqual(40f, child.rect.width, 0.001f);
                Assert.AreEqual(20f, child.rect.height, 0.001f);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
            }
        }

#if UNITY_6000_6_OR_NEWER
        [Test]
        public void CappedHugeFlexWeight_DoesNotLoseRemainingSmallWeight()
        {
            GameObject root = new GameObject("Capped Layout", typeof(RectTransform), typeof(UiAutoLayout));
            try
            {
                RectTransform rect = root.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(200f, 100f);
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                layout.LocalStyle.gap = UiFloatReference.Literal(0f);
                layout.RefreshStyle();
                RectTransform first = Child(root.transform, 10f, 20f);
                RectTransform second = Child(root.transform, 10f, 20f);
                LayoutElement dominant = first.gameObject.AddComponent<LayoutElement>();
                dominant.minWidth = dominant.preferredWidth = 10f;
                dominant.preferredHeight = 20f;
                dominant.flexibleWidth = float.MaxValue;
                dominant.maxWidth = 20f;
                LayoutElement modest = second.gameObject.AddComponent<LayoutElement>();
                modest.minWidth = modest.preferredWidth = 10f;
                modest.preferredHeight = 20f;
                modest.flexibleWidth = 1f;

                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(20f, first.rect.width, 0.001f);
                Assert.AreEqual(180f, second.rect.width, 0.001f);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
            }
        }
#endif

        [Test]
        public void VerticalWrap_ParentHeightChangeRetainsMatchingPartitionUntilNativeReflow()
        {
            GameObject root = new GameObject("Parent Layout", typeof(RectTransform), typeof(VerticalLayoutGroup));
            try
            {
                RectTransform parentRect = root.GetComponent<RectTransform>();
                parentRect.sizeDelta = new Vector2(200f, 60f);
                VerticalLayoutGroup parent = root.GetComponent<VerticalLayoutGroup>();
                parent.childControlWidth = false;
                parent.childControlHeight = true;
                parent.childForceExpandWidth = false;
                parent.childForceExpandHeight = false;

                RectTransform columnHost = Child(root.transform, 120f, 100f);
                UiAutoLayout layout = columnHost.gameObject.AddComponent<UiAutoLayout>();
                layout.LocalStyle.direction = UiAutoLayoutDirection.VerticalWrap;
                layout.LocalStyle.gap = UiFloatReference.Literal(8f);
                layout.LocalStyle.childAlignment = TextAnchor.UpperLeft;
                layout.RefreshStyle();
                LayoutElement parentSizing = columnHost.gameObject.AddComponent<LayoutElement>();
                parentSizing.layoutPriority = 2;
                parentSizing.minHeight = parentSizing.preferredHeight = 60f;

                RectTransform first = Child(columnHost, 20f, 40f);
                RectTransform second = Child(columnHost, 20f, 40f);
                foreach (RectTransform item in new[] { first, second })
                {
                    LayoutElement sizing = item.gameObject.AddComponent<LayoutElement>();
                    sizing.minHeight = sizing.preferredHeight = 40f;
                    sizing.minWidth = sizing.preferredWidth = 20f;
                }

                // During the horizontal pass the host still has 100px height;
                // the native parent drives it to 60px in the vertical pass.
                // Keep the old one-column positions consistent in that pass,
                // rather than placing both children at the same X and Y.
                LayoutRebuilder.ForceRebuildLayoutImmediate(parentRect);
                Assert.AreEqual(60f, columnHost.rect.height, 0.001f);
                Assert.AreEqual(first.anchoredPosition.x, second.anchoredPosition.x, 0.001f);
                Assert.AreEqual(48f, first.anchoredPosition.y - second.anchoredPosition.y, 0.001f);

                // Reflow with the parent-driven height already known. Both
                // columns now agree on X and Y without writing X in the Y pass.
                LayoutRebuilder.ForceRebuildLayoutImmediate(parentRect);
                Assert.AreEqual(48f, layout.preferredWidth, 0.001f);
                Assert.AreEqual(28f, second.anchoredPosition.x - first.anchoredPosition.x, 0.001f);
                Assert.AreEqual(first.anchoredPosition.y, second.anchoredPosition.y, 0.001f);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
            }
        }

        private static RectTransform Child(Transform parent, float width, float height)
        {
            GameObject child = new GameObject("Child", typeof(RectTransform));
            child.transform.SetParent(parent, false);
            RectTransform rect = child.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(width, height);
            return rect;
        }
    }
}
