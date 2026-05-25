using System.Collections.Generic;
using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Toggle Group")]
    public sealed class GPUToggleGroup : MonoBehaviour
    {
        [SerializeField] private bool allowSwitchOff;
        private readonly List<GPUToggle> toggles = new List<GPUToggle>(8);

        public bool AllowSwitchOff
        {
            get => allowSwitchOff;
            set => allowSwitchOff = value;
        }

        public void Register(GPUToggle toggle)
        {
            if (toggle != null && !toggles.Contains(toggle))
                toggles.Add(toggle);
        }

        public void Unregister(GPUToggle toggle)
        {
            if (toggle != null)
                toggles.Remove(toggle);
        }

        public void NotifyOn(GPUToggle active)
        {
            for (int i = 0; i < toggles.Count; i++)
            {
                GPUToggle toggle = toggles[i];
                if (toggle != null && toggle != active && toggle.IsOn)
                    toggle.SetIsOn(false, true);
            }
        }

        public bool CanSwitchOff(GPUToggle toggle)
        {
            if (allowSwitchOff)
                return true;

            for (int i = 0; i < toggles.Count; i++)
            {
                GPUToggle other = toggles[i];
                if (other != null && other != toggle && other.IsOn)
                    return true;
            }

            return false;
        }
    }
}
