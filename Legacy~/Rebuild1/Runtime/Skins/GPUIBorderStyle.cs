using UnityEngine;

namespace RedCorp.GPUI
{
    public enum GPUIBorderPlacement
    {
        Inside,
        Center,
        Outside
    }

    [CreateAssetMenu(menuName = "GPUI/Skins/Border Style", fileName = "GPUIBorderStyle")]
    public sealed class GPUIBorderStyle : ScriptableObject
    {
        [Min(0f)] public float thickness = 1f;
        public GPUIBorderPlacement placement = GPUIBorderPlacement.Center;
        public GPUIStateColorSet colors = GPUIStateColorSet.White();

        public Color GetColor(GPUIState state)
        {
            return colors.Evaluate(state);
        }
    }
}
