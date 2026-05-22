using UnityEngine;
using UnityEngine.Events;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Navigation/Screen")]
    public sealed class GPUIScreen : MonoBehaviour
    {
        [SerializeField] private UnityEvent onOpened = new UnityEvent();
        [SerializeField] private UnityEvent onClosed = new UnityEvent();

        public void Open()
        {
            gameObject.SetActive(true);
            onOpened.Invoke();
        }

        public void Close()
        {
            gameObject.SetActive(false);
            onClosed.Invoke();
        }
    }
}
