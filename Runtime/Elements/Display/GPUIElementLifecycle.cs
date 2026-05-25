namespace RedCorp.GPUI
{
    public static class GPUIElementLifecycle
    {
        public static void RegisterOrRefresh(IGPUIElement element)
        {
            GPUIManager manager = GPUIManager.Instance;
            if (manager != null)
            {
                manager.Register(element);
                return;
            }

            GPUIElementExtensions.Register(element);
            element.RefreshAppearance(null);
            GPUIElementExtensions.DispatchAppearanceApplied(element);
        }

        public static void Unregister(IGPUIElement element)
        {
            GPUIManager manager = GPUIManager.Instance;
            if (manager != null)
                manager.Unregister(element);
            else
                GPUIElementExtensions.Unregister(element);
        }
    }
}
