using System;
using System.Collections.Generic;
using UnityEngine;

namespace RedCorp.GPUI
{
    [CreateAssetMenu(menuName = "GPUI/Palette", fileName = "GPUIPalette")]
    public sealed class GPUIPalette : ScriptableObject
    {
        [SerializeField] private GPUIPalette parent;
        [SerializeField] private GPUIColorTokens colors;
        [SerializeField] private GPUITypographyConfiguration typography;
        [SerializeField] private GPUIValueTokens values;
        [SerializeField] private GPUIShadowTokens shadows;
        [SerializeField] private GPUICursorConfiguration cursor;
        [SerializeField] private GPUIDefaultSkinBindings defaults = new GPUIDefaultSkinBindings();
        [SerializeField] private List<GPUISkinReplacementBinding> replacements = new List<GPUISkinReplacementBinding>();
        [SerializeField] private List<GPUIImportedRawToken> importedRawTokens = new List<GPUIImportedRawToken>();

        public GPUIPalette Parent
        {
            get => parent;
            set => parent = value;
        }

        public GPUIColorTokens Colors
        {
            get => colors;
            set => colors = value;
        }

        public GPUITypographyConfiguration Typography
        {
            get => typography;
            set => typography = value;
        }

        public GPUIValueTokens Values
        {
            get => values;
            set => values = value;
        }

        public GPUIShadowTokens Shadows
        {
            get => shadows;
            set => shadows = value;
        }

        public GPUICursorConfiguration Cursor
        {
            get => cursor;
            set => cursor = value;
        }

        public GPUIDefaultSkinBindings Defaults => defaults;
        public List<GPUISkinReplacementBinding> Replacements => replacements;
        public List<GPUIImportedRawToken> ImportedRawTokens => importedRawTokens;
    }

    [Serializable]
    public sealed class GPUIDefaultSkinBindings
    {
        [SerializeField] private List<GPUIDefaultSkinBinding> bindings = new List<GPUIDefaultSkinBinding>();

        public List<GPUIDefaultSkinBinding> Bindings => bindings;

        public bool TryGet(string defaultId, out GPUISkin skin)
        {
            for (int i = 0; i < bindings.Count; i++)
            {
                GPUIDefaultSkinBinding binding = bindings[i];
                if (binding.DefaultId == defaultId)
                {
                    skin = binding.Skin;
                    return skin != null;
                }
            }

            skin = null;
            return false;
        }
    }

    [Serializable]
    public struct GPUIDefaultSkinBinding
    {
        public string DefaultId;
        public GPUISkin Skin;
    }

    [Serializable]
    public struct GPUISkinReplacementBinding
    {
        public GPUISkinKey Key;
        public GPUISkin Skin;
    }

    [Serializable]
    public struct GPUIImportedRawToken
    {
        public string Source;
        public string Name;
        public string Value;
    }
}
