using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Progress Bar")]
    public sealed class GPUIProgressBar : GPUIComponent
    {
        [Header("Skin")]
        [SerializeField] private GPUIComponentSkin trackSkin;
        [SerializeField] private GPUIComponentSkin fillSkin;

        [Header("Content")]
        [SerializeField] private GPUIShapeRect track;
        [SerializeField] private GPUIShapeRect fill;
        [SerializeField] private RectTransform fillTransform;
        [Range(0f, 1f)]
        [SerializeField] private float value = 1f;

        public float Value
        {
            get => value;
            set
            {
                this.value = Mathf.Clamp01(value);
                ApplyValue();
            }
        }

        private void Reset()
        {
            track = GetComponent<GPUIShapeRect>();
        }

        public override void ApplySkin()
        {
            GPUIComponentSkin resolvedTrack = trackSkin != null ? trackSkin : SkinAsset as GPUIComponentSkin;
            GPUIComponentSkin resolvedFill = fillSkin != null ? fillSkin : SkinAsset as GPUIComponentSkin;
            if (track != null && resolvedTrack != null)
                track.ApplyStyle(resolvedTrack.ResolveBackgroundShape(), GPUIState.Normal);
            if (fill != null && resolvedFill != null)
                fill.ApplyStyle(resolvedFill.ResolveBackgroundShape(), GPUIState.Selected);
            ApplyValue();
        }

        public override bool ValidateReferences()
        {
            bool valid = true;
            if (track == null)
            {
                LogMissingReference(nameof(track));
                valid = false;
            }
            if (fill == null)
            {
                LogMissingReference(nameof(fill));
                valid = false;
            }
            return valid;
        }

        private void ApplyValue()
        {
            if (fillTransform == null && fill != null)
                fillTransform = fill.transform as RectTransform;
            if (fillTransform == null)
                return;

            fillTransform.anchorMin = Vector2.zero;
            fillTransform.anchorMax = new Vector2(value, 1f);
            fillTransform.offsetMin = Vector2.zero;
            fillTransform.offsetMax = Vector2.zero;
        }
    }
}
