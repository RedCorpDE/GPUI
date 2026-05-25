using UnityEngine;
using UnityEngine.InputSystem;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Optional/Input System Back Bridge")]
    public sealed class GPUIInputSystemBackBridge : MonoBehaviour
    {
        [SerializeField] private InputActionReference backAction;
        [SerializeField] private bool enableActionWhileActive = true;
        [SerializeField] private bool consumeWhenUnhandled;

        public InputActionReference BackAction
        {
            get => backAction;
            set
            {
                if (backAction == value)
                    return;

                Unsubscribe();
                backAction = value;
                Subscribe();
            }
        }

        public bool EnableActionWhileActive
        {
            get => enableActionWhileActive;
            set => enableActionWhileActive = value;
        }

        public bool ConsumeWhenUnhandled
        {
            get => consumeWhenUnhandled;
            set => consumeWhenUnhandled = value;
        }

        public bool TriggerBack()
        {
            GPUIManager manager = GPUIManager.Instance;
            bool handled = manager != null && manager.HandleBack();
            return handled || consumeWhenUnhandled;
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void Subscribe()
        {
            InputAction action = backAction != null ? backAction.action : null;
            if (action == null)
                return;

            action.performed -= OnBackPerformed;
            action.performed += OnBackPerformed;
            if (enableActionWhileActive && !action.enabled)
                action.Enable();
        }

        private void Unsubscribe()
        {
            InputAction action = backAction != null ? backAction.action : null;
            if (action == null)
                return;

            action.performed -= OnBackPerformed;
            if (enableActionWhileActive && action.enabled)
                action.Disable();
        }

        private void OnBackPerformed(InputAction.CallbackContext context)
        {
            TriggerBack();
        }
    }
}
