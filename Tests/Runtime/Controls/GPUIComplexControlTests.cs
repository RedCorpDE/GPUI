using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUIComplexControlTests
    {
        [Test]
        public void Slider_AppliesTrackFillAndHandleSkin()
        {
            GameObject sliderObject = new GameObject("Slider", typeof(RectTransform));
            GameObject trackObject = new GameObject("Track", typeof(RectTransform), typeof(GPUIShapeRect));
            GameObject fillObject = new GameObject("Fill", typeof(RectTransform), typeof(GPUIShapeRect));
            GameObject handleObject = new GameObject("Handle", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                GPUISlider slider = sliderObject.AddComponent<GPUISlider>();
                GPUIShapeRect track = trackObject.GetComponent<GPUIShapeRect>();
                GPUIShapeRect fill = fillObject.GetComponent<GPUIShapeRect>();
                GPUIShapeRect handle = handleObject.GetComponent<GPUIShapeRect>();
                slider.Track = track;
                slider.Fill = fill;
                slider.Handle = handle;

                GPUISliderSkin skin = ScriptableObject.CreateInstance<GPUISliderSkin>();
                skin.Track = Visual(Color.gray);
                skin.Fill = Visual(Color.green);
                skin.Handle = Visual(Color.white);

                slider.Skin = skin;
                slider.RefreshAppearance(null);

                Assert.AreEqual(Color.gray, track.FillColor);
                Assert.AreEqual(Color.green, fill.FillColor);
                Assert.AreEqual(Color.white, handle.FillColor);
            }
            finally
            {
                Object.DestroyImmediate(sliderObject);
                Object.DestroyImmediate(trackObject);
                Object.DestroyImmediate(fillObject);
                Object.DestroyImmediate(handleObject);
            }
        }

        [Test]
        public void InputField_AppliesBackgroundValueAndPlaceholder()
        {
            GameObject inputObject = new GameObject("Input", typeof(RectTransform), typeof(GPUIShapeRect));
            GameObject textObject = new GameObject("Text", typeof(RectTransform));
            GameObject placeholderObject = new GameObject("Placeholder", typeof(RectTransform));
            try
            {
                GPUIInputField input = inputObject.AddComponent<GPUIInputField>();
                GPUIShapeRect background = inputObject.GetComponent<GPUIShapeRect>();
                TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
                TextMeshProUGUI placeholder = placeholderObject.AddComponent<TextMeshProUGUI>();
                input.textComponent = text;
                input.placeholder = placeholder;

                GPUIInputSkin skin = ScriptableObject.CreateInstance<GPUIInputSkin>();
                skin.States = new GPUISelectableAppearanceData
                {
                    Normal = Visual(Color.black)
                };
                skin.ValueText = Detail(Color.white);
                skin.Placeholder = Detail(Color.gray);

                input.Skin = skin;
                input.RefreshAppearance(null);

                Assert.AreEqual(Color.black, background.FillColor);
                Assert.AreEqual(Color.white, text.color);
                Assert.AreEqual(Color.gray, placeholder.color);
            }
            finally
            {
                Object.DestroyImmediate(inputObject);
                Object.DestroyImmediate(textObject);
                Object.DestroyImmediate(placeholderObject);
            }
        }

        [Test]
        public void Dropdown_AppliesBackgroundCaptionAndArrow()
        {
            GameObject dropdownObject = new GameObject("Dropdown", typeof(RectTransform), typeof(GPUIShapeRect));
            GameObject captionObject = new GameObject("Caption", typeof(RectTransform));
            GameObject arrowObject = new GameObject("Arrow", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                GPUIDropdown dropdown = dropdownObject.AddComponent<GPUIDropdown>();
                GPUIShapeRect background = dropdownObject.GetComponent<GPUIShapeRect>();
                GPUIShapeRect arrow = arrowObject.GetComponent<GPUIShapeRect>();
                TextMeshProUGUI caption = captionObject.AddComponent<TextMeshProUGUI>();
                dropdown.captionText = caption;
                dropdown.Arrow = arrow;

                GPUIDropdownSkin skin = ScriptableObject.CreateInstance<GPUIDropdownSkin>();
                skin.States = new GPUISelectableAppearanceData
                {
                    Normal = Visual(Color.blue)
                };
                skin.Caption = Detail(Color.white);
                skin.Arrow = new GPUIDetailAppearance
                {
                    Icon = LiteralColor(Color.yellow)
                };

                dropdown.Skin = skin;
                dropdown.RefreshAppearance(null);

                Assert.AreEqual(Color.blue, background.FillColor);
                Assert.AreEqual(Color.white, caption.color);
                Assert.AreEqual(Color.yellow, arrow.FillColor);
            }
            finally
            {
                Object.DestroyImmediate(dropdownObject);
                Object.DestroyImmediate(captionObject);
                Object.DestroyImmediate(arrowObject);
            }
        }

        [Test]
        public void ScrollView_AppliesBackgroundViewportAndScrollbar()
        {
            GameObject scrollObject = new GameObject("Scroll", typeof(RectTransform), typeof(GPUIShapeRect));
            GameObject viewportObject = new GameObject("Viewport", typeof(RectTransform), typeof(GPUIShapeRect));
            GameObject scrollbarObject = new GameObject("Scrollbar", typeof(RectTransform), typeof(GPUIShapeRect), typeof(Scrollbar));
            try
            {
                GPUIScrollView scrollView = scrollObject.AddComponent<GPUIScrollView>();
                GPUIShapeRect background = scrollObject.GetComponent<GPUIShapeRect>();
                GPUIShapeRect viewport = viewportObject.GetComponent<GPUIShapeRect>();
                GPUIShapeRect scrollbar = scrollbarObject.GetComponent<GPUIShapeRect>();
                scrollView.viewport = viewportObject.GetComponent<RectTransform>();
                scrollView.verticalScrollbar = scrollbarObject.GetComponent<Scrollbar>();

                GPUIScrollViewSkin skin = ScriptableObject.CreateInstance<GPUIScrollViewSkin>();
                skin.Appearance = Visual(Color.black);
                skin.Viewport = Visual(Color.gray);
                skin.Scrollbar = Visual(Color.white);

                scrollView.Skin = skin;
                scrollView.RefreshAppearance(null);

                Assert.AreEqual(Color.black, background.FillColor);
                Assert.AreEqual(Color.gray, viewport.FillColor);
                Assert.AreEqual(Color.white, scrollbar.FillColor);
            }
            finally
            {
                Object.DestroyImmediate(scrollObject);
                Object.DestroyImmediate(viewportObject);
                Object.DestroyImmediate(scrollbarObject);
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

        private static GPUIDetailAppearance Detail(Color color)
        {
            return new GPUIDetailAppearance
            {
                Text = LiteralColor(color)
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
