using UnityEngine;
using UnityEngine.Events;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Palette Controller")]
    public sealed class GPUIPaletteController : MonoBehaviour
    {
        [SerializeField] private ScriptableObject activePalette;
        [SerializeField] private bool applyToChildrenOnEnable = true;
        [SerializeField] private UnityEvent onPaletteChanged = new UnityEvent();

        public ScriptableObject ActivePalette => activePalette;
        public UnityEvent OnPaletteChanged => onPaletteChanged;

        private void OnEnable()
        {
            if (applyToChildrenOnEnable && activePalette != null)
                ApplyPalette(activePalette);
        }

        public void ApplyPalette(ScriptableObject palette)
        {
            if (activePalette == palette)
            {
                ApplyPaletteToChildren();
                return;
            }

            activePalette = palette;
            ApplyPaletteToChildren();
            onPaletteChanged.Invoke();
        }

        public void ApplyPaletteToChildren()
        {
            MonoBehaviour[] behaviours = GetComponentsInChildren<MonoBehaviour>(true);
            for (int i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is IGPUIThemeable themeable)
                    themeable.ApplyPalette(activePalette);
            }
        }
    }
}
