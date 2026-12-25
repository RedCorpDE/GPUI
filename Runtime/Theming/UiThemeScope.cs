using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [AddComponentMenu("RedCorp GPUI/Theming/Theme Scope")]
    public sealed class UiThemeScope : MonoBehaviour
    {
        [SerializeField] private UiTheme theme;
        [SerializeField] private UiThemeChangedEvent onThemeChanged = new UiThemeChangedEvent();

        public UiTheme Theme => theme;
        public UiThemeChangedEvent OnThemeChanged => onThemeChanged;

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
                if (behaviours[i] is IUiStyledElement element &&
                    behaviours[i].GetComponentInParent<UiThemeScope>(true) == this)
                {
                    element.RefreshThemeScope();
                    element.RefreshStyle();
                }
            }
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
