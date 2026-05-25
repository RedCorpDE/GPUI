using System.Collections.Generic;
using UnityEngine;

namespace RedCorp.GPUI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("GPUI/GPUI Manager")]
    public sealed class GPUIManager : MonoBehaviour
    {
        private static GPUIManager instance;

        [SerializeField] private GPUIPalette activePalette;
        [SerializeField] private GPUICursorToken activeCursorToken = GPUICursorToken.Default;

        private readonly List<IGPUIElement> elements = new List<IGPUIElement>(128);
        private readonly List<IGPUIBackHandler> backHandlers = new List<IGPUIBackHandler>(16);

        public static GPUIManager Instance => instance;
        public int RegisteredElementCount => elements.Count;
        public int RegisteredBackHandlerCount => backHandlers.Count;
        public GPUICursorToken ActiveCursorToken => activeCursorToken;

        public GPUIPalette ActivePalette
        {
            get => activePalette;
            set => SetPalette(value);
        }

        public void SetPalette(GPUIPalette palette)
        {
            if (activePalette == palette)
                return;

            activePalette = palette;
            RefreshRegisteredElements();
        }

        public void Register(IGPUIElement element)
        {
            if (element == null || elements.Contains(element))
                return;

            elements.Add(element);
            GPUIElementExtensions.Register(element);
            element.RefreshAppearance(activePalette);
            GPUIElementExtensions.DispatchAppearanceApplied(element);
        }

        public void Unregister(IGPUIElement element)
        {
            if (element == null)
                return;

            elements.Remove(element);
            GPUIElementExtensions.Unregister(element);
        }

        public void RefreshRegisteredElements()
        {
            for (int i = elements.Count - 1; i >= 0; i--)
            {
                IGPUIElement element = elements[i];
                if (IsDestroyed(element))
                {
                    elements.RemoveAt(i);
                    continue;
                }

                element.RefreshAppearance(activePalette);
                GPUIElementExtensions.DispatchAppearanceApplied(element);
            }
        }

        public void DiscoverSceneElements(bool includeInactive = true)
        {
            FindObjectsInactive inactive = includeInactive ? FindObjectsInactive.Include : FindObjectsInactive.Exclude;
            MonoBehaviour[] behaviours = FindObjectsByType<MonoBehaviour>(inactive, FindObjectsSortMode.None);
            for (int i = 0; i < behaviours.Length; i++)
            {
                MonoBehaviour behaviour = behaviours[i];
                if (behaviour is IGPUIElement element)
                    Register(element);

                if (behaviour is IGPUIBackHandler backHandler)
                    RegisterBackHandler(backHandler);
            }
        }

        public bool ApplyCursor(GPUICursorToken token)
        {
            activeCursorToken = token;
            if (!GPUIPaletteResolver.TryResolveCursor(activePalette, token, out GPUICursorDefinition cursor))
            {
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
                return false;
            }

            Cursor.SetCursor(cursor.Texture, cursor.Hotspot, cursor.Mode);
            return true;
        }

        public void RegisterBackHandler(IGPUIBackHandler handler)
        {
            if (handler == null)
                return;

            backHandlers.Remove(handler);
            backHandlers.Add(handler);
        }

        public void UnregisterBackHandler(IGPUIBackHandler handler)
        {
            if (handler == null)
                return;

            backHandlers.Remove(handler);
        }

        public bool HandleBack()
        {
            for (int i = backHandlers.Count - 1; i >= 0; i--)
            {
                IGPUIBackHandler handler = backHandlers[i];
                if (handler == null || !handler.CanHandleBack)
                {
                    backHandlers.RemoveAt(i);
                    continue;
                }

                if (handler.HandleBack())
                    return true;
            }

            return false;
        }

        private void OnEnable()
        {
            if (instance == null)
                instance = this;
        }

        private void OnDisable()
        {
            if (instance == this)
                instance = null;
        }

        private static bool IsDestroyed(IGPUIElement element)
        {
            Object unityObject = element as Object;
            return !ReferenceEquals(unityObject, null) && unityObject == null;
        }
    }
}
