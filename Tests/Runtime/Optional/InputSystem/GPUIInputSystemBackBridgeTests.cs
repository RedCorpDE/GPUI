using NUnit.Framework;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUIInputSystemBackBridgeTests
    {
        [Test]
        public void BackBridge_TriggersManagerBackHandler()
        {
            GameObject managerObject = new GameObject("Manager", typeof(GPUIManager));
            GameObject bridgeObject = new GameObject("Bridge", typeof(GPUIInputSystemBackBridge));
            TestBackHandler handler = new TestBackHandler();
            try
            {
                GPUIManager manager = managerObject.GetComponent<GPUIManager>();
                manager.RegisterBackHandler(handler);

                GPUIInputSystemBackBridge bridge = bridgeObject.GetComponent<GPUIInputSystemBackBridge>();
                Assert.IsTrue(bridge.TriggerBack());
                Assert.AreEqual(1, handler.Count);
            }
            finally
            {
                Object.DestroyImmediate(bridgeObject);
                Object.DestroyImmediate(managerObject);
            }
        }

        [Test]
        public void BackBridge_CanConsumeUnhandledBack()
        {
            GameObject bridgeObject = new GameObject("Bridge", typeof(GPUIInputSystemBackBridge));
            try
            {
                GPUIInputSystemBackBridge bridge = bridgeObject.GetComponent<GPUIInputSystemBackBridge>();
                bridge.ConsumeWhenUnhandled = true;

                Assert.IsTrue(bridge.TriggerBack());
            }
            finally
            {
                Object.DestroyImmediate(bridgeObject);
            }
        }

        private sealed class TestBackHandler : IGPUIBackHandler
        {
            public int Count { get; private set; }
            public bool CanHandleBack => true;

            public bool HandleBack()
            {
                Count++;
                return true;
            }
        }
    }
}
