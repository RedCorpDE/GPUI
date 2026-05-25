using NUnit.Framework;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUIScreenStackTests
    {
        [Test]
        public void OpenAndBack_UsesObjectReferences()
        {
            GameObject root = new GameObject("Screen Stack");
            GameObject firstObject = new GameObject("First");
            GameObject secondObject = new GameObject("Second");

            try
            {
                firstObject.transform.SetParent(root.transform);
                secondObject.transform.SetParent(root.transform);

                GPUIScreenStack stack = root.AddComponent<GPUIScreenStack>();
                GPUIScreen first = firstObject.AddComponent<GPUIScreen>();
                GPUIScreen second = secondObject.AddComponent<GPUIScreen>();

                stack.Open(first);
                stack.Open(second);

                Assert.IsFalse(firstObject.activeSelf);
                Assert.IsTrue(secondObject.activeSelf);

                Assert.IsTrue(stack.Back());

                Assert.IsTrue(firstObject.activeSelf);
                Assert.IsFalse(secondObject.activeSelf);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }
    }
}
