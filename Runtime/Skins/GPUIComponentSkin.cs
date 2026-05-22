using UnityEngine;

namespace RedCorp.GPUI
{
    [CreateAssetMenu(menuName = "GPUI/Skins/Component Skin", fileName = "GPUIComponentSkin")]
    public class GPUIComponentSkin : ScriptableObject
    {
        public GPUIComponentSkin inheritsFrom;
        public GPUIShapeStyle backgroundShape;
        public bool overrideContentColors = true;
        public GPUIStateColorSet contentColors = GPUIStateColorSet.White();

        public virtual GPUIShapeStyle ResolveBackgroundShape()
        {
            return backgroundShape != null ? backgroundShape : inheritsFrom != null ? inheritsFrom.ResolveBackgroundShape() : null;
        }

        public virtual Color GetContentColor(GPUIState state)
        {
            if (!overrideContentColors && inheritsFrom != null)
                return inheritsFrom.GetContentColor(state);
            return contentColors.Evaluate(state);
        }
    }
}
