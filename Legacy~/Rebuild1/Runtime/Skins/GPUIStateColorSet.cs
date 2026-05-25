using UnityEngine;

namespace RedCorp.GPUI
{
    [System.Serializable]
    public struct GPUIStateColorSet
    {
        public Color normal;
        public Color hover;
        public Color pressed;
        public Color selected;
        public Color focused;
        public Color disabled;
        public Color loading;
        public Color error;
        public Color success;
        public Color warning;

        public static GPUIStateColorSet White()
        {
            return new GPUIStateColorSet
            {
                normal = Color.white,
                hover = new Color(0.92f, 0.95f, 1f, 1f),
                pressed = new Color(0.78f, 0.84f, 0.94f, 1f),
                selected = new Color(0.84f, 0.9f, 1f, 1f),
                focused = new Color(0.84f, 0.9f, 1f, 1f),
                disabled = new Color(0.7f, 0.7f, 0.7f, 0.65f),
                loading = new Color(0.7f, 0.84f, 1f, 1f),
                error = new Color(0.95f, 0.23f, 0.22f, 1f),
                success = new Color(0.22f, 0.72f, 0.42f, 1f),
                warning = new Color(0.95f, 0.68f, 0.2f, 1f)
            };
        }

        public Color Evaluate(GPUIState state)
        {
            switch (state)
            {
                case GPUIState.Hover:
                    return hover;
                case GPUIState.Pressed:
                    return pressed;
                case GPUIState.Selected:
                    return selected;
                case GPUIState.Focused:
                    return focused;
                case GPUIState.Disabled:
                    return disabled;
                case GPUIState.Loading:
                    return loading;
                case GPUIState.Error:
                    return error;
                case GPUIState.Success:
                    return success;
                case GPUIState.Warning:
                    return warning;
                default:
                    return normal;
            }
        }
    }
}
