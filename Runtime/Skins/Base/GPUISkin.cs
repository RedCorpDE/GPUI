using UnityEngine;

namespace RedCorp.GPUI
{
    public abstract class GPUISkin : ScriptableObject
    {
        [SerializeField] private GPUISkinKey skinKey;

        public GPUISkinKey SkinKey
        {
            get => skinKey;
            set => skinKey = value;
        }
    }
}
