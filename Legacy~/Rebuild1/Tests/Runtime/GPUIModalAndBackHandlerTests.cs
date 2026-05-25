using NUnit.Framework;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUIModalAndBackHandlerTests
    {
        [Test]
        public void ModalStack_ShowAndCloseTop_UsesWindowLifecycle()
        {
            GameObject root = new GameObject("Modal Stack");
            GameObject modalObject = new GameObject("Modal");

            try
            {
                modalObject.transform.SetParent(root.transform);
                CanvasGroup canvasGroup = modalObject.AddComponent<CanvasGroup>();
                GPUIWindow modal = modalObject.AddComponent<GPUIWindow>();
                GPUIModalStack stack = root.AddComponent<GPUIModalStack>();

                modal.Close();
                stack.Show(modal);

                Assert.AreEqual(1, stack.Count);
                Assert.IsTrue(modal.IsOpen);
                Assert.AreEqual(1f, canvasGroup.alpha);

                Assert.IsTrue(stack.CloseTop());
                Assert.AreEqual(0, stack.Count);
                Assert.IsFalse(modal.IsOpen);
                Assert.AreEqual(0f, canvasGroup.alpha);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void BackHandler_ClosesModalBeforeScreenBack()
        {
            GameObject root = new GameObject("Back Handler");
            GameObject firstObject = new GameObject("First");
            GameObject secondObject = new GameObject("Second");
            GameObject modalObject = new GameObject("Modal");

            try
            {
                firstObject.transform.SetParent(root.transform);
                secondObject.transform.SetParent(root.transform);
                modalObject.transform.SetParent(root.transform);

                GPUIScreen first = firstObject.AddComponent<GPUIScreen>();
                GPUIScreen second = secondObject.AddComponent<GPUIScreen>();
                GPUIWindow modal = modalObject.AddComponent<GPUIWindow>();
                modalObject.AddComponent<CanvasGroup>();

                GPUIScreenStack screenStack = root.AddComponent<GPUIScreenStack>();
                GPUIModalStack modalStack = root.AddComponent<GPUIModalStack>();
                GPUIBackHandler backHandler = root.AddComponent<GPUIBackHandler>();
                Set(backHandler, "screenStack", screenStack);
                Set(backHandler, "modalStack", modalStack);

                screenStack.Open(first);
                screenStack.Open(second);
                modalStack.Show(modal);

                Assert.IsTrue(backHandler.CloseTopOrBack());
                Assert.AreEqual(second, screenStack.Current);
                Assert.AreEqual(0, modalStack.Count);

                Assert.IsTrue(backHandler.CloseTopOrBack());
                Assert.AreEqual(first, screenStack.Current);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static void Set(Object target, string fieldName, Object value)
        {
            System.Reflection.FieldInfo field = target.GetType().GetField(fieldName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            field.SetValue(target, value);
        }
    }
}
