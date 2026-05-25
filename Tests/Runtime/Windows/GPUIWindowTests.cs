using NUnit.Framework;
using TMPro;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUIWindowTests
    {
        [Test]
        public void Window_AppliesWindowSkin()
        {
            GameObject go = new GameObject("Window", typeof(RectTransform), typeof(GPUIShapeRect));
            GameObject titleObject = new GameObject("Title", typeof(RectTransform));
            try
            {
                GPUIShapeRect background = go.GetComponent<GPUIShapeRect>();
                TextMeshProUGUI title = titleObject.AddComponent<TextMeshProUGUI>();
                GPUIWindow window = go.AddComponent<GPUIWindow>();
                window.Title = title;

                GPUIWindowSkin skin = ScriptableObject.CreateInstance<GPUIWindowSkin>();
                skin.Appearance = Surface(Color.black, Color.white);
                skin.Title = Detail(Color.yellow);

                window.Skin = skin;
                window.RefreshAppearance(null);

                Assert.AreEqual(Color.black, background.FillColor);
                Assert.AreEqual(Color.yellow, title.color);
            }
            finally
            {
                Object.DestroyImmediate(go);
                Object.DestroyImmediate(titleObject);
            }
        }

        [Test]
        public void Manager_HandleBackClosesVisibleWindow()
        {
            GameObject managerObject = new GameObject("Manager");
            GameObject windowObject = new GameObject("Window", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                GPUIManager manager = managerObject.AddComponent<GPUIManager>();
                GPUIWindow window = windowObject.AddComponent<GPUIWindow>();

                window.Show();

                Assert.IsTrue(manager.HandleBack());
                Assert.IsFalse(window.Visible);
                Assert.IsFalse(windowObject.activeSelf);
            }
            finally
            {
                Object.DestroyImmediate(managerObject);
                Object.DestroyImmediate(windowObject);
            }
        }

        [Test]
        public void Modal_AppliesScrimAppearance()
        {
            GameObject modalObject = new GameObject("Modal", typeof(RectTransform), typeof(GPUIShapeRect));
            GameObject scrimObject = new GameObject("Scrim", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                GPUIShapeRect scrim = scrimObject.GetComponent<GPUIShapeRect>();
                GPUIModal modal = modalObject.AddComponent<GPUIModal>();
                modal.Scrim = scrim;

                GPUIWindowSkin skin = ScriptableObject.CreateInstance<GPUIWindowSkin>();
                skin.Appearance = Surface(Color.black, Color.white);
                skin.ModalScrim = Surface(Color.clear, Color.white);

                modal.Skin = skin;
                modal.RefreshAppearance(null);

                Assert.AreEqual(Color.clear, scrim.FillColor);
            }
            finally
            {
                Object.DestroyImmediate(modalObject);
                Object.DestroyImmediate(scrimObject);
            }
        }

        private static GPUIVisualAppearanceData Surface(Color fill, Color text)
        {
            GPUIVisualAppearanceData visual = new GPUIVisualAppearanceData
            {
                Background = new GPUIBackgroundAppearance
                {
                    Fill = LiteralColor(fill)
                },
                Details = Detail(text),
                Shape = new GPUIShapeAppearance
                {
                    CornerSegments = new GPUIFloatValue
                    {
                        Source = GPUITokenValueSource.Literal,
                        Literal = 4f
                    }
                }
            };

            return visual;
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
