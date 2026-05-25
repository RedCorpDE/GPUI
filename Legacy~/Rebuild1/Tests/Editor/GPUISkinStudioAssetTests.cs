using NUnit.Framework;
using RedCorp.GPUI.Editor;
using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Tests.Editor
{
    public sealed class GPUISkinStudioAssetTests
    {
        private const string Root = "Assets/GPUI_SkinStudio_Tests";

        [TearDown]
        public void TearDown()
        {
            if (AssetDatabase.IsValidFolder(Root))
                AssetDatabase.DeleteAsset(Root);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        [Test]
        public void CreatePalette_CreatesStarterSetWithValidReferences()
        {
            GPUISkinPalette palette = GPUISkinStudioAssetCreator.CreatePalette(Root + "/Starter");

            Assert.IsNotNull(palette);
            Assert.IsNotNull(palette.colors);
            Assert.IsNotNull(palette.typography);
            Assert.IsNotNull(palette.defaultShape);
            Assert.IsNotNull(palette.defaultText);
            Assert.IsNotNull(palette.defaultButton);
            Assert.IsNotNull(palette.defaultInput);
            Assert.IsNotNull(palette.defaultWindow);
        }

        [Test]
        public void AssetIndex_FindsPaletteAndSameFolderSkin()
        {
            GPUISkinPalette palette = GPUISkinStudioAssetCreator.CreatePalette(Root + "/Indexed");
            Object skin = GPUISkinStudioAssetCreator.CreateSkin(GPUISkinStudioAssetKind.ButtonSkin, Root + "/Indexed/Button Skins");

            GPUISkinStudioAssetIndex index = GPUISkinStudioAssetIndex.Build();

            bool foundPalette = false;
            bool foundSkin = false;
            foreach (GPUISkinStudioAssetIndex.PaletteRecord record in index.Palettes)
            {
                if (record.Palette != palette)
                    continue;

                foundPalette = true;
                if (record.Groups.TryGetValue(GPUISkinStudioAssetKind.ButtonSkin, out System.Collections.Generic.List<GPUISkinStudioAssetIndex.AssetRecord> buttons))
                {
                    for (int i = 0; i < buttons.Count; i++)
                        foundSkin |= buttons[i].Asset == skin;
                }
            }

            Assert.IsTrue(foundPalette);
            Assert.IsTrue(foundSkin);
        }

        [Test]
        public void TreeModel_BuildsPaletteGroupAndAssetNodes()
        {
            GPUISkinPalette palette = GPUISkinStudioAssetCreator.CreatePalette(Root + "/Tree");
            Object skin = GPUISkinStudioAssetCreator.CreateSkin(GPUISkinStudioAssetKind.ButtonSkin, Root + "/Tree/Button Skins");

            GPUISkinStudioTreeModel model = GPUISkinStudioTreeModel.Build(GPUISkinStudioAssetIndex.Build(), string.Empty);
            GPUISkinStudioNode paletteNode = model.FindAsset(palette);
            GPUISkinStudioNode skinNode = model.FindAsset(skin);

            Assert.IsNotNull(paletteNode);
            Assert.IsNotNull(skinNode);
            Assert.AreEqual(GPUISkinStudioNodeType.Palette, paletteNode.Type);
            Assert.AreEqual(GPUISkinStudioNodeType.Asset, skinNode.Type);
            Assert.AreEqual(GPUISkinStudioAssetKind.ButtonSkin, skinNode.Kind);
        }

        [Test]
        public void TreeModel_IncludesEmptyCreatableGroups()
        {
            GPUISkinPalette palette = GPUISkinStudioAssetCreator.CreatePalette(Root + "/EmptyGroups");

            GPUISkinStudioTreeModel model = GPUISkinStudioTreeModel.Build(GPUISkinStudioAssetIndex.Build(), string.Empty);
            GPUISkinStudioNode paletteNode = model.FindAsset(palette);

            Assert.IsNotNull(paletteNode);
            bool foundLayoutGroup = false;
            foreach (var item in model.RootItems)
            {
                if (item.data != paletteNode)
                    continue;

                foreach (var child in item.children)
                    foundLayoutGroup |= child.data.Kind == GPUISkinStudioAssetKind.LayoutPreset;
            }

            Assert.IsTrue(foundLayoutGroup);
        }

        [Test]
        public void TreeModel_SearchPreservesParentContext()
        {
            GPUISkinPalette palette = GPUISkinStudioAssetCreator.CreatePalette(Root + "/Searchable");
            Object skin = GPUISkinStudioAssetCreator.CreateSkin(GPUISkinStudioAssetKind.ButtonSkin, Root + "/Searchable/Button Skins");
            skin.name = "SearchTargetButton";
            EditorUtility.SetDirty(skin);
            AssetDatabase.SaveAssets();

            GPUISkinStudioTreeModel model = GPUISkinStudioTreeModel.Build(GPUISkinStudioAssetIndex.Build(), "SearchTarget");

            Assert.IsNotNull(model.FindAsset(palette));
            Assert.IsNotNull(model.FindAsset(skin));
        }

        [Test]
        public void CreateDerivedSkin_SetsParentAndOverrideDefaults()
        {
            GPUISkinStudioAssetCreator.EnsureFolder(Root + "/Derived");
            GPUIComponentSkin parent = ScriptableObject.CreateInstance<GPUIComponentSkin>();
            AssetDatabase.CreateAsset(parent, Root + "/Derived/Parent.asset");

            Object created = GPUISkinStudioAssetCreator.CreateSkin(GPUISkinStudioAssetKind.ButtonSkin, Root + "/Derived", parent);
            GPUIButtonSkin button = created as GPUIButtonSkin;

            Assert.IsNotNull(button);
            Assert.AreSame(parent, button.inheritsFrom);
            Assert.IsFalse(button.overrideContentColors);
            Assert.IsFalse(button.overrideTextColors);
        }

        [Test]
        public void AssignAsPaletteDefault_SetsMatchingDefaultReference()
        {
            GPUISkinPalette palette = GPUISkinStudioAssetCreator.CreatePalette(Root + "/Defaults");
            Object created = GPUISkinStudioAssetCreator.CreateSkin(GPUISkinStudioAssetKind.ButtonSkin, Root + "/Defaults/Button Skins");

            bool assigned = GPUISkinStudioAssetCreator.AssignAsPaletteDefault(palette, created);

            Assert.IsTrue(assigned);
            Assert.AreSame(created, palette.defaultButton);
        }

        [Test]
        public void Duplicate_CreatesIndependentAssetCopy()
        {
            Object created = GPUISkinStudioAssetCreator.CreateSkin(GPUISkinStudioAssetKind.TextSkin, Root + "/Duplicate");

            Object duplicate = GPUISkinStudioAssetCreator.Duplicate(created);

            Assert.IsNotNull(duplicate);
            Assert.AreNotSame(created, duplicate);
            Assert.AreNotEqual(AssetDatabase.GetAssetPath(created), AssetDatabase.GetAssetPath(duplicate));
        }

        [Test]
        public void PreviewElement_AcceptsSupportedAssets()
        {
            GPUISkinPalette palette = GPUISkinStudioAssetCreator.CreatePalette(Root + "/Preview");
            GPUISkinPreviewElement preview = new GPUISkinPreviewElement();
            Object[] assets =
            {
                palette,
                palette.colors,
                palette.typography,
                palette.defaultShape,
                palette.defaultText,
                palette.defaultButton,
                palette.defaultInput,
                palette.defaultWindow,
                ScriptableObject.CreateInstance<GPUILayoutPreset>()
            };

            for (int i = 0; i < assets.Length; i++)
                Assert.DoesNotThrow(() => preview.SetTarget(assets[i], GPUIState.Normal, true, 1f));
        }

        [Test]
        public void PreviewElement_UpdatesWhenControlsChange()
        {
            GPUISkinPalette palette = GPUISkinStudioAssetCreator.CreatePalette(Root + "/PreviewControls");
            GPUISkinPreviewElement preview = new GPUISkinPreviewElement();

            preview.SetTarget(palette.defaultButton, GPUIState.Normal, true, 1f);
            int firstCount = preview.childCount;
            preview.SetTarget(palette.defaultButton, GPUIState.Disabled, false, 1.25f);
            int secondCount = preview.childCount;

            Assert.Greater(firstCount, 0);
            Assert.Greater(secondCount, 0);
        }
    }
}
