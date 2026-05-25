using UnityEngine;

namespace RedCorp.GPUI
{
    [CreateAssetMenu(menuName = "GPUI/Skins/Shadow Style", fileName = "GPUIShadowStyle")]
    public sealed class GPUIShadowStyle : ScriptableObject
    {
        public Vector2 offset = new Vector2(0f, -4f);
        [Min(0f)] public float size = 4f;
        [Min(0f)] public float softness = 8f;
        [Range(1, 8)] public int steps = 4;
        public Color color = new Color(0f, 0f, 0f, 0.35f);
    }
}
