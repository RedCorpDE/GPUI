using UnityEngine;
using UnityEngine.Serialization;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Panel")]
    public class GPUIPanel : GPUIComponent
    {
        [FormerlySerializedAs("skin")]
        [SerializeField, HideInInspector] private GPUIComponentSkin componentSkin;
        [SerializeField] private GPUIShapeRect background;
        [SerializeField] private GPUIState state = GPUIState.Normal;

        public GPUIComponentSkin Skin
        {
            get => SkinAsset as GPUIComponentSkin;
            set
            {
                SkinAsset = value;
                ApplySkin();
            }
        }

        public GPUIState State
        {
            get => state;
            set
            {
                state = value;
                ApplySkin();
            }
        }

        private void Reset()
        {
            background = GetComponent<GPUIShapeRect>();
        }

        public override void ApplySkin()
        {
            MigrateLegacySkin();
            GPUIComponentSkin resolved = SkinAsset as GPUIComponentSkin;
            if (background != null && resolved != null)
                background.ApplyStyle(resolved.ResolveBackgroundShape(), state);
        }

        public override void ApplyPalette(ScriptableObject palette)
        {
            MigrateLegacySkin();
            if (SkinAsset == null && palette is GPUISkinPalette gpuiPalette && gpuiPalette.defaultShape != null && background != null)
                background.ApplyStyle(gpuiPalette.defaultShape, state);
            else
                ApplySkin();
        }

        private void MigrateLegacySkin()
        {
            if (SkinAsset == null && componentSkin != null)
                SkinAsset = componentSkin;
        }
    }
}
