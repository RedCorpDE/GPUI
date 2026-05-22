using NUnit.Framework;
using TMPro;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUIPaletteControllerTests
    {
        [Test]
        public void ApplyPalette_UpdatesChildTextWithDefaultSkin()
        {
            GameObject root = new GameObject("Palette Root");
            GameObject child = new GameObject("Text");

            try
            {
                child.transform.SetParent(root.transform);
                GPUIPaletteController controller = root.AddComponent<GPUIPaletteController>();
                TextMeshProUGUI tmp = child.AddComponent<TextMeshProUGUI>();
                GPUIText text = child.AddComponent<GPUIText>();

                GPUITextSkin textSkin = ScriptableObject.CreateInstance<GPUITextSkin>();
                textSkin.color = Color.green;
                textSkin.size = 24f;
                GPUISkinPalette palette = ScriptableObject.CreateInstance<GPUISkinPalette>();
                palette.defaultText = textSkin;

                controller.ApplyPalette(palette);

                Assert.AreEqual(Color.green, tmp.color);
                Assert.AreEqual(24f, tmp.fontSize);
                Assert.AreSame(textSkin, text.Skin);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
