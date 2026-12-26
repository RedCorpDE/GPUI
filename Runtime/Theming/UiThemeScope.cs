using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [AddComponentMenu("Red Corp/Modular General Purpose UI Framework/Theming/Theme Scope")]
    public sealed class UiThemeScope : MonoBehaviour
    {
        [SerializeField] private UiTheme theme;
        [SerializeField] private UiThemeChangedEvent onThemeChanged = new UiThemeChangedEvent();
        private bool available = true;

        public UiTheme Theme => theme;
        public UiThemeChangedEvent OnThemeChanged => onThemeChanged;
        // An unconfigured scope is transparent: it must neither shadow the
        // outer theme nor stop outer-scope refreshes of its descendants.
        internal bool IsAvailable => enabled && available && theme != null;

        private void OnEnable()
        {
            available = true;
            RefreshAfterLifecycleChange();
        }

        private void OnDisable()
        {
            // GameObject deactivation is handled by each child's next OnEnable.
            // A disabled/removed scope in an otherwise active hierarchy needs
            // to immediately relinquish its descendants to the next outer scope.
            if (!gameObject.activeInHierarchy)
                return;

            available = false;
            RefreshAfterLifecycleChange();
        }

        private void RefreshAfterLifecycleChange()
        {
#if UNITY_EDITOR
            if (!Application.IsPlaying(gameObject))
            {
                UiEditorRefreshQueue.Enqueue(this, RefreshEditorStyle);
                return;
            }
#endif
            RefreshChildren();
        }

        public void SetTheme(UiTheme nextTheme)
        {
            if (theme == nextTheme)
                return;

            theme = nextTheme;
            onThemeChanged.Invoke(theme);
            RefreshChildren();
        }

        private void RefreshChildren()
        {
            MonoBehaviour[] behaviours = GetComponentsInChildren<MonoBehaviour>(true);
            for (int i = 0; i < behaviours.Length; i++)
            {
                MonoBehaviour behaviour = behaviours[i];
                if (behaviour != null && behaviour is IUiStyledElement element && OwnsOrReleases(behaviour.transform))
                {
                    element.RefreshThemeScope();
                    element.RefreshStyle();
                }
            }
        }

        private bool OwnsOrReleases(Transform descendant)
        {
            // Independent, enabled nested scopes retain their own styling.
            // This also visits former descendants of this scope when it is disabled.
            for (Transform current = descendant; current != null; current = current.parent)
            {
                if (current == transform)
                    return true;

                if (current.TryGetComponent(out UiThemeScope nested) && nested.IsAvailable)
                    return false;
            }

            return false;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            UiEditorRefreshQueue.Enqueue(this, RefreshEditorStyle);
        }

        private void RefreshEditorStyle()
        {
            if (!Application.IsPlaying(gameObject))
                RefreshChildren();
        }
#endif
    }
}
