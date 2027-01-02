using NUnit.Framework;
using RedCorp.GPUI.Runtime;
using RedCorp.GPUI.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Tests.Editor
{
    public sealed class GPUILayoutEditorTests
    {
        [Test]
        public void UncontrolledStretchedChildren_MeasureNativeRetainedSizeDelta()
        {
            GameObject root = new GameObject("Uncontrolled Layout", typeof(RectTransform), typeof(UiAutoLayout));
            try
            {
                RectTransform rect = root.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(300f, 160f);
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                layout.LocalStyle.gap = UiFloatReference.Literal(10f);
                layout.LocalStyle.childAlignment = TextAnchor.UpperLeft;
                layout.RefreshStyle();

                SerializedObject serialized = new SerializedObject(layout);
                serialized.FindProperty("controlChildWidth").boolValue = false;
                serialized.FindProperty("controlChildHeight").boolValue = false;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                RectTransform first = StretchedChild(root.transform, 50f, 20f);
                RectTransform second = StretchedChild(root.transform, 70f, 30f);

                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(130f, layout.minWidth, 0.001f);
                Assert.AreEqual(130f, layout.preferredWidth, 0.001f);
                Assert.AreEqual(30f, layout.preferredHeight, 0.001f);
                Assert.AreEqual(50f, first.rect.width, 0.001f);
                Assert.AreEqual(70f, second.rect.width, 0.001f);
                Assert.AreEqual(20f, first.rect.height, 0.001f);
                Assert.AreEqual(0f, first.anchoredPosition.x - first.rect.width * first.pivot.x, 0.001f);
                Assert.AreEqual(60f, second.anchoredPosition.x - second.rect.width * second.pivot.x, 0.001f);
#if UNITY_6000_6_OR_NEWER
                Assert.AreEqual(float.PositiveInfinity, layout.maxWidth);
                Assert.AreEqual(float.PositiveInfinity, layout.maxHeight);
#endif
                rect.sizeDelta = new Vector2(420f, 200f);
                LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                Assert.AreEqual(130f, layout.preferredWidth, 0.001f);
                Assert.AreEqual(60f, second.anchoredPosition.x - second.rect.width * second.pivot.x, 0.001f);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void LegacyDirectionValuesAndDefaultsRemainUnchanged()
        {
            Assert.AreEqual(0, (int)UiAutoLayoutDirection.Horizontal);
            Assert.AreEqual(1, (int)UiAutoLayoutDirection.Vertical);
            Assert.AreEqual(2, (int)UiAutoLayoutDirection.HorizontalWrap);
            Assert.AreEqual(3, (int)UiAutoLayoutDirection.VerticalWrap);
            Assert.AreEqual(4, (int)UiAutoLayoutDirection.Grid);

            var data = new UiAutoLayoutStyleData();
            JsonUtility.FromJsonOverwrite("{\"direction\":2,\"gap\":{\"useToken\":false,\"value\":13}}", data);
            Assert.AreEqual(UiAutoLayoutDirection.HorizontalWrap, data.direction);
            Assert.AreEqual(13f, data.gap.Resolve(null), 0.001f);
            Assert.False(data.useSeparateGaps);
            Assert.False(data.gridFitWidth);
            Assert.False(data.gridFitHeight);

            GameObject root = new GameObject("Existing Layout", typeof(RectTransform), typeof(UiAutoLayout));
            try
            {
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                Assert.False(layout.ChildForceExpandWidth);
                Assert.False(layout.ChildForceExpandHeight);
                Assert.False(layout.ChildScaleWidth);
                Assert.False(layout.ChildScaleHeight);
                Assert.False(layout.ReverseArrangement);
                layout.LocalStyle.direction = data.direction;
                layout.LocalStyle.gap = data.gap;
                layout.RefreshStyle();
                Assert.AreEqual(13f, layout.Gap, 0.001f);
                Assert.AreEqual(new Vector2(13f, 13f), layout.Spacing);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void GridStyleAssetInspectorAndThemeTokenSpacingUseExistingStyleWorkflow()
        {
            GameObject root = new GameObject("Grid scope", typeof(RectTransform), typeof(UiThemeScope), typeof(UiAutoLayout));
            UiTheme theme = ScriptableObject.CreateInstance<UiTheme>();
            AutoLayoutUiStyle style = ScriptableObject.CreateInstance<AutoLayoutUiStyle>();
            UiSpacingToken horizontal = ScriptableObject.CreateInstance<UiSpacingToken>();
            UnityEditor.Editor inspector = null;
            try
            {
                root.GetComponent<UiThemeScope>().SetTheme(theme);
                theme.SetToken(horizontal, 22f);
                style.Data.direction = UiAutoLayoutDirection.Grid;
                style.Data.useSeparateGaps = true;
                style.Data.horizontalGap = new UiFloatReference { useToken = true, token = horizontal, value = 5f };
                style.Data.verticalGap = UiFloatReference.Literal(9f);
                style.Data.gridCellSize = new Vector2(60f, 30f);
                style.Data.gridConstraint = GridLayoutGroup.Constraint.FixedRowCount;
                style.Data.gridConstraintCount = 3;
                UiAutoLayout layout = root.GetComponent<UiAutoLayout>();
                var serialized = new SerializedObject(layout);
                serialized.FindProperty("authoredStyle").objectReferenceValue = style;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                layout.RefreshThemeScope();
                layout.RefreshStyle();
                Assert.AreEqual(UiAutoLayoutDirection.Grid, layout.Direction);
                Assert.AreEqual(new Vector2(22f, 9f), layout.Spacing);
                Assert.AreEqual(new Vector2(60f, 30f), layout.GridCellSize);
                Assert.AreEqual(GridLayoutGroup.Constraint.FixedRowCount, layout.GridConstraint);
                Assert.AreEqual(3, layout.GridConstraintCount);

                inspector = UnityEditor.Editor.CreateEditor(style);
                Assert.IsInstanceOf<AutoLayoutUiStyleInspector>(inspector);
                Assert.IsNotNull(inspector.serializedObject.FindProperty("data.gridCellSize"));
                Assert.IsNotNull(inspector.serializedObject.FindProperty("role"));
            }
            finally
            {
                if (inspector != null) Object.DestroyImmediate(inspector);
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(style);
                Object.DestroyImmediate(horizontal);
                Object.DestroyImmediate(theme);
            }
        }

        private static RectTransform StretchedChild(Transform parent, float width, float height)
        {
            GameObject child = new GameObject("Stretched", typeof(RectTransform));
            child.transform.SetParent(parent, false);
            RectTransform rect = child.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = new Vector2(width, height);
            return rect;
        }
    }
}
