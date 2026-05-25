using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Canvas Root")]
    public sealed class GPUICanvasRoot : MonoBehaviour
    {
        [SerializeField] private GPUIPaletteController paletteController;

        public GPUIPaletteController PaletteController => paletteController;

        private void Reset()
        {
            paletteController = GetComponent<GPUIPaletteController>();
        }
    }
}
