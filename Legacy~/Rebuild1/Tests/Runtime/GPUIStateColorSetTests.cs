using NUnit.Framework;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUIStateColorSetTests
    {
        [Test]
        public void Evaluate_ReturnsExpectedStateColor()
        {
            GPUIStateColorSet colors = new GPUIStateColorSet
            {
                normal = Color.white,
                hover = Color.cyan,
                pressed = Color.red,
                selected = Color.green,
                focused = Color.blue,
                disabled = Color.gray,
                loading = Color.yellow,
                error = Color.magenta,
                success = new Color(0.2f, 0.8f, 0.4f, 1f),
                warning = new Color(1f, 0.5f, 0f, 1f)
            };

            Assert.AreEqual(Color.white, colors.Evaluate(GPUIState.Normal));
            Assert.AreEqual(Color.cyan, colors.Evaluate(GPUIState.Hover));
            Assert.AreEqual(Color.red, colors.Evaluate(GPUIState.Pressed));
            Assert.AreEqual(Color.green, colors.Evaluate(GPUIState.Selected));
            Assert.AreEqual(Color.gray, colors.Evaluate(GPUIState.Disabled));
        }
    }
}
