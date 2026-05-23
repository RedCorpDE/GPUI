using System.Collections.Generic;
using UnityEngine;

namespace RedCorp.GPUI
{
    [CreateAssetMenu(menuName = "GPUI/Palette/Color Tokens", fileName = "GPUIColorTokens")]
    public sealed class GPUIColorTokens : ScriptableObject
    {
        [SerializeField] private List<GPUIColorTokenEntry> colors = new List<GPUIColorTokenEntry>();

        public List<GPUIColorTokenEntry> Colors => colors;

        public bool TryGet(GPUIColorToken token, out Color value)
        {
            for (int i = 0; i < colors.Count; i++)
            {
                GPUIColorTokenEntry entry = colors[i];
                if (entry.Token == token && entry.Override)
                {
                    value = entry.Value;
                    return true;
                }
            }

            value = default;
            return false;
        }
    }

    [CreateAssetMenu(menuName = "GPUI/Palette/Value Tokens", fileName = "GPUIValueTokens")]
    public sealed class GPUIValueTokens : ScriptableObject
    {
        [SerializeField] private List<GPUIFloatTokenEntry> values = new List<GPUIFloatTokenEntry>();

        public List<GPUIFloatTokenEntry> Values => values;

        public bool TryGet(GPUIFloatToken token, out float value)
        {
            for (int i = 0; i < values.Count; i++)
            {
                GPUIFloatTokenEntry entry = values[i];
                if (entry.Token == token && entry.Override)
                {
                    value = entry.Value;
                    return true;
                }
            }

            value = default;
            return false;
        }
    }

    [CreateAssetMenu(menuName = "GPUI/Palette/Shadow Tokens", fileName = "GPUIShadowTokens")]
    public sealed class GPUIShadowTokens : ScriptableObject
    {
        [SerializeField] private List<GPUIShadowTokenEntry> shadows = new List<GPUIShadowTokenEntry>();

        public List<GPUIShadowTokenEntry> Shadows => shadows;

        public bool TryGet(GPUIShadowToken token, out GPUIShadowDefinition value)
        {
            for (int i = 0; i < shadows.Count; i++)
            {
                GPUIShadowTokenEntry entry = shadows[i];
                if (entry.Token == token && entry.Override)
                {
                    value = entry.Value;
                    return true;
                }
            }

            value = default;
            return false;
        }
    }

    [CreateAssetMenu(menuName = "GPUI/Palette/Typography Configuration", fileName = "GPUITypographyConfiguration")]
    public sealed class GPUITypographyConfiguration : ScriptableObject
    {
        [SerializeField] private List<GPUITypographyTokenEntry> typography = new List<GPUITypographyTokenEntry>();

        public List<GPUITypographyTokenEntry> Typography => typography;

        public bool TryGet(GPUITypographyToken token, out GPUITypographyDefinition value)
        {
            for (int i = 0; i < typography.Count; i++)
            {
                GPUITypographyTokenEntry entry = typography[i];
                if (entry.Token == token && entry.Override)
                {
                    value = entry.Value;
                    return true;
                }
            }

            value = default;
            return false;
        }
    }

    [CreateAssetMenu(menuName = "GPUI/Palette/Cursor Configuration", fileName = "GPUICursorConfiguration")]
    public sealed class GPUICursorConfiguration : ScriptableObject
    {
        [SerializeField] private List<GPUICursorTokenEntry> cursors = new List<GPUICursorTokenEntry>();

        public List<GPUICursorTokenEntry> Cursors => cursors;

        public bool TryGet(GPUICursorToken token, out GPUICursorDefinition value)
        {
            for (int i = 0; i < cursors.Count; i++)
            {
                GPUICursorTokenEntry entry = cursors[i];
                if (entry.Token == token && entry.Override)
                {
                    value = entry.Value;
                    return true;
                }
            }

            value = default;
            return false;
        }
    }
}
