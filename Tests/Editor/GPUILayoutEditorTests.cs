using NUnit.Framework;
using RedCorp.GPUI.Runtime;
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
