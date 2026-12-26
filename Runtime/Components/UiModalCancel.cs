using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RedCorp.GPUI.Runtime
{
    /// <summary>
    /// Optional native cancel-event forwarding for a native uGUI button.
    /// Consumes the host InputSystemUIInputModule's native cancel event; no raw key polling or separate action map.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    [AddComponentMenu("Red Corp/Modular General Purpose UI Framework/Feedback/Modal Cancel")]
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
