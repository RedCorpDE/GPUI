using System.Collections.Generic;
using UnityEngine;

namespace RedCorp.GPUI
{
    public static class GPUIPaletteResolver
    {
        public static bool TryResolveColor(GPUIPalette palette, GPUIColorToken token, out Color value)
        {
            HashSet<GPUIPalette> visited = null;
            while (TryVisit(ref palette, ref visited))
            {
                if (palette.Colors != null && palette.Colors.TryGet(token, out value))
                    return true;

                palette = palette.Parent;
            }

            value = default;
            return false;
        }

        public static bool TryResolveFloat(GPUIPalette palette, GPUIFloatToken token, out float value)
        {
            HashSet<GPUIPalette> visited = null;
            while (TryVisit(ref palette, ref visited))
            {
                if (palette.Values != null && palette.Values.TryGet(token, out value))
                    return true;

                palette = palette.Parent;
            }

            value = default;
            return false;
        }

        public static bool TryResolveShadow(GPUIPalette palette, GPUIShadowToken token, out GPUIShadowDefinition value)
        {
            HashSet<GPUIPalette> visited = null;
            while (TryVisit(ref palette, ref visited))
            {
                if (palette.Shadows != null && palette.Shadows.TryGet(token, out value))
                    return true;

                palette = palette.Parent;
            }

            value = default;
            return false;
        }

        public static bool TryResolveTypography(GPUIPalette palette, GPUITypographyToken token, out GPUITypographyDefinition value)
        {
            HashSet<GPUIPalette> visited = null;
            while (TryVisit(ref palette, ref visited))
            {
                if (palette.Typography != null && palette.Typography.TryGet(token, out value))
                    return true;

                palette = palette.Parent;
            }

            value = default;
            return false;
        }

        public static bool TryResolveCursor(GPUIPalette palette, GPUICursorToken token, out GPUICursorDefinition value)
        {
            HashSet<GPUIPalette> visited = null;
            while (TryVisit(ref palette, ref visited))
            {
                if (palette.Cursor != null && palette.Cursor.TryGet(token, out value))
                    return true;

                palette = palette.Parent;
            }

            value = default;
            return false;
        }

        public static bool TryResolveDefaultSkin(GPUIPalette palette, string defaultId, out GPUISkin skin)
        {
            HashSet<GPUIPalette> visited = null;
            while (TryVisit(ref palette, ref visited))
            {
                if (palette.Defaults != null && palette.Defaults.TryGet(defaultId, out skin))
                    return true;

                palette = palette.Parent;
            }

            skin = null;
            return false;
        }

        public static bool TryResolveReplacementSkin(GPUIPalette palette, GPUISkinKey key, out GPUISkin skin)
        {
            HashSet<GPUIPalette> visited = null;
            while (TryVisit(ref palette, ref visited))
            {
                List<GPUISkinReplacementBinding> replacements = palette.Replacements;
                for (int i = 0; i < replacements.Count; i++)
                {
                    GPUISkinReplacementBinding binding = replacements[i];
                    if (binding.Key == key)
                    {
                        skin = binding.Skin;
                        return skin != null;
                    }
                }

                palette = palette.Parent;
            }

            skin = null;
            return false;
        }

        public static GPUISkin ResolveExplicitSkin(GPUIPalette palette, GPUISkin authoredSkin)
        {
            if (authoredSkin == null)
                return null;

            GPUISkinKey key = authoredSkin.SkinKey;
            if (key != null && TryResolveReplacementSkin(palette, key, out GPUISkin replacement))
                return replacement;

            return authoredSkin;
        }

        private static bool TryVisit(ref GPUIPalette palette, ref HashSet<GPUIPalette> visited)
        {
            if (palette == null)
                return false;

            if (visited == null)
                visited = new HashSet<GPUIPalette>();

            return visited.Add(palette);
        }
    }
}
