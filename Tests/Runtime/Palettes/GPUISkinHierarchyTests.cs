using NUnit.Framework;
using UnityEngine;

namespace RedCorp.GPUI.Tests
{
    public sealed class GPUISkinHierarchyTests
    {
        [Test]
        public void ComponentSpecificSkins_CarrySharedSkinKeyIdentity()
        {
            GPUISkinKey key = ScriptableObject.CreateInstance<GPUISkinKey>();
            GPUIButtonSkin skin = ScriptableObject.CreateInstance<GPUIButtonSkin>();

            skin.SkinKey = key;

            Assert.AreSame(key, skin.SkinKey);
            Assert.IsInstanceOf<GPUISelectableSkin>(skin);
            Assert.IsInstanceOf<GPUISurfaceSkin>(skin);
        }

        [Test]
        public void SurfaceSkin_StoresCommonAppearanceData()
        {
            GPUISurfaceSkin skin = ScriptableObject.CreateInstance<GPUISurfaceSkin>();
            GPUIVisualAppearanceData data = new GPUIVisualAppearanceData
            {
                Shape = new GPUIShapeAppearance
                {
                    Radius = new GPUIFloatValue
                    {
                        Source = GPUITokenValueSource.Literal,
                        Literal = 12f
                    }
                }
            };

            skin.Appearance = data;

            Assert.AreEqual(12f, skin.Appearance.Shape.Radius.Literal);
        }
    }
}
