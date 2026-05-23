using System;
using UnityEngine;

namespace RedCorp.GPUI
{
    public enum GPUITokenValueSource
    {
        Literal,
        PaletteToken
    }

    [Serializable]
    public struct GPUIColorValue
    {
        public GPUITokenValueSource Source;
        public GPUIColorToken Token;
        public Color Literal;

        public Color Resolve(GPUIPalette palette)
        {
            if (Source == GPUITokenValueSource.PaletteToken &&
                GPUIPaletteResolver.TryResolveColor(palette, Token, out Color value))
                return value;

            return Literal;
        }
    }

    [Serializable]
    public struct GPUIFloatValue
    {
        public GPUITokenValueSource Source;
        public GPUIFloatToken Token;
        public float Literal;

        public float Resolve(GPUIPalette palette)
        {
            if (Source == GPUITokenValueSource.PaletteToken &&
                GPUIPaletteResolver.TryResolveFloat(palette, Token, out float value))
                return value;

            return Literal;
        }
    }

    [Serializable]
    public struct GPUIPaddingValue
    {
        public GPUITokenValueSource Source;
        public GPUIFloatToken Token;
        public RectOffset Literal;

        public RectOffset Resolve(GPUIPalette palette)
        {
            if (Source == GPUITokenValueSource.PaletteToken &&
                GPUIPaletteResolver.TryResolveFloat(palette, Token, out float value))
            {
                int rounded = Mathf.RoundToInt(value);
                return new RectOffset(rounded, rounded, rounded, rounded);
            }

            return Literal;
        }
    }
}
