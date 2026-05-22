using UnityEngine;

namespace RedCorp.GPUI
{
    [CreateAssetMenu(menuName = "GPUI/Skins/Button Skin", fileName = "GPUIButtonSkin")]
    public sealed class GPUIButtonSkin : GPUIComponentSkin
    {
        public bool overrideTextColors = true;
        public GPUIStateColorSet textColors = GPUIStateColorSet.White();

        public Color GetTextColor(GPUIState state)
        {
            if (!overrideTextColors)
            {
                GPUIButtonSkin parentButton = inheritsFrom as GPUIButtonSkin;
                return parentButton != null ? parentButton.GetTextColor(state) : GetContentColor(state);
            }

            return textColors.Evaluate(state);
        }
    }
}
