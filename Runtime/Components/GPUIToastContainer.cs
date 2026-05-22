using System.Collections.Generic;
using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Toast Container")]
    public sealed class GPUIToastContainer : MonoBehaviour
    {
        [SerializeField] private GPUIToast toastPrefab;
        [SerializeField] private Transform toastParent;
        [Min(1)]
        [SerializeField] private int maxVisibleToasts = 5;

        private readonly List<GPUIToast> activeToasts = new List<GPUIToast>(8);

        private void Reset()
        {
            toastParent = transform;
        }

        public GPUIToast Show(string message)
        {
            return Show(message, -1f);
        }

        public GPUIToast Show(string message, float duration)
        {
            if (toastPrefab == null)
                return null;

            Transform parent = toastParent != null ? toastParent : transform;
            GPUIToast toast = Instantiate(toastPrefab, parent);
            activeToasts.Add(toast);
            TrimToMaxVisible();
            if (duration > 0f)
                toast.Show(message, duration);
            else
                toast.Show(message);
            return toast;
        }

        public void Clear()
        {
            for (int i = activeToasts.Count - 1; i >= 0; i--)
            {
                if (activeToasts[i] != null)
                    Destroy(activeToasts[i].gameObject);
            }
            activeToasts.Clear();
        }

        private void TrimToMaxVisible()
        {
            for (int i = activeToasts.Count - 1; i >= 0; i--)
            {
                if (activeToasts[i] == null)
                    activeToasts.RemoveAt(i);
            }

            while (activeToasts.Count > maxVisibleToasts)
            {
                GPUIToast oldest = activeToasts[0];
                activeToasts.RemoveAt(0);
                if (oldest != null)
                    Destroy(oldest.gameObject);
            }
        }
    }
}
