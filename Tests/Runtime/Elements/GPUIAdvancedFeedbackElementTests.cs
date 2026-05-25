using NUnit.Framework;
using TMPro;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUIAdvancedFeedbackElementTests
    {
        [Test]
        public void ProgressRing_AppliesProgressSkinAndValue()
        {
            GameObject go = new GameObject("Ring", typeof(RectTransform), typeof(GPUIShapeSector));
            try
            {
                GPUIShapeSector sector = go.GetComponent<GPUIShapeSector>();
                GPUIProgressRing ring = go.AddComponent<GPUIProgressRing>();
                GPUIProgressSkin skin = ScriptableObject.CreateInstance<GPUIProgressSkin>();
                skin.Fill = Visual(Color.green);

                ring.Skin = skin;
                ring.Value = 0.25f;
                ring.InnerRadius = 0.5f;
                ring.RefreshAppearance(null);

                Assert.AreEqual(Color.green, sector.FillColor);
                Assert.AreEqual(0.25f, sector.Progress);
                Assert.AreEqual(0.5f, sector.InnerRadius);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void Tooltip_AppliesSurfaceAndLabelAppearance()
        {
            GameObject tooltipObject = new GameObject("Tooltip", typeof(RectTransform), typeof(GPUIShapeRect));
            GameObject labelObject = new GameObject("Label", typeof(RectTransform));
            try
            {
                GPUIShapeRect background = tooltipObject.GetComponent<GPUIShapeRect>();
                TextMeshProUGUI label = labelObject.AddComponent<TextMeshProUGUI>();
                GPUTooltip tooltip = tooltipObject.AddComponent<GPUTooltip>();
                tooltip.Label = label;

                GPUITooltipSkin skin = ScriptableObject.CreateInstance<GPUITooltipSkin>();
                skin.Appearance = Surface(Color.black, Color.white);

                tooltip.Skin = skin;
                tooltip.RefreshAppearance(null);

                Assert.AreEqual(Color.black, background.FillColor);
                Assert.AreEqual(Color.white, label.color);
            }
            finally
            {
                Object.DestroyImmediate(tooltipObject);
                Object.DestroyImmediate(labelObject);
            }
        }

        [Test]
        public void Toast_AppliesSurfaceTitleAndMessageAppearance()
        {
            GameObject toastObject = new GameObject("Toast", typeof(RectTransform), typeof(GPUIShapeRect));
            GameObject titleObject = new GameObject("Title", typeof(RectTransform));
            GameObject messageObject = new GameObject("Message", typeof(RectTransform));
            try
            {
                GPUIShapeRect background = toastObject.GetComponent<GPUIShapeRect>();
                TextMeshProUGUI title = titleObject.AddComponent<TextMeshProUGUI>();
                TextMeshProUGUI message = messageObject.AddComponent<TextMeshProUGUI>();
                GPUIToast toast = toastObject.AddComponent<GPUIToast>();
                toast.Title = title;
                toast.Message = message;

                GPUIToastSkin skin = ScriptableObject.CreateInstance<GPUIToastSkin>();
                skin.Appearance = Surface(Color.blue, Color.yellow);

                toast.Skin = skin;
                toast.RefreshAppearance(null);

                Assert.AreEqual(Color.blue, background.FillColor);
                Assert.AreEqual(Color.yellow, title.color);
                Assert.AreEqual(Color.yellow, message.color);
            }
            finally
            {
                Object.DestroyImmediate(toastObject);
                Object.DestroyImmediate(titleObject);
                Object.DestroyImmediate(messageObject);
            }
        }

        private static GPUIVisualAppearanceData Surface(Color fill, Color text)
        {
            GPUIVisualAppearanceData visual = Visual(fill);
            visual.Details = new GPUIDetailAppearance
            {
                Text = LiteralColor(text)
            };
            return visual;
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
