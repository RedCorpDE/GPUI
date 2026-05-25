using TMPro;
using UnityEngine;

namespace RedCorp.GPUI
{
    [CreateAssetMenu(menuName = "GPUI/Skins/Typography Set", fileName = "GPUITypographySet")]
    public sealed class GPUITypographySet : ScriptableObject
    {
        public TMP_FontAsset defaultFont;
        [Min(1f)] public float bodySize = 18f;
        [Min(1f)] public float headingSize = 28f;
        [Min(0f)] public float lineSpacing;
        [Min(0f)] public float characterSpacing;
        public FontStyles bodyStyle = FontStyles.Normal;
        public FontStyles headingStyle = FontStyles.Bold;
    }
}
