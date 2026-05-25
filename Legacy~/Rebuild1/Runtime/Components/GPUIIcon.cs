using UnityEngine;
using UnityEngine.UI;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Icon")]
    public sealed class GPUIIcon : GPUIComponent
    {
        [SerializeField] private Graphic graphic;
        [SerializeField] private Color color = Color.white;

        private void Reset()
        {
            graphic = GetComponent<Graphic>();
        }

        public override void ApplySkin()
        {
            if (graphic == null)
                graphic = GetComponent<Graphic>();
            if (graphic != null)
                graphic.color = color;
        }
    }
}
