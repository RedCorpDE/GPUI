using System;
using UnityEngine.EventSystems;

namespace RedCorp.GPUI.Tests.Player
{
    // Test-only hook into actual Unity lifecycle messages.
    public sealed class GPUIReentrantLifecycleProbe : UIBehaviour
    {
        public Action GroupChanged;
        public Action Disabled;

        protected override void OnCanvasGroupChanged()
        {
            base.OnCanvasGroupChanged();
            GroupChanged?.Invoke();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Disabled?.Invoke();
        }
    }
}
