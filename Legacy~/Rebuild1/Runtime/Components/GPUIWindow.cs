using UnityEngine;
using UnityEngine.Events;
using TMPro;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Window")]
    public class GPUIWindow : GPUIPanel
    {
        [Header("Window")]
        [SerializeField, HideInInspector] private GPUIWindowSkin windowSkin;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TextMeshProUGUI titleLabel;
        [SerializeField] private GPUIShapeRect backdrop;
        [SerializeField] private UnityEvent onOpened = new UnityEvent();
        [SerializeField] private UnityEvent onClosed = new UnityEvent();

        public UnityEvent OnOpened => onOpened;
        public UnityEvent OnClosed => onClosed;
        public bool IsOpen => gameObject.activeSelf && (canvasGroup == null || canvasGroup.alpha > 0f);

        private void Reset()
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }

        public override void ApplySkin()
        {
            MigrateLegacySkin();
            GPUIWindowSkin resolved = SkinAsset as GPUIWindowSkin;

            base.ApplySkin();

            if (resolved == null)
                return;

            GPUITextSkin titleText = resolved.ResolveTitleText();
            GPUIShapeStyle backdropShape = resolved.ResolveBackdropShape();
            if (titleLabel != null && titleText != null)
                ApplyTextSkin(titleLabel, titleText);
            if (backdrop != null && backdropShape != null)
                backdrop.ApplyStyle(backdropShape, State);
        }

        public override void ApplyPalette(ScriptableObject palette)
        {
            MigrateLegacySkin();
            if (SkinAsset == null && palette is GPUISkinPalette gpuiPalette && gpuiPalette.defaultWindow != null)
                SkinAsset = gpuiPalette.defaultWindow;
            ApplySkin();
        }

        public virtual void Open()
        {
            gameObject.SetActive(true);
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
                canvasGroup.blocksRaycasts = true;
                canvasGroup.interactable = true;
            }
            onOpened.Invoke();
        }

        public virtual void Close()
        {
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                canvasGroup.blocksRaycasts = false;
                canvasGroup.interactable = false;
            }
            else
            {
                gameObject.SetActive(false);
            }
            onClosed.Invoke();
        }

        private static void ApplyTextSkin(TextMeshProUGUI target, GPUITextSkin textSkin)
        {
            target.color = textSkin.color;
            target.fontSize = textSkin.size;
            target.fontStyle = textSkin.style;
            target.alignment = textSkin.alignment;
            if (textSkin.fontOverride != null)
                target.font = textSkin.fontOverride;
            else if (textSkin.typography != null && textSkin.typography.defaultFont != null)
                target.font = textSkin.typography.defaultFont;
        }

        private void MigrateLegacySkin()
        {
            if (SkinAsset == null && windowSkin != null)
                SkinAsset = windowSkin;
        }
    }
}
