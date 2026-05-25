using UnityEngine;

namespace RedCorp.GPUI
{
    [CreateAssetMenu(menuName = "GPUI/Skins/Color Token Set", fileName = "GPUIColorTokenSet")]
    public sealed class GPUIColorTokenSet : ScriptableObject
    {
        public Color background = new Color(0.08f, 0.09f, 0.11f, 1f);
        public Color surface = new Color(0.15f, 0.17f, 0.2f, 1f);
        public Color primary = new Color(0.22f, 0.47f, 0.95f, 1f);
        public Color secondary = new Color(0.34f, 0.4f, 0.5f, 1f);
        public Color text = Color.white;
        public Color mutedText = new Color(0.72f, 0.76f, 0.82f, 1f);
        public Color error = new Color(0.95f, 0.23f, 0.22f, 1f);
        public Color success = new Color(0.22f, 0.72f, 0.42f, 1f);
        public Color warning = new Color(0.95f, 0.68f, 0.2f, 1f);
    }
}
