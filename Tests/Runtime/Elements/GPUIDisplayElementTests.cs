using NUnit.Framework;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUIDisplayElementTests
    {
        [Test]
        public void Image_UsesPaletteDefaultSkinWhenUnset()
        {
            GameObject go = new GameObject("Image", typeof(RectTransform));
            try
            {
                GPUIImage image = go.AddComponent<GPUIImage>();
                GPUIPalette palette = ScriptableObject.CreateInstance<GPUIPalette>();
                GPUIImageSkin skin = ScriptableObject.CreateInstance<GPUIImageSkin>();
                skin.Image = new GPUIBackgroundAppearance
                {
                    Fill = LiteralColor(Color.magenta)
                };
                palette.Defaults.Bindings.Add(new GPUIDefaultSkinBinding
                {
                    DefaultId = GPUIDefaultSkinIds.Image,
                    Skin = skin
                });

                image.RefreshAppearance(palette);

                Assert.AreEqual(Color.magenta, image.color);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void Text_UsesExplicitTextSkin()
        {
            GameObject go = new GameObject("Text", typeof(RectTransform));
            try
            {
                GPUIText text = go.AddComponent<GPUIText>();
                GPUITextSkin skin = ScriptableObject.CreateInstance<GPUITextSkin>();
                skin.Details = new GPUIDetailAppearance
                {
                    Text = LiteralColor(Color.yellow)
                };

                text.Skin = skin;
                text.RefreshAppearance(null);

                Assert.AreEqual(Color.yellow, text.color);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void Panel_AppliesSurfaceSkinToShapeTarget()
        {
            GameObject go = new GameObject("Panel", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                GPUIShapeRect shape = go.GetComponent<GPUIShapeRect>();
                GPUIPanel panel = go.AddComponent<GPUIPanel>();
                GPUISurfaceSkin skin = ScriptableObject.CreateInstance<GPUISurfaceSkin>();
                skin.Appearance = new GPUIVisualAppearanceData
                {
                    Background = new GPUIBackgroundAppearance
                    {
                        Fill = LiteralColor(Color.green)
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

                panel.Skin = skin;
                panel.RefreshAppearance(null);

                Assert.AreEqual(Color.green, shape.FillColor);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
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
