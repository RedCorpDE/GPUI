using UnityEngine;
using UnityEngine.EventSystems;

namespace RedCorp.GPUI.Runtime
{
    /// <summary>
    /// Optional native cancel-event forwarding for a discrete GPUI button.
    /// No keyboard polling or Input System dependency.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(UiButton))]
    [AddComponentMenu("RedCorp GPUI/Feedback/Modal Cancel")]
    public sealed class UiModalCancel : MonoBehaviour, ICancelHandler
    {
        [SerializeField] private UiModal modal;

        public bool TryConfigure(UiModal owner)
        {
            if (owner == null || owner.Overlay == null || !transform.IsChildOf(owner.Overlay))
                return false;
            modal = owner;
            return true;
        }

        public void OnCancel(BaseEventData eventData)
        {
            if (modal != null && modal.IsOpen && modal.Overlay != null && transform.IsChildOf(modal.Overlay))
            {
                eventData.Use();
                modal.Close();
            }
        }
    }
}
