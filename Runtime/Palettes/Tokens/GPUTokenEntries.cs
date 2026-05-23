using System;
using TMPro;
using UnityEngine;

namespace RedCorp.GPUI
{
    [Serializable]
    public struct GPUIColorTokenEntry
    {
        public GPUIColorToken Token;
        public bool Override;
        public Color Value;
    }

    [Serializable]
    public struct GPUIFloatTokenEntry
    {
        public GPUIFloatToken Token;
        public bool Override;
        public float Value;
    }

    [Serializable]
    public struct GPUIShadowDefinition
    {
        public bool Enabled;
        public Color Color;
        public Vector2 Offset;
        public float Size;
        public float Softness;
    }

    [Serializable]
    public struct GPUIShadowTokenEntry
    {
        public GPUIShadowToken Token;
        public bool Override;
        public GPUIShadowDefinition Value;
    }

    [Serializable]
    public struct GPUITypographyDefinition
    {
        public TMP_FontAsset Font;
        public TMP_StyleSheet StyleSheet;
        public string StyleName;
        public float Size;
        public FontStyles Style;
    }

    [Serializable]
    public struct GPUITypographyTokenEntry
    {
        public GPUITypographyToken Token;
        public bool Override;
        public GPUITypographyDefinition Value;
    }

    [Serializable]
    public struct GPUICursorDefinition
    {
        public Texture2D Texture;
        public Vector2 Hotspot;
        public CursorMode Mode;
    }

    [Serializable]
    public struct GPUICursorTokenEntry
    {
        public GPUICursorToken Token;
        public bool Override;
        public GPUICursorDefinition Value;
    }
}
