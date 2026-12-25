using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RedCorp.GPUI.Editor
{
    public static class GPUIEditorCompatibility
    {
        public static Canvas FindCanvas()
        {
            PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
            if (stage != null)
                return stage.prefabContentsRoot.GetComponentInChildren<Canvas>(true);

            Scene scene = SceneManager.GetActiveScene();
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                Canvas canvas = root.GetComponentInChildren<Canvas>(true);
                if (canvas != null && canvas.isActiveAndEnabled)
                    return canvas;
            }

            return null;
        }

        public static EventSystem FindEventSystem()
        {
            if (EventSystem.current != null)
                return EventSystem.current;

            return Object.FindAnyObjectByType<EventSystem>(FindObjectsInactive.Include);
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
            // A reusable UI prefab should never gain a scene EventSystem as a side effect.
            if (PrefabStageUtility.GetCurrentPrefabStage() != null)
                return null;

            EventSystem existing = FindEventSystem();
            if (existing != null)
                return existing;

            System.Type inputModule = null;
#if ENABLE_INPUT_SYSTEM
            // Editor-only optional integration; no hard package dependency.
            foreach (System.Type type in TypeCache.GetTypesDerivedFrom<BaseInputModule>())
            {
                if (type.FullName == "UnityEngine.InputSystem.UI.InputSystemUIInputModule")
                {
                    inputModule = type;
                    break;
                }
            }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (inputModule == null)
                inputModule = typeof(StandaloneInputModule);
#endif
            if (inputModule == null)
            {
                Debug.LogWarning("GPUI could not create an EventSystem input module. Configure an enabled UI input backend in Project Settings.");
                return null;
            }

            GameObject eventSystemObject = new GameObject("EventSystem", typeof(EventSystem));
            Undo.RegisterCreatedObjectUndo(eventSystemObject, "Create EventSystem");
            Undo.AddComponent(eventSystemObject, inputModule);
            return eventSystemObject.GetComponent<EventSystem>();
        }

        public static void RefreshOpenSceneStyledElements()
        {
            PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
            MonoBehaviour[] behaviours = stage != null
                ? stage.prefabContentsRoot.GetComponentsInChildren<MonoBehaviour>(true)
                : Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);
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
