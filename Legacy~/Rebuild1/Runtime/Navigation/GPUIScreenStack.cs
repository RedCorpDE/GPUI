using System.Collections.Generic;
using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Navigation/Screen Stack")]
    public sealed class GPUIScreenStack : MonoBehaviour
    {
        [SerializeField] private GPUIScreen initialScreen;
        private readonly Stack<GPUIScreen> stack = new Stack<GPUIScreen>(8);

        public int Count => stack.Count;
        public GPUIScreen Current => stack.Count > 0 ? stack.Peek() : null;

        private void Start()
        {
            if (initialScreen != null && stack.Count == 0)
                Open(initialScreen);
        }

        public void Open(GPUIScreen screen)
        {
            if (screen == null)
                return;

            if (stack.Count > 0 && stack.Peek() == screen)
                return;

            if (stack.Count > 0)
                stack.Peek().Close();

            stack.Push(screen);
            screen.Open();
        }

        public bool Back()
        {
            if (stack.Count <= 1)
                return false;

            GPUIScreen top = stack.Pop();
            top.Close();
            stack.Peek().Open();
            return true;
        }

        public void CloseAll()
        {
            while (stack.Count > 0)
                stack.Pop().Close();
        }
    }
}
