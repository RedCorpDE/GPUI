using RedCorp.GPUI.Runtime;
using UnityEditor;

namespace RedCorp.GPUI.Editor
{
    [InitializeOnLoad]
    internal static class GPUIEditorStyleRefreshBridge
    {
        static GPUIEditorStyleRefreshBridge()
        {
            UiTheme.Validated -= HandleThemeValidated;
            UiTheme.Validated += HandleThemeValidated;
            UiBaseStyle.Validated -= HandleStyleValidated;
            UiBaseStyle.Validated += HandleStyleValidated;
            EditorApplication.hierarchyChanged -= QueueRefresh;
            EditorApplication.hierarchyChanged += QueueRefresh;
            EditorApplication.playModeStateChanged -= HandlePlayModeState;
            EditorApplication.playModeStateChanged += HandlePlayModeState;
            AssemblyReloadEvents.beforeAssemblyReload -= Unsubscribe;
            AssemblyReloadEvents.beforeAssemblyReload += Unsubscribe;
        }

        private static void Unsubscribe()
        {
            UiTheme.Validated -= HandleThemeValidated;
            UiBaseStyle.Validated -= HandleStyleValidated;
            EditorApplication.hierarchyChanged -= QueueRefresh;
            EditorApplication.playModeStateChanged -= HandlePlayModeState;
            EditorApplication.delayCall -= Refresh;
            AssemblyReloadEvents.beforeAssemblyReload -= Unsubscribe;
        }

        private static void HandlePlayModeState(PlayModeStateChange state)
        {
            EditorApplication.delayCall -= Refresh;
            if (state == PlayModeStateChange.EnteredEditMode)
                QueueRefresh();
        }

        private static void HandleThemeValidated(UiTheme theme)
        {
            QueueRefresh();
        }

        private static void HandleStyleValidated(UiBaseStyle style)
        {
            QueueRefresh();
        }

        private static void QueueRefresh()
        {
            EditorApplication.delayCall -= Refresh;
            EditorApplication.delayCall += Refresh;
        }

        private static void Refresh()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            GPUIEditorCompatibility.RefreshOpenSceneStyledElements();
        }
    }
}
