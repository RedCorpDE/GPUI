#if GPUI_HAS_INPUT_SYSTEM
using UnityEngine;
using UnityEngine.InputSystem;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(GPUIBackHandler))]
    [AddComponentMenu("GPUI/Optional/Input System Back Handler")]
    public sealed class GPUIInputSystemBackHandler : MonoBehaviour
    {
        [SerializeField] private GPUIBackHandler backHandler;
        [SerializeField] private InputActionReference backAction;

        private void Reset()
        {
            backHandler = GetComponent<GPUIBackHandler>();
        }

        private void OnEnable()
        {
            if (backAction != null && backAction.action != null)
            {
                backAction.action.performed += HandleBackPerformed;
                backAction.action.Enable();
            }
        }

        private void OnDisable()
        {
            if (backAction != null && backAction.action != null)
                backAction.action.performed -= HandleBackPerformed;
        }

        private void HandleBackPerformed(InputAction.CallbackContext context)
        {
            if (backHandler == null)
                backHandler = GetComponent<GPUIBackHandler>();
            if (backHandler != null)
                backHandler.CloseTopOrBack();
        }
    }
}
#endif
