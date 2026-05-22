using System.Collections.Generic;
using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Navigation/Modal Stack")]
    public sealed class GPUIModalStack : MonoBehaviour
    {
        private readonly Stack<MonoBehaviour> modals = new Stack<MonoBehaviour>(4);

        public int Count => modals.Count;

        public void Show(MonoBehaviour modal)
        {
            if (modal == null)
                return;

            if (modal is GPUIWindow window)
                window.Open();
            else
                modal.gameObject.SetActive(true);
            modals.Push(modal);
        }

        public bool CloseTop()
        {
            if (modals.Count == 0)
                return false;

            MonoBehaviour modal = modals.Pop();
            if (modal != null)
            {
                if (modal is GPUIWindow window)
                    window.Close();
                else
                    modal.gameObject.SetActive(false);
            }

            return true;
        }

        public void CloseAll()
        {
            while (CloseTop())
            {
            }
        }

        public void Show(GPUIWindow modal)
        {
            if (modal == null)
                return;

            modal.Open();
            modals.Push(modal);
        }

        public bool Contains(MonoBehaviour modal)
        {
            return modal != null && modals.Contains(modal);
        }
    }
}
