using RedCorp.GPUI.Runtime;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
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
            {
                InputSystemUIInputModule module = existing.GetComponent<InputSystemUIInputModule>();
                if (module == null || !module.enabled)
                    Debug.LogWarning("GPUI requires an enabled Input System UI Input Module on the existing EventSystem. Configure it explicitly; GPUI will not replace your scene's input mappings.", existing);
                return existing;
            }

            GameObject eventSystemObject = new GameObject("EventSystem", typeof(EventSystem));
            Undo.RegisterCreatedObjectUndo(eventSystemObject, "Create EventSystem");
            // Unity's native module supplies its configured/default UI actions.
            // No reflection, fallback input backend, or package-owned action map.
            Undo.AddComponent<InputSystemUIInputModule>(eventSystemObject);
            return eventSystemObject.GetComponent<EventSystem>();
        }

        public static void RefreshOpenSceneStyledElements()
        {
            PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
            MonoBehaviour[] behaviours = stage != null
                ? stage.prefabContentsRoot.GetComponentsInChildren<MonoBehaviour>(true)
                : Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include);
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
