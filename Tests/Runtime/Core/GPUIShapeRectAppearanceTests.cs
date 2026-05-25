using NUnit.Framework;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUIShapeRectAppearanceTests
    {
        [Test]
        public void ApplyAppearance_ResolvesPaletteValues()
        {
            GameObject go = new GameObject("Shape", typeof(RectTransform));
            try
            {
                GPUIShapeRect shape = go.AddComponent<GPUIShapeRect>();
                GPUIPalette palette = ScriptableObject.CreateInstance<GPUIPalette>();
                GPUIColorTokens colors = ScriptableObject.CreateInstance<GPUIColorTokens>();
                GPUIValueTokens values = ScriptableObject.CreateInstance<GPUIValueTokens>();

                colors.Colors.Add(new GPUIColorTokenEntry
                {
                    Token = GPUIColorToken.Primary,
                    Override = true,
                    Value = Color.cyan
                });
                colors.Colors.Add(new GPUIColorTokenEntry
                {
                    Token = GPUIColorToken.BorderStrong,
                    Override = true,
                    Value = Color.black
                });
                values.Values.Add(new GPUIFloatTokenEntry
                {
                    Token = GPUIFloatToken.RadiusMedium,
                    Override = true,
                    Value = 9f
                });
                values.Values.Add(new GPUIFloatTokenEntry
                {
                    Token = GPUIFloatToken.BorderStandard,
                    Override = true,
                    Value = 2f
                });
                palette.Colors = colors;
                palette.Values = values;

                GPUIVisualAppearanceData appearance = new GPUIVisualAppearanceData
                {
                    Background = new GPUIBackgroundAppearance
                    {
                        Fill = new GPUIColorValue
                        {
                            Source = GPUITokenValueSource.PaletteToken,
                            Token = GPUIColorToken.Primary,
                            Literal = Color.red
                        }
                    },
                    Shape = new GPUIShapeAppearance
                    {
                        Radius = new GPUIFloatValue
                        {
                            Source = GPUITokenValueSource.PaletteToken,
                            Token = GPUIFloatToken.RadiusMedium,
                            Literal = 3f
                        },
                        CornerSegments = new GPUIFloatValue
                        {
                            Source = GPUITokenValueSource.Literal,
                            Literal = 6f
                        }
                    },
                    Outline = new GPUIOutlineAppearance
                    {
                        Enabled = true,
                        Thickness = new GPUIFloatValue
                        {
                            Source = GPUITokenValueSource.PaletteToken,
                            Token = GPUIFloatToken.BorderStandard,
                            Literal = 1f
                        },
                        Color = new GPUIColorValue
                        {
                            Source = GPUITokenValueSource.PaletteToken,
                            Token = GPUIColorToken.BorderStrong,
                            Literal = Color.white
                        }
                    }
                };

                shape.ApplyAppearance(appearance, palette);

                Assert.AreEqual(Color.cyan, shape.FillColor);
                Assert.AreEqual(new Vector4(9f, 9f, 9f, 9f), shape.CornerRadius);
                Assert.AreEqual(6, shape.CornerSegments);
                Assert.IsTrue(shape.OutlineEnabled);
                Assert.AreEqual(2f, shape.OutlineThickness);
                Assert.AreEqual(Color.black, shape.OutlineColor);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
