using NUnit.Framework;
using TMPro;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUIFeedbackElementTests
    {
        [Test]
        public void Badge_AppliesSurfaceAndLabelAppearance()
        {
            GameObject badgeObject = new GameObject("Badge", typeof(RectTransform), typeof(GPUIShapeRect));
            GameObject labelObject = new GameObject("Label", typeof(RectTransform));
            try
            {
                GPUIShapeRect background = badgeObject.GetComponent<GPUIShapeRect>();
                TextMeshProUGUI label = labelObject.AddComponent<TextMeshProUGUI>();
                GPUIBadge badge = badgeObject.AddComponent<GPUIBadge>();
                badge.Label = label;

                GPUIBadgeSkin skin = ScriptableObject.CreateInstance<GPUIBadgeSkin>();
                skin.Appearance = new GPUIVisualAppearanceData
                {
                    Background = new GPUIBackgroundAppearance
                    {
                        Fill = LiteralColor(Color.red)
                    },
                    Details = new GPUIDetailAppearance
                    {
                        Text = LiteralColor(Color.white)
                    }
                };

                badge.Skin = skin;
                badge.RefreshAppearance(null);

                Assert.AreEqual(Color.red, background.FillColor);
                Assert.AreEqual(Color.white, label.color);
            }
            finally
            {
                Object.DestroyImmediate(badgeObject);
                Object.DestroyImmediate(labelObject);
            }
        }

        [Test]
        public void ProgressBar_AppliesTrackFillAndValue()
        {
            GameObject progressObject = new GameObject("Progress", typeof(RectTransform), typeof(GPUIShapeRect));
            GameObject fillObject = new GameObject("Fill", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                GPUIShapeRect track = progressObject.GetComponent<GPUIShapeRect>();
                GPUIShapeRect fill = fillObject.GetComponent<GPUIShapeRect>();
                GPUIProgressBar progress = progressObject.AddComponent<GPUIProgressBar>();
                progress.Fill = fill;

                GPUIProgressSkin skin = ScriptableObject.CreateInstance<GPUIProgressSkin>();
                skin.Track = Visual(Color.black);
                skin.Fill = Visual(Color.green);

                progress.Skin = skin;
                progress.Value = 0.5f;
                progress.RefreshAppearance(null);

                Assert.AreEqual(Color.black, track.FillColor);
                Assert.AreEqual(Color.green, fill.FillColor);
                Assert.AreEqual(0.5f, fill.rectTransform.anchorMax.x);
            }
            finally
            {
                Object.DestroyImmediate(progressObject);
                Object.DestroyImmediate(fillObject);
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
