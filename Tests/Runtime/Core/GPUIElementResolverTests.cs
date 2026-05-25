using NUnit.Framework;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUIElementResolverTests
    {
        [Test]
        public void ResolveSkin_UsesLocalAppearanceWhenNoManagerPaletteOrSkinExists()
        {
            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(
                null,
                null,
                true,
                GPUIDefaultSkinIds.Button);

            Assert.AreEqual(GPUIElementSkinSource.LocalAppearance, resolution.Source);
            Assert.IsFalse(resolution.HasSkin);
        }

        [Test]
        public void ResolveSkin_UsesExplicitSkinWithoutPalette()
        {
            TestSkin explicitSkin = ScriptableObject.CreateInstance<TestSkin>();

            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(
                null,
                explicitSkin,
                true,
                GPUIDefaultSkinIds.Button);

            Assert.AreEqual(GPUIElementSkinSource.ExplicitSkin, resolution.Source);
            Assert.AreSame(explicitSkin, resolution.Skin);
        }

        [Test]
        public void ResolveSkin_UsesPaletteReplacementForExplicitSkinKey()
        {
            GPUIPalette palette = ScriptableObject.CreateInstance<GPUIPalette>();
            GPUISkinKey key = ScriptableObject.CreateInstance<GPUISkinKey>();
            TestSkin explicitSkin = ScriptableObject.CreateInstance<TestSkin>();
            TestSkin replacementSkin = ScriptableObject.CreateInstance<TestSkin>();
            explicitSkin.SkinKey = key;

            palette.Replacements.Add(new GPUISkinReplacementBinding
            {
                Key = key,
                Skin = replacementSkin
            });

            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(
                palette,
                explicitSkin,
                false,
                GPUIDefaultSkinIds.Button);

            Assert.AreEqual(GPUIElementSkinSource.PaletteReplacementSkin, resolution.Source);
            Assert.AreSame(replacementSkin, resolution.Skin);
            Assert.AreSame(key, explicitSkin.SkinKey);
        }

        [Test]
        public void ResolveSkin_UsesPaletteDefaultWhenOptedInAndUnset()
        {
            GPUIPalette palette = ScriptableObject.CreateInstance<GPUIPalette>();
            TestSkin defaultSkin = ScriptableObject.CreateInstance<TestSkin>();
            palette.Defaults.Bindings.Add(new GPUIDefaultSkinBinding
            {
                DefaultId = GPUIDefaultSkinIds.Button,
                Skin = defaultSkin
            });

            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(
                palette,
                null,
                true,
                GPUIDefaultSkinIds.Button);

            Assert.AreEqual(GPUIElementSkinSource.PaletteDefaultSkin, resolution.Source);
            Assert.AreSame(defaultSkin, resolution.Skin);
        }

        [Test]
        public void ResolveSkin_IgnoresPaletteDefaultWhenElementDidNotOptIn()
        {
            GPUIPalette palette = ScriptableObject.CreateInstance<GPUIPalette>();
            TestSkin defaultSkin = ScriptableObject.CreateInstance<TestSkin>();
            palette.Defaults.Bindings.Add(new GPUIDefaultSkinBinding
            {
                DefaultId = GPUIDefaultSkinIds.Button,
                Skin = defaultSkin
            });

            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(
                palette,
                null,
                false,
                GPUIDefaultSkinIds.Button);

            Assert.AreEqual(GPUIElementSkinSource.LocalAppearance, resolution.Source);
            Assert.IsNull(resolution.Skin);
        }

        [Test]
        public void ResolveSkin_ReadsElementContract()
        {
            TestSkin defaultSkin = ScriptableObject.CreateInstance<TestSkin>();
            GPUIPalette palette = ScriptableObject.CreateInstance<GPUIPalette>();
            palette.Defaults.Bindings.Add(new GPUIDefaultSkinBinding
            {
                DefaultId = GPUIDefaultSkinIds.Text,
                Skin = defaultSkin
            });

            TestElement element = new TestElement
            {
                UseDefault = true,
                DefaultId = GPUIDefaultSkinIds.Text
            };

            GPUIElementSkinResolution resolution = GPUIElementResolver.ResolveSkin(palette, element);

            Assert.AreEqual(GPUIElementSkinSource.PaletteDefaultSkin, resolution.Source);
            Assert.AreSame(defaultSkin, resolution.Skin);
        }

        private sealed class TestSkin : GPUISkin
        {
        }

        private sealed class TestElement : IGPUIElement
        {
            public GPUISkin AssignedSkin;
            public bool UseDefault;
            public string DefaultId;

            public GPUISkin Skin => AssignedSkin;
            public bool UsePaletteDefaultSkinWhenUnset => UseDefault;
            public string PaletteDefaultSkinId => DefaultId;

            public void RefreshAppearance(GPUIPalette palette)
            {
            }
        }
    }
}
