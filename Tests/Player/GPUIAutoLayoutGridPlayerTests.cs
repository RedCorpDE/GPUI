using NUnit.Framework;
using RedCorp.GPUI.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Tests.Player
{
    public sealed class GPUIAutoLayoutGridPlayerTests
    {
        [TestCase(GridLayoutGroup.Corner.UpperLeft, GridLayoutGroup.Axis.Horizontal)]
        [TestCase(GridLayoutGroup.Corner.UpperRight, GridLayoutGroup.Axis.Horizontal)]
        [TestCase(GridLayoutGroup.Corner.LowerLeft, GridLayoutGroup.Axis.Vertical)]
        [TestCase(GridLayoutGroup.Corner.LowerRight, GridLayoutGroup.Axis.Vertical)]
        public void FixedGrid_MatchesNativeGridPlacementAndKeepsIgnoredChildrenOut(
            GridLayoutGroup.Corner corner, GridLayoutGroup.Axis axis)
        {
            GameObject root = new GameObject("GPUI grid", typeof(RectTransform), typeof(UiAutoLayout));
            GameObject nativeRoot = new GameObject("Native grid", typeof(RectTransform), typeof(GridLayoutGroup));
            try
            {
                RectTransform rect = root.GetComponent<RectTransform>();
                RectTransform nativeRect = nativeRoot.GetComponent<RectTransform>();
                rect.sizeDelta = nativeRect.sizeDelta = new Vector2(420f, 250f);
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                GridLayoutGroup native = nativeRoot.GetComponent<GridLayoutGroup>();
                layout.padding = new RectOffset(11, 13, 17, 19);
                native.padding = new RectOffset(11, 13, 17, 19);
                UiAutoLayoutStyleData style = layout.LocalStyle;
                style.direction = UiAutoLayoutDirection.Grid;
                style.childAlignment = native.childAlignment = TextAnchor.MiddleCenter;
                style.useSeparateGaps = true;
                style.horizontalGap = UiFloatReference.Literal(12f);
                style.verticalGap = UiFloatReference.Literal(7f);
                style.gridCellSize = native.cellSize = new Vector2(70f, 40f);
                native.spacing = new Vector2(12f, 7f);
                style.gridStartCorner = native.startCorner = corner;
                style.gridStartAxis = native.startAxis = axis;
                style.gridConstraint = native.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                style.gridConstraintCount = native.constraintCount = 3;
                layout.RefreshStyle();
                RectTransform[] children = new RectTransform[6];
                RectTransform[] nativeChildren = new RectTransform[6];
                for (int i = 0; i < children.Length; i++)
                {
                    children[i] = Child(rect, 11f, 13f);
                    nativeChildren[i] = Child(nativeRect, 11f, 13f);
                }
                RectTransform ignored = Child(rect, 999f, 999f);
                ignored.GetComponent<LayoutElement>().ignoreLayout = true;
                RectTransform inactive = Child(rect, 999f, 999f);
                inactive.gameObject.SetActive(false);

                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                LayoutRebuilder.ForceRebuildLayoutImmediate(nativeRect);
                Assert.AreEqual(3, layout.GridColumns);
                Assert.AreEqual(2, layout.GridRows);
                Assert.AreEqual(native.preferredWidth, layout.preferredWidth, 0.001f);
                Assert.AreEqual(native.preferredHeight, layout.preferredHeight, 0.001f);
                Assert.AreEqual(999f, ignored.rect.width, 0.001f);
                for (int i = 0; i < children.Length; i++)
                {
                    Assert.AreEqual(nativeChildren[i].rect.width, children[i].rect.width, 0.001f);
                    Assert.AreEqual(nativeChildren[i].rect.height, children[i].rect.height, 0.001f);
                    Assert.AreEqual(nativeChildren[i].anchoredPosition.x, children[i].anchoredPosition.x, 0.001f);
                    Assert.AreEqual(nativeChildren[i].anchoredPosition.y, children[i].anchoredPosition.y, 0.001f);
                }
            }
            finally
            {
                root.SetActive(false);
                nativeRoot.SetActive(false);
                Object.Destroy(root);
                Object.Destroy(nativeRoot);
            }
        }

        [Test]
        public void FlexibleGrid_ChangesTrackCountOnResizeAndCanSwitchBackToOriginalModes()
        {
            GameObject root = new GameObject("Responsive grid", typeof(RectTransform), typeof(UiAutoLayout));
            try
            {
                RectTransform rect = root.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(278f, 300f);
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                UiAutoLayoutStyleData style = layout.LocalStyle;
                style.direction = UiAutoLayoutDirection.Grid;
                style.gap = UiFloatReference.Literal(8f);
                style.gridCellSize = new Vector2(80f, 40f);
                style.gridFitWidth = true;
                layout.RefreshStyle();
                RectTransform[] children = new RectTransform[5];
                for (int i = 0; i < children.Length; i++)
                    children[i] = Child(rect, 20f, 25f);

                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(3, layout.GridColumns);
                Assert.AreEqual(2, layout.GridRows);
                Assert.AreEqual((278f - 16f) / 3f, children[0].rect.width, 0.001f);
                Assert.AreEqual(children[0].anchoredPosition.y, children[2].anchoredPosition.y, 0.001f);
                Assert.AreEqual(48f, children[0].anchoredPosition.y - children[3].anchoredPosition.y, 0.001f);

                rect.sizeDelta = new Vector2(185f, 300f);
                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(2, layout.GridColumns);
                Assert.AreEqual(3, layout.GridRows);
                Assert.AreEqual((185f - 8f) / 2f, children[0].rect.width, 0.001f);

                style.direction = UiAutoLayoutDirection.Vertical;
                layout.RefreshStyle();
                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(0, layout.GridColumns);
                Assert.AreEqual(125f + 32f, layout.preferredHeight, 0.001f);
                Assert.AreEqual(20f, children[0].rect.width, 0.001f);
                Assert.AreEqual(33f, children[0].anchoredPosition.y - children[1].anchoredPosition.y, 0.001f);
                Assert.True(style.gridFitWidth, "Changing direction must not erase the authored grid options.");
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
            }
        }

        [Test]
        public void FixedGrid_FitsBothAxesAndRespectsPaddingUncontrolledChildSizeAndFixedRows()
        {
            GameObject root = new GameObject("Fit grid", typeof(RectTransform), typeof(UiAutoLayout));
            try
            {
                RectTransform rect = root.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(300f, 200f);
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                layout.padding = new RectOffset(10, 10, 5, 5);
                UiAutoLayoutStyleData style = layout.LocalStyle;
                style.direction = UiAutoLayoutDirection.Grid;
                style.useSeparateGaps = true;
                style.horizontalGap = UiFloatReference.Literal(10f);
                style.verticalGap = UiFloatReference.Literal(6f);
                style.gridConstraint = GridLayoutGroup.Constraint.FixedColumnCount;
                style.gridConstraintCount = 2;
                style.gridCellSize = new Vector2(80f, 40f);
                style.gridFitWidth = true;
                style.gridFitHeight = true;
                layout.RefreshStyle();
                RectTransform[] children = new RectTransform[5];
                for (int i = 0; i < children.Length; i++)
                    children[i] = Child(rect, 20f, 25f);

                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(2, layout.GridColumns);
                Assert.AreEqual(3, layout.GridRows);
                Assert.AreEqual(135f, children[0].rect.width, 0.001f);
                Assert.AreEqual((190f - 12f) / 3f, children[0].rect.height, 0.001f);
                Assert.AreEqual(10f, children[0].anchoredPosition.x - children[0].rect.width * children[0].pivot.x, 0.001f);

                rect.sizeDelta = new Vector2(200f, 200f);
                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(85f, children[0].rect.width, 0.001f);

                layout.ControlChildWidth = false;
                children[0].sizeDelta = new Vector2(20f, children[0].sizeDelta.y);
                style.gridConstraint = GridLayoutGroup.Constraint.FixedRowCount;
                style.gridConstraintCount = 2;
                style.gridStartAxis = GridLayoutGroup.Axis.Vertical;
                layout.RefreshStyle();
                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(3, layout.GridColumns);
                Assert.AreEqual(2, layout.GridRows);
                Assert.AreEqual(20f, children[0].rect.width, 0.001f);
                Assert.AreEqual(children[0].anchoredPosition.y, children[2].anchoredPosition.y, 0.001f);
                Assert.Greater(children[2].anchoredPosition.x, children[0].anchoredPosition.x);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
            }
        }

        [Test]
        public void LinearLayout_ForceExpandReverseAndScaleRemainOptIn()
        {
            GameObject root = new GameObject("Combined line", typeof(RectTransform), typeof(UiAutoLayout));
            try
            {
                RectTransform rect = root.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(210f, 100f);
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                layout.LocalStyle.gap = UiFloatReference.Literal(10f);
                layout.RefreshStyle();
                RectTransform first = Child(rect, 40f, 20f);
                RectTransform second = Child(rect, 40f, 20f);
                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(90f, layout.preferredWidth, 0.001f);
                Assert.AreEqual(40f, first.rect.width, 0.001f);
                Assert.AreEqual(50f, second.anchoredPosition.x - first.anchoredPosition.x, 0.001f);

                layout.ChildForceExpandWidth = true;
                layout.ChildForceExpandHeight = true;
                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(100f, first.rect.width, 0.001f);
                Assert.AreEqual(100f, second.rect.width, 0.001f);
                Assert.AreEqual(100f, second.rect.height, 0.001f);

                layout.ChildForceExpandWidth = layout.ChildForceExpandHeight = false;
                layout.ChildScaleWidth = true;
                first.localScale = new Vector3(2f, 1f, 1f);
                layout.ReverseArrangement = true;
                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(130f, layout.preferredWidth, 0.001f);
                Assert.AreEqual(40f, first.rect.width, 0.001f);
                Assert.AreEqual(0, first.GetSiblingIndex());
                Assert.AreEqual(1, second.GetSiblingIndex());
                float firstLeft = first.anchoredPosition.x - first.rect.width * first.pivot.x * 2f;
                float secondRight = second.anchoredPosition.x + second.rect.width * (1f - second.pivot.x);
                Assert.AreEqual(10f, firstLeft - secondRight, 0.001f);

                // Reusing the same component in Vertical mode preserves its
                // original preferred sizes and opt-in reverse arrangement.
                layout.LocalStyle.direction = UiAutoLayoutDirection.Vertical;
                layout.RefreshStyle();
                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(50f, layout.preferredHeight, 0.001f);
                Assert.Greater(second.anchoredPosition.y, first.anchoredPosition.y);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
            }
        }

        [Test]
        public void VerticalFirstFlexibleGrid_RetainsPartitionAcrossParentDrivenHeightChange()
        {
            GameObject root = new GameObject("Parent", typeof(RectTransform), typeof(VerticalLayoutGroup));
            try
            {
                RectTransform parentRect = root.GetComponent<RectTransform>();
                parentRect.sizeDelta = new Vector2(400f, 60f);
                VerticalLayoutGroup parent = root.GetComponent<VerticalLayoutGroup>();
                parent.childControlWidth = false;
                parent.childControlHeight = true;
                parent.childForceExpandWidth = parent.childForceExpandHeight = false;

                RectTransform host = Child(parentRect, 300f, 150f);
                UiAutoLayout layout = host.gameObject.AddComponent<UiAutoLayout>();
                LayoutElement sizing = host.GetComponent<LayoutElement>();
                sizing.layoutPriority = 2;
                sizing.minHeight = sizing.preferredHeight = 60f;
                UiAutoLayoutStyleData style = layout.LocalStyle;
                style.direction = UiAutoLayoutDirection.Grid;
                style.gridStartAxis = GridLayoutGroup.Axis.Vertical;
                style.gridCellSize = new Vector2(40f, 40f);
                style.gap = UiFloatReference.Literal(8f);
                layout.RefreshStyle();
                RectTransform first = Child(host, 10f, 10f);
                RectTransform second = Child(host, 10f, 10f);
                RectTransform third = Child(host, 10f, 10f);

                LayoutRebuilder.ForceRebuildLayoutImmediate(parentRect);
                Assert.AreEqual(60f, host.rect.height, 0.001f);
                Assert.AreEqual(first.anchoredPosition.x, third.anchoredPosition.x, 0.001f);
                Assert.AreEqual(48f, first.anchoredPosition.y - second.anchoredPosition.y, 0.001f);

                LayoutRebuilder.ForceRebuildLayoutImmediate(parentRect);
                Assert.AreEqual(3, layout.GridColumns);
                Assert.AreEqual(1, layout.GridRows);
                Assert.AreEqual(136f, layout.preferredWidth, 0.001f);
                Assert.AreEqual(first.anchoredPosition.y, third.anchoredPosition.y, 0.001f);
                Assert.AreEqual(96f, third.anchoredPosition.x - first.anchoredPosition.x, 0.001f);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
            }
        }

        [Test]
        public void WrappedLayout_SeparateAxisGapsKeepOriginalExactBoundaryBehavior()
        {
            GameObject root = new GameObject("Wrap spacing", typeof(RectTransform), typeof(UiAutoLayout));
            try
            {
                RectTransform rect = root.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(110f, 130f);
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                layout.LocalStyle.direction = UiAutoLayoutDirection.HorizontalWrap;
                layout.LocalStyle.useSeparateGaps = true;
                layout.LocalStyle.horizontalGap = UiFloatReference.Literal(10f);
                layout.LocalStyle.verticalGap = UiFloatReference.Literal(15f);
                layout.RefreshStyle();
                RectTransform first = Child(rect, 50f, 20f);
                RectTransform second = Child(rect, 50f, 20f);
                RectTransform third = Child(rect, 50f, 20f);
                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(55f, layout.preferredHeight, 0.001f);
                Assert.AreEqual(first.anchoredPosition.y, second.anchoredPosition.y, 0.001f);
                Assert.AreEqual(60f, second.anchoredPosition.x - first.anchoredPosition.x, 0.001f);
                Assert.AreEqual(35f, first.anchoredPosition.y - third.anchoredPosition.y, 0.001f);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
            }
        }

        [Test]
        public void ForceExpandUncontrolledWidth_ExpandsSlotsWithoutResizingChildren()
        {
            GameObject root = new GameObject("Uncontrolled slots", typeof(RectTransform), typeof(UiAutoLayout));
            try
            {
                RectTransform rect = root.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(200f, 100f);
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                layout.LocalStyle.gap = UiFloatReference.Literal(0f);
                layout.LocalStyle.childAlignment = TextAnchor.MiddleCenter;
                layout.RefreshStyle();
                layout.ControlChildWidth = false;
                layout.ChildForceExpandWidth = true;
                RectTransform first = Child(rect, 30f, 20f);
                RectTransform second = Child(rect, 50f, 20f);
                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(30f, first.rect.width, 0.001f);
                Assert.AreEqual(50f, second.rect.width, 0.001f);
                Assert.AreEqual(45f, first.anchoredPosition.x, 0.001f);
                Assert.AreEqual(145f, second.anchoredPosition.x, 0.001f);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
            }
        }

        [Test]
        public void FixedGrid_ContentSizeFitterUsesNativePreferredMetrics()
        {
            GameObject root = new GameObject("Fitted grid", typeof(RectTransform), typeof(UiAutoLayout), typeof(ContentSizeFitter));
            try
            {
                RectTransform rect = root.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(500f, 500f);
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                layout.padding = new RectOffset(5, 5, 5, 5);
                layout.LocalStyle.direction = UiAutoLayoutDirection.Grid;
                layout.LocalStyle.gap = UiFloatReference.Literal(8f);
                layout.LocalStyle.gridCellSize = new Vector2(80f, 40f);
                layout.LocalStyle.gridConstraint = GridLayoutGroup.Constraint.FixedColumnCount;
                layout.LocalStyle.gridConstraintCount = 2;
                layout.RefreshStyle();
                for (int i = 0; i < 3; i++)
                    Child(rect, 5f, 10f);
                ContentSizeFitter fitter = root.GetComponent<ContentSizeFitter>();
                fitter.horizontalFit = fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(178f, rect.rect.width, 0.001f);
                Assert.AreEqual(98f, rect.rect.height, 0.001f);
            }
            finally
            {
                root.SetActive(false);
                Object.Destroy(root);
            }
        }

        private static RectTransform Child(Transform parent, float width, float height)
        {
            GameObject child = new GameObject("Child", typeof(RectTransform), typeof(LayoutElement));
            child.transform.SetParent(parent, false);
            RectTransform rect = child.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(width, height);
            LayoutElement element = child.GetComponent<LayoutElement>();
            element.minWidth = element.preferredWidth = width;
            element.minHeight = element.preferredHeight = height;
            element.flexibleWidth = element.flexibleHeight = 0f;
            return rect;
        }
    }
}
