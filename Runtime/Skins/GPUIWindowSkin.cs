using UnityEngine;

namespace RedCorp.GPUI
{
    [CreateAssetMenu(menuName = "GPUI/Skins/Window Skin", fileName = "GPUIWindowSkin")]
    public sealed class GPUIWindowSkin : GPUIComponentSkin
    {
        public GPUITextSkin titleText;
        public GPUIShapeStyle backdropShape;

        public GPUITextSkin ResolveTitleText()
        {
            if (titleText != null)
                return titleText;

            GPUIWindowSkin parentWindow = inheritsFrom as GPUIWindowSkin;
            return parentWindow != null ? parentWindow.ResolveTitleText() : null;
        }

        public GPUIShapeStyle ResolveBackdropShape()
        {
            if (backdropShape != null)
                return backdropShape;

            GPUIWindowSkin parentWindow = inheritsFrom as GPUIWindowSkin;
            return parentWindow != null ? parentWindow.ResolveBackdropShape() : null;
        }
    }
}
