using NUnit.Framework;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUTabAndListItemTests
    {
        [Test]
        public void ListItem_SelectedStateAppliesSelectedAppearance()
        {
            GameObject go = new GameObject("List Item", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                GPUIShapeRect background = go.GetComponent<GPUIShapeRect>();
                GPUIListItem item = go.AddComponent<GPUIListItem>();
                GPUIButtonSkin skin = ScriptableObject.CreateInstance<GPUIButtonSkin>();
                skin.States = new GPUISelectableAppearanceData
                {
                    Normal = Visual(Color.white),
                    Selected = Visual(Color.cyan)
                };

                item.Skin = skin;
                item.SetSelected(true);

                Assert.IsTrue(item.IsSelected);
                Assert.AreEqual(Color.cyan, background.FillColor);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void TabGroup_SelectIndexSelectsOneTab()
        {
            GameObject groupObject = new GameObject("Tab Group");
            GameObject firstObject = new GameObject("First", typeof(RectTransform), typeof(GPUIShapeRect));
            GameObject secondObject = new GameObject("Second", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                GPUTabGroup group = groupObject.AddComponent<GPUTabGroup>();
                GPUTab first = firstObject.AddComponent<GPUTab>();
                GPUTab second = secondObject.AddComponent<GPUTab>();

                group.Register(first);
                group.Register(second);
                group.SelectIndex(1);

                Assert.IsFalse(first.IsSelected);
                Assert.IsTrue(second.IsSelected);
                Assert.AreEqual(1, group.SelectedIndex);
            }
            finally
            {
                Object.DestroyImmediate(groupObject);
                Object.DestroyImmediate(firstObject);
                Object.DestroyImmediate(secondObject);
            }
        }

        private static GPUIVisualAppearanceData Visual(Color color)
        {
            return new GPUIVisualAppearanceData
            {
                Background = new GPUIBackgroundAppearance
                {
                    Fill = LiteralColor(color)
                },
                Shape = new GPUIShapeAppearance
                {
                    CornerSegments = new GPUIFloatValue
                    {
                        Source = GPUITokenValueSource.Literal,
                        Literal = 4f
                    }
                }
            };
        }

        private static GPUIColorValue LiteralColor(Color color)
        {
            return new GPUIColorValue
            {
                Source = GPUITokenValueSource.Literal,
                Literal = color
            };
        }
    }
}
