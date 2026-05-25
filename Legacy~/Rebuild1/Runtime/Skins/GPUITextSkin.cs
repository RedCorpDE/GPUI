using TMPro;
using UnityEngine;

namespace RedCorp.GPUI
{
    [CreateAssetMenu(menuName = "GPUI/Skins/Text Skin", fileName = "GPUITextSkin")]
    public sealed class GPUITextSkin : ScriptableObject
    {
        public GPUITypographySet typography;
        public TMP_FontAsset fontOverride;
        public Color color = Color.white;
        [Min(1f)] public float size = 18f;
        public FontStyles style = FontStyles.Normal;
        public TextAlignmentOptions alignment = TextAlignmentOptions.Center;
    }
}
