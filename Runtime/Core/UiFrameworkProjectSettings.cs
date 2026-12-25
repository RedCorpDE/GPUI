using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    public sealed class UiFrameworkProjectSettings : ScriptableObject
    {
        [SerializeField] private UiTheme defaultTheme;
        [SerializeField, HideInInspector] private bool registerAsProjectDefault;
        [SerializeField] private UiTheme editorPreviewTheme;
        [SerializeField] private UiValidationLogLevel validationLogLevel = UiValidationLogLevel.Warning;

        public bool RegisterAsProjectDefault
        {
            get => registerAsProjectDefault;
            set => registerAsProjectDefault = value;
        }

        private void OnEnable()
        {
            if (registerAsProjectDefault && (UiThemeLookup.ProjectSettingsOverride == null || UiThemeLookup.ProjectSettingsOverride == this))
                UiThemeLookup.ProjectSettingsOverride = this;
        }

        private void OnDisable()
        {
            if (UiThemeLookup.ProjectSettingsOverride == this)
                UiThemeLookup.ProjectSettingsOverride = null;
        }

        public UiTheme DefaultTheme
        {
            get => defaultTheme;
            set => defaultTheme = value;
        }

        public UiTheme EditorPreviewTheme
        {
            get => editorPreviewTheme;
            set => editorPreviewTheme = value;
        }

        public UiValidationLogLevel ValidationLogLevel
        {
            get => validationLogLevel;
            set => validationLogLevel = value;
        }
    }
}
