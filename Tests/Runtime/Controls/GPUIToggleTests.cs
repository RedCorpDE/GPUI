using NUnit.Framework;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUIToggleTests
    {
        [Test]
        public void Toggle_UsesPaletteDefaultSkin()
        {
            GameObject go = new GameObject("Toggle", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                GPUIToggle toggle = go.AddComponent<GPUIToggle>();
                GPUIShapeRect background = go.GetComponent<GPUIShapeRect>();
                GPUIPalette palette = ScriptableObject.CreateInstance<GPUIPalette>();
                GPUIToggleSkin skin = ScriptableObject.CreateInstance<GPUIToggleSkin>();
                skin.States = new GPUISelectableAppearanceData
                {
                    Normal = Visual(Color.gray)
                };
                palette.Defaults.Bindings.Add(new GPUIDefaultSkinBinding
                {
                    DefaultId = GPUIDefaultSkinIds.Toggle,
                    Skin = skin
                });

                toggle.RefreshAppearance(palette);

                Assert.AreEqual(Color.gray, background.FillColor);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void Toggle_CheckmarkVisibilityFollowsValue()
        {
            GameObject go = new GameObject("Toggle", typeof(RectTransform), typeof(GPUIShapeRect));
            GameObject checkObject = new GameObject("Checkmark", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                checkObject.transform.SetParent(go.transform);
                GPUIShapeRect checkmark = checkObject.GetComponent<GPUIShapeRect>();
                GPUIToggle toggle = go.AddComponent<GPUIToggle>();
                toggle.Checkmark = checkmark;

                toggle.isOn = true;
                toggle.RefreshAppearance(null);

                Assert.IsTrue(checkObject.activeSelf);

                toggle.isOn = false;

                Assert.IsFalse(checkObject.activeSelf);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

        [Test]
        public void Toggle_AppliesCheckmarkAppearance()
        {
            GameObject go = new GameObject("Toggle", typeof(RectTransform), typeof(GPUIShapeRect));
            GameObject checkObject = new GameObject("Checkmark", typeof(RectTransform), typeof(GPUIShapeRect));
            try
            {
                checkObject.transform.SetParent(go.transform);
                GPUIShapeRect checkmark = checkObject.GetComponent<GPUIShapeRect>();
                GPUIToggle toggle = go.AddComponent<GPUIToggle>();
                toggle.Checkmark = checkmark;

                GPUIToggleSkin skin = ScriptableObject.CreateInstance<GPUIToggleSkin>();
                skin.States = new GPUISelectableAppearanceData
                {
                    Normal = Visual(Color.gray)
                };
                skin.Checkmark = Visual(Color.green);

                toggle.Skin = skin;
                toggle.isOn = true;
                toggle.RefreshAppearance(null);

                Assert.AreEqual(Color.green, checkmark.FillColor);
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
