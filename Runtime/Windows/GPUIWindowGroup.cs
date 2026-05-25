using System.Collections.Generic;
using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/Windows/Window Group")]
    public sealed class GPUIWindowGroup : MonoBehaviour, IGPUIBackHandler
    {
        [SerializeField] private List<GPUIWindow> windows = new List<GPUIWindow>();
        [SerializeField] private bool hideInactiveWindows = true;
        [SerializeField] private int activeIndex = -1;

        private readonly List<int> history = new List<int>(16);

        public int ActiveIndex => activeIndex;
        public IReadOnlyList<GPUIWindow> Windows => windows;
        public bool CanHandleBack => history.Count > 1;

        public void Register(GPUIWindow window)
        {
            if (window == null || windows.Contains(window))
                return;

            windows.Add(window);
        }

        public void DiscoverSceneWindows(bool includeInactive = true)
        {
            GPUIWindow[] discovered = GetComponentsInChildren<GPUIWindow>(includeInactive);
            for (int i = 0; i < discovered.Length; i++)
            {
                Register(discovered[i]);
            }
        }

        public void Unregister(GPUIWindow window)
        {
            if (window == null)
                return;

            int index = windows.IndexOf(window);
            if (index < 0)
                return;

            windows.RemoveAt(index);
            for (int i = history.Count - 1; i >= 0; i--)
            {
                if (history[i] == index)
                    history.RemoveAt(i);
                else if (history[i] > index)
                    history[i]--;
            }

            if (activeIndex == index)
                activeIndex = -1;
            else if (activeIndex > index)
                activeIndex--;
        }

        public void Show(GPUIWindow window)
        {
            int index = windows.IndexOf(window);
            if (index >= 0)
                ShowIndex(index);
        }

        public void ShowIndex(int index)
        {
            if (index < 0 || index >= windows.Count)
                return;

            activeIndex = index;
            history.Remove(index);
            history.Add(index);

            for (int i = 0; i < windows.Count; i++)
            {
                GPUIWindow window = windows[i];
                if (window == null)
                    continue;

                if (i == index)
                    window.Show();
                else if (hideInactiveWindows)
                    window.Hide();
            }

            GPUIManager.Instance?.RegisterBackHandler(this);
        }

        public bool HandleBack()
        {
            if (!CanHandleBack)
                return false;

            history.RemoveAt(history.Count - 1);
            int previous = history[history.Count - 1];
            ShowIndex(previous);
            return true;
        }

        private void OnDisable()
        {
            GPUIManager.Instance?.UnregisterBackHandler(this);
        }
    }
}
