using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace RedCorp.GPUI.Runtime
{
    [Serializable]
    public sealed class UiTabSelectionChangedEvent : UnityEvent<string> { }

    /// <summary>
    /// Native manual-activation tabs. Owns only the explicitly registered
    /// button/indicator/panel references; no input or global navigation service.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    [AddComponentMenu("Red Corp/Modular General Purpose UI Framework/Layout/Tabs")]
    public sealed class UiTabs : MonoBehaviour
    {
        [SerializeField] private RectTransform tabBar;
        [SerializeField] private RectTransform panelHost;
        [SerializeField] private UiTab[] tabs = new UiTab[0];
        [SerializeField] private UiTab selectedTab;
        [SerializeField] private UiTabSelectionChangedEvent onSelectionChanged = new UiTabSelectionChangedEvent();

        private bool applying;
        private Coroutine focusHandoff;

        public RectTransform TabBar => tabBar;
        public RectTransform PanelHost => panelHost;
        public IReadOnlyList<UiTab> Tabs => tabs;
        public UiTab SelectedTab => selectedTab;
        public string SelectedKey => selectedTab != null ? selectedTab.Key : null;
        public UiTabSelectionChangedEvent OnSelectionChanged => onSelectionChanged;

        public bool HasValidConfiguration => ValidConfiguration(tabBar, panelHost, tabs, selectedTab);

        /// <summary>
        /// Configure a complete owned tab set. Every direct panel child is
        /// registered once, every key is unique, and no nested host is claimed.
        /// Configuration is validated before any subscriptions or state change.
        /// </summary>
        public bool TryConfigure(RectTransform bar, RectTransform panels, UiTab[] items, UiTab initial = null)
        {
            if (applying || !ValidConfiguration(bar, panels, items, initial))
                return false;

            Unbind();
            tabBar = bar;
            panelHost = panels;
            tabs = (UiTab[])items.Clone();
            selectedTab = initial != null ? initial : tabs[0];
            if (Application.IsPlaying(gameObject) && isActiveAndEnabled)
                Bind();
            ApplySelection(selectedTab, false);
            return true;
        }

        public bool TrySelect(string key)
        {
            if (key == null || !HasValidConfiguration)
                return false;
            for (int i = 0; i < tabs.Length; i++)
                if (string.Equals(tabs[i].Key, key, StringComparison.Ordinal))
                    return TrySelect(tabs[i]);
            return false;
        }

        public bool TrySelect(UiTab tab)
        {
            if (applying || !HasValidConfiguration || !Contains(tabs, tab) ||
                (Application.IsPlaying(gameObject) && (!isActiveAndEnabled || !CanSelect(tab))))
                return false;

            ApplySelection(tab, selectedTab != tab && Application.IsPlaying(gameObject));
            return true;
        }

        /// <summary>
        /// An explicit fallback when the application changes available tabs.
        /// It does not silently select a disabled or hidden tab.
        /// </summary>
        public bool TrySelectFirstAvailable()
        {
            if (!HasValidConfiguration)
                return false;

            for (int i = 0; i < tabs.Length; i++)
                if (CanSelect(tabs[i]))
                    return TrySelect(tabs[i]);
            return false;
        }

        private void OnEnable()
        {
            if (!Application.IsPlaying(gameObject) || !HasValidConfiguration)
                return;

            Bind();
            // The authored selection stays visible even if the whole host is
            // temporarily non-interactable under an ancestor CanvasGroup.
            ApplySelection(selectedTab != null ? selectedTab : tabs[0], false);
        }

        private void OnDisable()
        {
            Unbind();
            if (focusHandoff != null)
            {
                StopCoroutine(focusHandoff);
                focusHandoff = null;
            }
        }

        private void Bind()
        {
            for (int i = 0; i < tabs.Length; i++)
                tabs[i].Bind(this);
        }

        private void Unbind()
        {
            if (tabs == null)
                return;
            for (int i = 0; i < tabs.Length; i++)
                if (tabs[i] != null)
                    tabs[i].Unbind(this);
        }

        private void ApplySelection(UiTab next, bool notify)
        {
            applying = true;
            EventSystem events = Application.IsPlaying(gameObject) ? EventSystem.current : null;
            GameObject previousFocus = events != null ? events.currentSelectedGameObject : null;
            bool transferFocus = false;

            try
            {
                selectedTab = next;
                for (int i = 0; i < tabs.Length; i++)
                {
                    UiTab tab = tabs[i];
                    bool selected = tab == next;
                    if (!selected && IsInside(previousFocus, tab.Panel))
                        transferFocus = true;
                    tab.SetSelectedVisual(selected);
                    tab.Panel.gameObject.SetActive(selected);
                }
            }
            finally
            {
                applying = false;
            }

            if (focusHandoff != null)
            {
                StopCoroutine(focusHandoff);
                focusHandoff = null;
            }

            // Do not steal focus from an unrelated control or when a native
            // button already owns selection. Only transfer from a hidden panel.
            if (transferFocus && events != null && EventSystem.current == events && CanSelect(next))
            {
                if (!events.alreadySelecting)
                    TransferFocus(events, previousFocus, next);
                else if (isActiveAndEnabled)
                    focusHandoff = StartCoroutine(TransferFocusLater(events, previousFocus, next));
            }

            if (notify && isActiveAndEnabled && selectedTab == next)
                onSelectionChanged?.Invoke(next.Key);
        }

        private IEnumerator TransferFocusLater(EventSystem events, GameObject previous, UiTab next)
        {
            yield return null;
            focusHandoff = null;
            if (events != null && EventSystem.current == events && !events.alreadySelecting && selectedTab == next)
                TransferFocus(events, previous, next);
        }

        private void TransferFocus(EventSystem events, GameObject previous, UiTab next)
        {
            GameObject current = events.currentSelectedGameObject;
            if (CanSelect(next) && (current == null || current == previous))
                events.SetSelectedGameObject(next.Button.gameObject);
        }

        private static bool CanSelect(UiTab tab) => tab != null && tab.Button != null &&
            tab.Button.isActiveAndEnabled && tab.Button.IsInteractable();

        private static bool IsInside(GameObject target, RectTransform region) =>
            target != null && region != null && (target.transform == region || target.transform.IsChildOf(region));

        private bool ValidConfiguration(RectTransform bar, RectTransform panels, UiTab[] items, UiTab initial)
        {
            if (bar == null || panels == null || bar == panels || bar.parent != transform || panels.parent != transform ||
                bar.GetSiblingIndex() >= panels.GetSiblingIndex() || items == null || items.Length == 0 ||
                panels.childCount != items.Length || (initial != null && !Contains(items, initial)))
                return false;

            for (int i = 0; i < items.Length; i++)
            {
                UiTab tab = items[i];
                if (tab == null || !tab.HasValidConfiguration || !tab.CanBind(this) ||
                    !tab.transform.IsChildOf(bar) || tab.GetComponentInParent<UiTabs>(true) != this ||
                    tab.Panel.parent != panels)
                    return false;

                for (int j = 0; j < i; j++)
                    if (tab == items[j] || tab.Panel == items[j].Panel ||
                        string.Equals(tab.Key, items[j].Key, StringComparison.Ordinal))
                        return false;
            }

            return true;
        }

        private static bool Contains(UiTab[] items, UiTab item)
        {
            if (items == null || item == null)
                return false;
            for (int i = 0; i < items.Length; i++)
                if (items[i] == item)
                    return true;
            return false;
        }
    }
}
