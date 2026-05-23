using NUnit.Framework;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUIPaletteResolverTests
    {
        [Test]
        public void ColorResolution_UsesChildOverrideBeforeParent()
        {
            GPUIPalette parent = ScriptableObject.CreateInstance<GPUIPalette>();
            GPUIPalette child = ScriptableObject.CreateInstance<GPUIPalette>();
            GPUIColorTokens parentColors = ScriptableObject.CreateInstance<GPUIColorTokens>();
            GPUIColorTokens childColors = ScriptableObject.CreateInstance<GPUIColorTokens>();

            parentColors.Colors.Add(new GPUIColorTokenEntry
            {
                Token = GPUIColorToken.Primary,
                Override = true,
                Value = Color.red
            });
            childColors.Colors.Add(new GPUIColorTokenEntry
            {
                Token = GPUIColorToken.Primary,
                Override = true,
                Value = Color.green
            });

            parent.Colors = parentColors;
            child.Parent = parent;
            child.Colors = childColors;

            Assert.IsTrue(GPUIPaletteResolver.TryResolveColor(child, GPUIColorToken.Primary, out Color value));
            Assert.AreEqual(Color.green, value);
        }

        [Test]
        public void ColorResolution_FallsBackToParentWhenChildMissing()
        {
            GPUIPalette parent = ScriptableObject.CreateInstance<GPUIPalette>();
            GPUIPalette child = ScriptableObject.CreateInstance<GPUIPalette>();
            GPUIColorTokens parentColors = ScriptableObject.CreateInstance<GPUIColorTokens>();

            parentColors.Colors.Add(new GPUIColorTokenEntry
            {
                Token = GPUIColorToken.SurfaceRaised,
                Override = true,
                Value = Color.blue
            });

            parent.Colors = parentColors;
            child.Parent = parent;

            Assert.IsTrue(GPUIPaletteResolver.TryResolveColor(child, GPUIColorToken.SurfaceRaised, out Color value));
            Assert.AreEqual(Color.blue, value);
        }

        [Test]
        public void ResolveExplicitSkin_UsesPaletteReplacementWithoutMutatingAuthoredSkin()
        {
            GPUIPalette palette = ScriptableObject.CreateInstance<GPUIPalette>();
            GPUISkinKey key = ScriptableObject.CreateInstance<GPUISkinKey>();
            TestSkin authoredSkin = ScriptableObject.CreateInstance<TestSkin>();
            TestSkin replacementSkin = ScriptableObject.CreateInstance<TestSkin>();

            authoredSkin.SkinKey = key;
            palette.Replacements.Add(new GPUISkinReplacementBinding
            {
                Key = key,
                Skin = replacementSkin
            });

            GPUISkin resolved = GPUIPaletteResolver.ResolveExplicitSkin(palette, authoredSkin);

            Assert.AreSame(replacementSkin, resolved);
            Assert.AreSame(key, authoredSkin.SkinKey);
        }

        [Test]
        public void DefaultSkinResolution_UsesParentBinding()
        {
            GPUIPalette parent = ScriptableObject.CreateInstance<GPUIPalette>();
            GPUIPalette child = ScriptableObject.CreateInstance<GPUIPalette>();
            TestSkin defaultSkin = ScriptableObject.CreateInstance<TestSkin>();

            parent.Defaults.Bindings.Add(new GPUIDefaultSkinBinding
            {
                DefaultId = "Button.Default",
                Skin = defaultSkin
            });
            child.Parent = parent;

            Assert.IsTrue(GPUIPaletteResolver.TryResolveDefaultSkin(child, "Button.Default", out GPUISkin resolved));
            Assert.AreSame(defaultSkin, resolved);
        }

        [Test]
        public void Resolution_StopsOnParentCycles()
        {
            GPUIPalette first = ScriptableObject.CreateInstance<GPUIPalette>();
            GPUIPalette second = ScriptableObject.CreateInstance<GPUIPalette>();
            first.Parent = second;
            second.Parent = first;

            Assert.IsFalse(GPUIPaletteResolver.TryResolveFloat(first, GPUIFloatToken.SpacingM, out _));
        }

        private sealed class TestSkin : GPUISkin
        {
        }
    }
}
