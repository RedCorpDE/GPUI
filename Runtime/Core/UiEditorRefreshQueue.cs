#if UNITY_EDITOR
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEditor;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RedCorp.GPUI.Runtime
{
    // OnValidate can run on Unity's loading thread. Only enqueue managed data there;
    // all Unity object checks, events and preview mutations happen on the editor thread.
    // The queue is editor-domain-owned; discard work explicitly at mode boundaries.
    [NoAutoStaticsCleanup]
    internal static class UiEditorRefreshQueue
    {
        private static readonly ConcurrentQueue<Request> Pending = new ConcurrentQueue<Request>();

        [InitializeOnLoadMethod]
        private static void Initialize()
        {
            EditorApplication.update -= Flush;
            EditorApplication.update += Flush;
            EditorApplication.playModeStateChanged -= HandlePlayModeState;
            EditorApplication.playModeStateChanged += HandlePlayModeState;
        }

        private static void HandlePlayModeState(PlayModeStateChange state)
        {
            // Requests close over scene objects and authoring state. Never replay a
            // previous mode's work into the next scene or restored editor objects.
            Pending.Clear();
        }

        public static void Enqueue(Object owner, Action refresh)
        {
            Pending.Enqueue(new Request(owner, refresh));
        }

        private static void Flush()
        {
            if (EditorApplication.isCompiling)
                return;

            // Multiple validation callbacks during one editor tick require one refresh.
            // A callback that queues another refresh is deferred to the next tick.
            int count = Pending.Count;
            if (count == 0)
                return;

            var latest = new Dictionary<Object, Action>();
            for (int i = 0; i < count && Pending.TryDequeue(out Request request); i++)
            {
                if (request.Owner != null)
                    latest[request.Owner] = request.Refresh;
            }

            foreach (KeyValuePair<Object, Action> request in latest)
            {
                Object owner = request.Key;
                if (owner == null)
                    continue;

                // Do not mutate a persistent prefab asset directly. A loaded Prefab Stage
                // has its own scene objects and can still show authoring previews.
                if (owner is Component component && EditorUtility.IsPersistent(component))
                    continue;

                try
                {
                    request.Value();
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception, owner);
                }
            }
        }

        private readonly struct Request
        {
            public readonly Object Owner;
            public readonly Action Refresh;

            public Request(Object owner, Action refresh)
            {
                Owner = owner;
                Refresh = refresh;
            }
        }
    }
}
#endif
