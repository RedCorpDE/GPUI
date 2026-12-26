using UnityEngine;

namespace RedCorp.GPUI.Runtime
{
    public enum UiToastTone { Info, Success, Warning, Danger }

    /// <summary>
    /// An editable native notification view. The containing host owns its
    /// lifetime; text and controls use ordinary GPUI theme styles.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [AddComponentMenu("Red Corp/Modular General Purpose UI Framework/Feedback/Toast View")]
    public sealed class UiToastView : MonoBehaviour, IUiStyledElement
    {
        [SerializeField] private UiText title;
        [SerializeField] private UiText description;
        [SerializeField] private UiRectShape toneMarker;
        [SerializeField] private UiButton dismissButton;
        [SerializeField] private UiColorReference infoColor = UiColorReference.Literal(new Color32(59, 130, 246, 255));
        [SerializeField] private UiColorReference successColor = UiColorReference.Literal(new Color32(22, 163, 74, 255));
        [SerializeField] private UiColorReference warningColor = UiColorReference.Literal(new Color32(217, 119, 6, 255));
        [SerializeField] private UiColorReference dangerColor = UiColorReference.Literal(new Color32(220, 38, 38, 255));

        private UiToastHost owner;
        private UiTheme activeTheme;
        private long id;
        private UiToastTone tone;

        public long Id => id;
        public UiText Title => title;
        public UiText Description => description;
        public UiButton DismissButton => dismissButton;
        public UiColorReference InfoColor { get => infoColor; set { infoColor = value; RefreshStyle(); } }
        public UiColorReference SuccessColor { get => successColor; set { successColor = value; RefreshStyle(); } }
        public UiColorReference WarningColor { get => warningColor; set { warningColor = value; RefreshStyle(); } }
        public UiColorReference DangerColor { get => dangerColor; set { dangerColor = value; RefreshStyle(); } }

        public bool HasValidConfiguration => ValidConfiguration(title, description, toneMarker, dismissButton);

        public bool TryConfigure(UiText titleText, UiText descriptionText, UiRectShape marker, UiButton dismiss)
        {
            if (owner != null || !ValidConfiguration(titleText, descriptionText, marker, dismiss))
                return false;

            title = titleText;
            description = descriptionText;
            toneMarker = marker;
            dismissButton = dismiss;
            return true;
        }

        internal bool Bind(UiToastHost host, long toastId, string titleText, string descriptionText, UiToastTone nextTone, bool dismissible)
        {
            if (owner != null || host == null || !HasValidConfiguration)
                return false;

            owner = host;
            id = toastId;
            tone = nextTone;
            // Runtime messages are plain, caller-localised text, not TMP markup.
            title.richText = false;
            description.richText = false;
            title.text = titleText;
            description.text = descriptionText ?? string.Empty;
            description.gameObject.SetActive(!string.IsNullOrEmpty(descriptionText));
            dismissButton.gameObject.SetActive(dismissible);
            dismissButton.onClick.AddListener(Dismiss);
            RefreshThemeScope();
            RefreshStyle();
            return true;
        }

        internal void Unbind()
        {
            if (dismissButton != null)
                dismissButton.onClick.RemoveListener(Dismiss);
            owner = null;
            id = 0;
        }

        private void Dismiss()
        {
            if (owner != null)
                owner.Dismiss(id);
        }

        private void OnDestroy()
        {
            if (owner != null)
                owner.NotifyViewDestroyed(id, this);
        }

        private void OnEnable()
        {
            RefreshThemeScope();
            RefreshStyle();
        }

        private void OnTransformParentChanged()
        {
#if UNITY_EDITOR
            if (!Application.IsPlaying(gameObject))
            {
                UiEditorRefreshQueue.Enqueue(this, RefreshEditorStyle);
                return;
            }
#endif
            RefreshThemeScope();
            RefreshStyle();
        }

        public void RefreshThemeScope() => activeTheme = UiThemeLookup.FindActiveTheme(this);

        public void RefreshStyle()
        {
            if (toneMarker == null)
                return;

            UiColorReference reference;
            switch (tone)
            {
                case UiToastTone.Success: reference = successColor; break;
                case UiToastTone.Warning: reference = warningColor; break;
                case UiToastTone.Danger: reference = dangerColor; break;
                default: reference = infoColor; break;
            }
            toneMarker.color = reference.Resolve(activeTheme);
        }

#if UNITY_EDITOR
        private void OnValidate() => UiEditorRefreshQueue.Enqueue(this, RefreshEditorStyle);

        private void RefreshEditorStyle()
        {
            if (!Application.IsPlaying(gameObject))
            {
                RefreshThemeScope();
                RefreshStyle();
            }
        }
#endif

        private bool ValidConfiguration(UiText titleText, UiText descriptionText, UiRectShape marker, UiButton dismiss) =>
            IsChild(titleText) && IsChild(descriptionText) && IsChild(marker) && IsChild(dismiss) &&
            Separate(titleText, descriptionText) && Separate(titleText, dismiss) && Separate(descriptionText, dismiss) &&
            Separate(marker, dismiss) && Separate(marker, titleText) && Separate(marker, descriptionText) &&
            !marker.raycastTarget && !titleText.raycastTarget && !descriptionText.raycastTarget;

        private static bool Separate(Component first, Component second) => first.transform != second.transform &&
            !first.transform.IsChildOf(second.transform) && !second.transform.IsChildOf(first.transform);

        private bool IsChild(Component component) => component != null && component.transform != transform &&
            component.transform.IsChildOf(transform);
    }
}
