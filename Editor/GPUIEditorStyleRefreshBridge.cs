using RedCorp.GPUI.Runtime;
using UnityEditor;

namespace RedCorp.GPUI.Editor
{
    [InitializeOnLoad]
    internal static class GPUIEditorStyleRefreshBridge
    {
        static GPUIEditorStyleRefreshBridge()
        {
            UiTheme.Validated += HandleThemeValidated;
            UiBaseStyle.Validated += HandleStyleValidated;
            EditorApplication.hierarchyChanged += QueueRefresh;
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
