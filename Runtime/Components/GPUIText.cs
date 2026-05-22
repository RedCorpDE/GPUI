using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Text")]
    public sealed class GPUIText : GPUIComponent
    {
        [Header("Skin")]
        [FormerlySerializedAs("skin")]
        [SerializeField, HideInInspector] private GPUITextSkin textSkin;

        [Header("Content")]
        [SerializeField] private TextMeshProUGUI text;
        [TextArea]
        [SerializeField] private string value = "Text";

        public GPUITextSkin Skin
        {
            get => SkinAsset as GPUITextSkin;
            set
            {
                SkinAsset = value;
                ApplySkin();
            }
        }

        public TextMeshProUGUI TextTarget
        {
            get => text;
            set
            {
                text = value;
                ApplySkin();
            }
        }

        public string Value
        {
            get => value;
            set
            {
                this.value = value;
                if (text != null)
                    text.text = value;
            }
        }

        private void Reset()
        {
            text = GetComponent<TextMeshProUGUI>();
        }

        public override void ApplySkin()
        {
            MigrateLegacySkin();

            if (text == null)
                text = GetComponent<TextMeshProUGUI>();
            if (text == null)
                return;

            text.text = value;

            GPUITextSkin resolved = SkinAsset as GPUITextSkin;
            if (resolved == null)
                return;

            text.color = resolved.color;
            text.fontSize = resolved.size;
            text.fontStyle = resolved.style;
            text.alignment = resolved.alignment;

            if (resolved.fontOverride != null)
                text.font = resolved.fontOverride;
            else if (resolved.typography != null && resolved.typography.defaultFont != null)
                text.font = resolved.typography.defaultFont;
        }

        public override void ApplyPalette(ScriptableObject palette)
        {
            MigrateLegacySkin();
            if (SkinAsset == null && palette is GPUISkinPalette gpuiPalette && gpuiPalette.defaultText != null)
                Skin = gpuiPalette.defaultText;
            else
                ApplySkin();
        }

        public override bool ValidateReferences()
        {
            bool valid = text != null;
            if (!valid)
                LogMissingReference(nameof(text));
            return valid;
        }

        private void MigrateLegacySkin()
        {
            if (SkinAsset == null && textSkin != null)
                SkinAsset = textSkin;
        }
    }
}
