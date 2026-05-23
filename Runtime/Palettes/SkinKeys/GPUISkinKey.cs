using UnityEngine;

namespace RedCorp.GPUI
{
    [CreateAssetMenu(menuName = "GPUI/Skin Key", fileName = "GPUISkinKey")]
    public sealed class GPUISkinKey : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private string category;
        [TextArea]
        [SerializeField] private string description;

        public string DisplayName
        {
            get => displayName;
            set => displayName = value;
        }

        public string Category
        {
            get => category;
            set => category = value;
        }

        public string Description
        {
            get => description;
            set => description = value;
        }
    }
}
