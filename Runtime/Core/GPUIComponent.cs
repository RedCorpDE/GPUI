using UnityEngine;
using UnityEngine.Serialization;

namespace RedCorp.GPUI
{
    public abstract class GPUIComponent : MonoBehaviour, IGPUIThemeable
    {
        [Header("Skin")]
        [FormerlySerializedAs("skin")]
        [SerializeField] private ScriptableObject skinAsset;
        [SerializeField] private bool applySkinOnEnable = true;

        [Header("Debug")]
        [SerializeField] private bool logValidation;

        public ScriptableObject SkinAsset
        {
            get => skinAsset;
            set
            {
                if (skinAsset == value)
                    return;

                skinAsset = value;
                ApplySkin();
            }
        }

        public bool ApplySkinOnEnable
        {
            get => applySkinOnEnable;
            set => applySkinOnEnable = value;
        }

        public bool LogValidation
        {
            get => logValidation;
            set => logValidation = value;
        }

        protected virtual void OnEnable()
        {
            if (applySkinOnEnable)
                ApplySkin();
        }

#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            if (!Application.isPlaying)
                ApplySkin();
        }
#endif

        public abstract void ApplySkin();

        public virtual void ApplyPalette(ScriptableObject palette)
        {
        }

        public virtual bool ValidateReferences()
        {
            return true;
        }

        protected void LogMissingReference(string fieldName)
        {
            if (logValidation)
                Debug.LogWarning($"{GetType().Name} on {name} is missing {fieldName}.", this);
        }
    }
}
