using UnityEngine;

namespace RedCorp.GPUI
{
    [CreateAssetMenu(menuName = "GPUI/Skins/Input Skin", fileName = "GPUIInputSkin")]
    public sealed class GPUIInputSkin : GPUIComponentSkin
    {
        public GPUITextSkin text;
        public bool overridePlaceholderColor = true;
        public Color placeholderColor = new Color(1f, 1f, 1f, 0.45f);

        public GPUITextSkin ResolveTextSkin()
        {
            if (text != null)
                return text;

            GPUIInputSkin parentInput = inheritsFrom as GPUIInputSkin;
            return parentInput != null ? parentInput.ResolveTextSkin() : null;
        }

        public Color GetPlaceholderColor()
        {
            if (!overridePlaceholderColor)
            {
                GPUIInputSkin parentInput = inheritsFrom as GPUIInputSkin;
                return parentInput != null ? parentInput.GetPlaceholderColor() : GetContentColor(GPUIState.Disabled);
            }

            return placeholderColor;
        }
    }
}
