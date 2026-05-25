using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Editor
{
    public static class GPUIAtomicElementMenus
    {
        [MenuItem("GameObject/GPUI/Display/Panel", false, 10)]
        public static void CreatePanel(MenuCommand command)
        {
            Place(GPUIAtomicElementFactory.CreatePanel(ResolveParent(command)));
        }

        [MenuItem("GameObject/GPUI/Display/Text", false, 11)]
        public static void CreateText(MenuCommand command)
        {
            Place(GPUIAtomicElementFactory.CreateText(ResolveParent(command)));
        }

        [MenuItem("GameObject/GPUI/Display/Image", false, 12)]
        public static void CreateImage(MenuCommand command)
        {
            Place(GPUIAtomicElementFactory.CreateImage(ResolveParent(command)));
        }

        [MenuItem("GameObject/GPUI/Controls/Button", false, 20)]
        public static void CreateButton(MenuCommand command)
        {
            Place(GPUIAtomicElementFactory.CreateButton(ResolveParent(command)));
        }

        [MenuItem("GameObject/GPUI/Controls/Toggle", false, 21)]
        public static void CreateToggle(MenuCommand command)
        {
            Place(GPUIAtomicElementFactory.CreateToggle(ResolveParent(command)));
        }

        [MenuItem("GameObject/GPUI/Feedback/Progress Bar", false, 40)]
        public static void CreateProgressBar(MenuCommand command)
        {
            Place(GPUIAtomicElementFactory.CreateProgressBar(ResolveParent(command)));
        }

        private static Transform ResolveParent(MenuCommand command)
        {
            return command.context is GameObject context ? context.transform : null;
        }

        private static void Place(GameObject gameObject)
        {
            Selection.activeGameObject = gameObject;
            EditorGUIUtility.PingObject(gameObject);
        }
    }
}
