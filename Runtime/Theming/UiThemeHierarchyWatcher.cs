using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    /// <summary>
    /// Runtime-only notification for a moved ancestor that has no GPUI control.
    /// No singleton, polling or static object retention. One shared observer per
    /// ancestor between a styled element and its closest enabled scope.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("")]
    public sealed class UiThemeHierarchyWatcher : MonoBehaviour
    {
        internal static void ObserveAncestors(Transform element, UiThemeScope nearest)
        {
            if (nearest != null && nearest.transform == element)
                return;

            for (Transform current = element.parent; current != null; current = current.parent)
            {
                if (nearest != null && nearest.transform == current)
                    break;

                if (!current.TryGetComponent<UiThemeHierarchyWatcher>(out _))
                {
                    UiThemeHierarchyWatcher watcher = current.gameObject.AddComponent<UiThemeHierarchyWatcher>();
                    watcher.hideFlags = HideFlags.HideInInspector | HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
                }
            }
        }

        private void OnTransformParentChanged()
        {
            if (!Application.IsPlaying(gameObject))
                return;

            MonoBehaviour[] behaviours = GetComponentsInChildren<MonoBehaviour>(true);
            for (int i = 0; i < behaviours.Length; i++)
            {
                MonoBehaviour behaviour = behaviours[i];
                if (behaviour == null || !(behaviour is IUiStyledElement element))
                    continue;

                UiThemeScope nearest = UiThemeLookup.FindNearestScope(behaviour);
                if (nearest != null && (nearest.transform == transform || nearest.transform.IsChildOf(transform)))
                    continue; // An independent scope moved with this subtree.

                element.RefreshThemeScope();
                element.RefreshStyle();
            }
        }
    }
}
