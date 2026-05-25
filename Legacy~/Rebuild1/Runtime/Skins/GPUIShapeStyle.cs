using UnityEngine;

namespace RedCorp.GPUI
{
    [CreateAssetMenu(menuName = "GPUI/Skins/Shape Style", fileName = "GPUIShapeStyle")]
    public sealed class GPUIShapeStyle : ScriptableObject
    {
        public GPUIStateColorSet fillColors = GPUIStateColorSet.White();
        public Vector4 cornerRadius;
        [Range(1, 24)] public int cornerSegments = 8;
        public GPUIBorderStyle border;
        public GPUIShadowStyle shadow;

        public Color GetFillColor(GPUIState state)
        {
            return fillColors.Evaluate(state);
        }
    }
}
