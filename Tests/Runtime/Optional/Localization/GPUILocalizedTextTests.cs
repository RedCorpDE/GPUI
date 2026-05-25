using NUnit.Framework;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUILocalizedTextTests
    {
        [Test]
        public void LocalizedText_AppliesValueToExplicitTarget()
        {
            GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(GPUIText));
            GameObject binderObject = new GameObject("Binder", typeof(GPUILocalizedText));
            try
            {
                GPUIText text = textObject.GetComponent<GPUIText>();
                GPUILocalizedText binder = binderObject.GetComponent<GPUILocalizedText>();
                binder.Target = text;

                binder.ApplyLocalizedValue("Ready");

                Assert.AreEqual("Ready", text.text);
            }
            finally
            {
                Object.DestroyImmediate(binderObject);
                Object.DestroyImmediate(textObject);
            }
        }

        [Test]
        public void LocalizedText_ResolvesLocalTextTarget()
        {
            GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(GPUIText), typeof(GPUILocalizedText));
            try
            {
                GPUILocalizedText binder = textObject.GetComponent<GPUILocalizedText>();

                binder.ApplyLocalizedValue("Inventory");

                Assert.AreEqual("Inventory", textObject.GetComponent<GPUIText>().text);
            }
            finally
            {
                Object.DestroyImmediate(textObject);
            }
        }
    }
}
