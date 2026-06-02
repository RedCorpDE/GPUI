using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RedCorp.GPUI.Editor
{
    public static class GPUIEditorCompatibility
    {
        public static Canvas FindCanvas()
        {
            return Object.FindAnyObjectByType<Canvas>();
        }

        public static EventSystem FindEventSystem()
        {
            return Object.FindAnyObjectByType<EventSystem>();
        }

        public static void MarkDirty(Object target)
        {
            if (target == null)
                return;

            Undo.RecordObject(target, "Modify GPUI Asset");
            EditorUtility.SetDirty(target);
        }

        public static GameObject InstantiatePrefab(GameObject prefab, Transform parent)
        {
            return PrefabUtility.InstantiatePrefab(prefab, parent) as GameObject;
        }

        public static GameObject SavePrefab(GameObject source, string path)
        {
            return PrefabUtility.SaveAsPrefabAsset(source, path);
        }

        public static int CountMissingScripts(GameObject prefab)
        {
            return GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(prefab);
        }

        public static EventSystem EnsureEventSystem()
        {
            EventSystem existing = FindEventSystem();
            if (existing != null)
                return existing;

            GameObject eventSystemObject = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            Undo.RegisterCreatedObjectUndo(eventSystemObject, "Create EventSystem");
            return eventSystemObject.GetComponent<EventSystem>();
        }

        public static void RefreshOpenSceneStyledElements()
        {
            MonoBehaviour[] behaviours = Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is IUiStyledElement element)
                {
                    element.RefreshThemeScope();
                    element.RefreshStyle();
                }
            }
        }
    }
}
