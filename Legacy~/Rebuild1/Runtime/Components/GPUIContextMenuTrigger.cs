using UnityEngine;
using UnityEngine.EventSystems;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Context Menu Trigger")]
    public sealed class GPUIContextMenuTrigger : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private GPUIContextMenu menu;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (menu == null || eventData.button != PointerEventData.InputButton.Right)
                return;

            menu.ShowAt(eventData.position);
        }
    }
}
