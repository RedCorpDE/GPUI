using NUnit.Framework;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUILayoutGroupTests
    {
        [Test]
        public void LayoutGroup_HorizontalPlacesChildrenWithSpacing()
        {
            GameObject parent = Parent(new Vector2(300f, 100f), out GPUILayoutGroup layout);
            GameObject first = Child(parent, new Vector2(40f, 20f));
            GameObject second = Child(parent, new Vector2(50f, 20f));
            try
            {
                layout.Mode = GPUILayoutMode.Horizontal;
                layout.Spacing = new Vector2(10f, 0f);
                layout.SetLayoutHorizontal();
                layout.SetLayoutVertical();

                Assert.AreEqual(0f, first.GetComponent<RectTransform>().anchoredPosition.x);
                Assert.AreEqual(50f, second.GetComponent<RectTransform>().anchoredPosition.x);
            }
            finally
            {
                Object.DestroyImmediate(parent);
            }
        }

        [Test]
        public void LayoutGroup_GridUsesCellSize()
        {
            GameObject parent = Parent(new Vector2(120f, 100f), out GPUILayoutGroup layout);
            GameObject first = Child(parent, new Vector2(10f, 10f));
            GameObject second = Child(parent, new Vector2(10f, 10f));
            try
            {
                layout.Mode = GPUILayoutMode.Grid;
                layout.CellSize = new Vector2(50f, 20f);
                layout.Spacing = new Vector2(10f, 0f);
                layout.SetLayoutHorizontal();
                layout.SetLayoutVertical();

                Assert.AreEqual(new Vector2(50f, 20f), first.GetComponent<RectTransform>().sizeDelta);
                Assert.AreEqual(60f, second.GetComponent<RectTransform>().anchoredPosition.x);
            }
            finally
            {
                Object.DestroyImmediate(parent);
            }
        }

        [Test]
        public void LayoutGroup_HorizontalWrapMovesToNextRow()
        {
            GameObject parent = Parent(new Vector2(100f, 100f), out GPUILayoutGroup layout);
            Child(parent, new Vector2(60f, 20f));
            GameObject second = Child(parent, new Vector2(60f, 20f));
            try
            {
                layout.Mode = GPUILayoutMode.HorizontalWrap;
                layout.Spacing = new Vector2(10f, 5f);
                layout.SetLayoutHorizontal();
                layout.SetLayoutVertical();

                Assert.AreEqual(0f, second.GetComponent<RectTransform>().anchoredPosition.x);
                Assert.AreEqual(-25f, second.GetComponent<RectTransform>().anchoredPosition.y);
            }
            finally
            {
                Object.DestroyImmediate(parent);
            }
        }

        [Test]
        public void LayoutGroup_VerticalWrapMovesToNextColumn()
        {
            GameObject parent = Parent(new Vector2(120f, 80f), out GPUILayoutGroup layout);
            Child(parent, new Vector2(30f, 50f));
            GameObject second = Child(parent, new Vector2(30f, 50f));
            try
            {
                layout.Mode = GPUILayoutMode.VerticalWrap;
                layout.Spacing = new Vector2(7f, 5f);
                layout.SetLayoutHorizontal();
                layout.SetLayoutVertical();

                Assert.AreEqual(37f, second.GetComponent<RectTransform>().anchoredPosition.x);
                Assert.AreEqual(0f, second.GetComponent<RectTransform>().anchoredPosition.y);
            }
            finally
            {
                Object.DestroyImmediate(parent);
            }
        }

        [Test]
        public void LayoutGroup_IgnoresChildrenMarkedIgnoreLayout()
        {
            GameObject parent = Parent(new Vector2(200f, 100f), out GPUILayoutGroup layout);
            GameObject first = Child(parent, new Vector2(40f, 20f));
            GameObject ignored = Child(parent, new Vector2(80f, 20f));
            GameObject second = Child(parent, new Vector2(50f, 20f));
            try
            {
                ignored.GetComponent<GPUILayoutItem>().IgnoreLayout = true;
                layout.Mode = GPUILayoutMode.Horizontal;
                layout.Spacing = new Vector2(10f, 0f);
                layout.SetLayoutHorizontal();
                layout.SetLayoutVertical();

                Assert.AreEqual(0f, first.GetComponent<RectTransform>().anchoredPosition.x);
                Assert.AreEqual(50f, second.GetComponent<RectTransform>().anchoredPosition.x);
                Assert.AreEqual(0f, ignored.GetComponent<RectTransform>().anchoredPosition.x);
            }
            finally
            {
                Object.DestroyImmediate(parent);
            }
        }

        [Test]
        public void LayoutGroup_GridPlacesLargeChildSetDeterministically()
        {
            GameObject parent = Parent(new Vector2(240f, 160f), out GPUILayoutGroup layout);
            GameObject last = null;
            for (int i = 0; i < 32; i++)
            {
                last = Child(parent, new Vector2(10f, 10f));
            }

            try
            {
                layout.Mode = GPUILayoutMode.Grid;
                layout.CellSize = new Vector2(20f, 10f);
                layout.Spacing = new Vector2(4f, 6f);
                layout.SetLayoutHorizontal();
                layout.SetLayoutVertical();

                RectTransform lastTransform = last.GetComponent<RectTransform>();
                Assert.AreEqual(24f, lastTransform.anchoredPosition.x);
                Assert.AreEqual(-48f, lastTransform.anchoredPosition.y);
                Assert.AreEqual(new Vector2(20f, 10f), lastTransform.sizeDelta);
            }
            finally
            {
                Object.DestroyImmediate(parent);
            }
        }

        [Test]
        public void LayoutPreset_AppliesPaletteTokenValues()
        {
            GameObject parent = Parent(new Vector2(180f, 100f), out GPUILayoutGroup layout);
            GameObject first = Child(parent, new Vector2(10f, 10f));
            GameObject second = Child(parent, new Vector2(10f, 10f));
            GPUILayoutPreset preset = ScriptableObject.CreateInstance<GPUILayoutPreset>();
            GPUIPalette palette = ScriptableObject.CreateInstance<GPUIPalette>();
            GPUIValueTokens values = ScriptableObject.CreateInstance<GPUIValueTokens>();
            try
            {
                values.Values.Add(new GPUIFloatTokenEntry
                {
                    Token = GPUIFloatToken.PaddingStandard,
                    Override = true,
                    Value = 6f
                });
                values.Values.Add(new GPUIFloatTokenEntry
                {
                    Token = GPUIFloatToken.GapStandard,
                    Override = true,
                    Value = 12f
                });
                values.Values.Add(new GPUIFloatTokenEntry
                {
                    Token = GPUIFloatToken.GridCellStandard,
                    Override = true,
                    Value = 44f
                });

                palette.Values = values;
                preset.Mode = GPUILayoutMode.Grid;
                preset.CrossAlignment = GPUILayoutAlignment.Start;
                preset.Padding = new GPUIPaddingValue
                {
                    Source = GPUITokenValueSource.PaletteToken,
                    Token = GPUIFloatToken.PaddingStandard
                };
                preset.HorizontalSpacing = new GPUIFloatValue
                {
                    Source = GPUITokenValueSource.PaletteToken,
                    Token = GPUIFloatToken.GapStandard
                };
                preset.VerticalSpacing = new GPUIFloatValue
                {
                    Source = GPUITokenValueSource.PaletteToken,
                    Token = GPUIFloatToken.GapStandard
                };
                preset.CellWidth = new GPUIFloatValue
                {
                    Source = GPUITokenValueSource.PaletteToken,
                    Token = GPUIFloatToken.GridCellStandard
                };
                preset.CellHeight = new GPUIFloatValue
                {
                    Source = GPUITokenValueSource.Literal,
                    Literal = 20f
                };

                layout.ApplyPreset(preset, palette);
                layout.SetLayoutHorizontal();
                layout.SetLayoutVertical();

                Assert.AreSame(preset, layout.Preset);
                Assert.AreSame(palette, layout.Palette);
                Assert.AreEqual(GPUILayoutMode.Grid, layout.Mode);
                Assert.AreEqual(6, layout.padding.left);
                Assert.AreEqual(6, layout.padding.right);
                Assert.AreEqual(6, layout.padding.top);
                Assert.AreEqual(6, layout.padding.bottom);
                Assert.AreEqual(new Vector2(12f, 12f), layout.Spacing);
                Assert.AreEqual(new Vector2(44f, 20f), layout.CellSize);
                Assert.AreEqual(new Vector2(44f, 20f), first.GetComponent<RectTransform>().sizeDelta);
                Assert.AreEqual(62f, second.GetComponent<RectTransform>().anchoredPosition.x);
            }
            finally
            {
                Object.DestroyImmediate(parent);
                Object.DestroyImmediate(preset);
                Object.DestroyImmediate(palette);
                Object.DestroyImmediate(values);
            }
        }

        private static GameObject Parent(Vector2 size, out GPUILayoutGroup layout)
        {
            GameObject parent = new GameObject("Parent", typeof(RectTransform));
            RectTransform rect = parent.GetComponent<RectTransform>();
            rect.sizeDelta = size;
            layout = parent.AddComponent<GPUILayoutGroup>();
            layout.padding = new RectOffset(0, 0, 0, 0);
            layout.CrossAlignment = GPUILayoutAlignment.Start;
            return parent;
        }

        private static GameObject Child(GameObject parent, Vector2 preferred)
        {
            GameObject child = new GameObject("Child", typeof(RectTransform), typeof(GPUILayoutItem));
            child.transform.SetParent(parent.transform, false);
            child.GetComponent<GPUILayoutItem>().PreferredSize = preferred;
            return child;
        }
    }
}
