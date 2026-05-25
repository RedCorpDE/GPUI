using NUnit.Framework;
using TMPro;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUIButtonTests
    {
        [Test]
        public void Button_UsesPaletteDefaultSkin()
        {
            GameObject go = new GameObject("Button", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                GPUIButton button = go.AddComponent<GPUIButton>();
                GPUIShapeRect background = go.GetComponent<GPUIShapeRect>();
                GPUIPalette palette = ScriptableObject.CreateInstance<GPUIPalette>();
                GPUIButtonSkin skin = ScriptableObject.CreateInstance<GPUIButtonSkin>();
                skin.States = new GPUISelectableAppearanceData
                {
                    Normal = Visual(Color.blue)
                };
                palette.Defaults.Bindings.Add(new GPUIDefaultSkinBinding
                {
                    DefaultId = GPUIDefaultSkinIds.Button,
                    Skin = skin
                });

                button.RefreshAppearance(palette);

                Assert.AreEqual(Color.blue, background.FillColor);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void Button_AppliesPressedState()
        {
            GameObject go = new GameObject("Button", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                GPUIButton button = go.AddComponent<GPUIButton>();
                GPUIShapeRect background = go.GetComponent<GPUIShapeRect>();
                GPUIButtonSkin skin = ScriptableObject.CreateInstance<GPUIButtonSkin>();
                skin.States = new GPUISelectableAppearanceData
                {
                    Normal = Visual(Color.blue),
                    Pressed = Visual(Color.red)
                };

                button.Skin = skin;
                button.ApplyVisualState(GPUISelectableVisualState.Pressed, null);

                Assert.AreEqual(Color.red, background.FillColor);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void Button_AppliesLabelTextColor()
        {
            GameObject go = new GameObject("Button", typeof(RectTransform), typeof(GPUIShapeRect));
            GameObject labelObject = new GameObject("Label", typeof(RectTransform));
            try
            {
                labelObject.transform.SetParent(go.transform);
                TMP_Text label = labelObject.AddComponent<TextMeshProUGUI>();
                GPUIButton button = go.AddComponent<GPUIButton>();
                button.Label = label;

                GPUIButtonSkin skin = ScriptableObject.CreateInstance<GPUIButtonSkin>();
                skin.States = new GPUISelectableAppearanceData
                {
                    Normal = new GPUIVisualAppearanceData
                    {
                        Background = new GPUIBackgroundAppearance
                        {
                            Fill = LiteralColor(Color.white)
                        },
                        Details = new GPUIDetailAppearance
                        {
                            Text = LiteralColor(Color.green)
                        }
                    }
                };

                button.Skin = skin;
                button.RefreshAppearance(null);

                Assert.AreEqual(Color.green, label.color);
            }
            finally
            {
                Object.DestroyImmediate(go);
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
