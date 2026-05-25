using NUnit.Framework;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUToggleGroupTests
    {
        [Test]
        public void NotifyOn_TurnsOtherTogglesOff()
        {
            GameObject root = new GameObject("Toggle Group");

            try
            {
                GPUToggleGroup group = root.AddComponent<GPUToggleGroup>();
                GPUToggle first = CreateToggle(root.transform);
                GPUToggle second = CreateToggle(root.transform);

                group.Register(first);
                group.Register(second);

                first.SetIsOn(true, false);
                second.SetIsOn(true, false);

                Assert.IsFalse(first.IsOn);
                Assert.IsTrue(second.IsOn);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static GPUToggle CreateToggle(Transform parent)
        {
            GameObject go = new GameObject("Toggle");
            go.transform.SetParent(parent);
            return go.AddComponent<GPUToggle>();
        }
    }
}
