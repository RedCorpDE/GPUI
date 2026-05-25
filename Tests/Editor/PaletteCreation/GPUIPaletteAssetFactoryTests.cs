using System.Linq;
using TMPro;
using NUnit.Framework;
using RedCorp.GPUI;
using RedCorp.GPUI.Editor;
using RedCorp.GPUI.ThemeStudio.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;
using Image = UnityEngine.UI.Image;

namespace RedCorp.GPUI.Tests.Editor
{
    public sealed class GPUIPaletteAssetFactoryTests
    {
        private const string TestRoot = "Assets/__GPUIEditorTests";

        [SetUp]
        public void SetUp()
        {
            DeleteTestRoot();
        }

        [TearDown]
        public void TearDown()
        {
            DeleteTestRoot();
        }

        [Test]
        public void CreatePaletteFolder_CreatesPaletteHierarchyAndTokenAssets()
        {
            GPUIPaletteAssetCreationResult result = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "Test Palette");

            Assert.That(result.Palette, Is.Not.Null);
            Assert.That(AssetDatabase.IsValidFolder(result.PaletteFolder), Is.True);
            Assert.That(AssetDatabase.IsValidFolder(result.TokensFolder), Is.True);
            Assert.That(AssetDatabase.IsValidFolder(result.SkinsFolder), Is.True);
            Assert.That(AssetDatabase.IsValidFolder(result.LayoutFolder), Is.True);
            Assert.That(result.Palette.Colors, Is.Not.Null);
            Assert.That(result.Palette.Values, Is.Not.Null);
            Assert.That(result.Palette.Shadows, Is.Not.Null);
            Assert.That(result.Palette.Typography, Is.Not.Null);
            Assert.That(result.Palette.Cursor, Is.Not.Null);
            Assert.That(result.Palette.Colors.Colors.Count, Is.EqualTo(System.Enum.GetValues(typeof(GPUIColorToken)).Length));
            Assert.That(result.Palette.Values.Values.Count, Is.EqualTo(System.Enum.GetValues(typeof(GPUIFloatToken)).Length));
        }

        [Test]
        public void CreatePaletteFolder_CanCreateChildPaletteWithoutLocalOverrides()
        {
            GPUIPaletteAssetCreationResult parent = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "Parent Palette");
            GPUIPaletteAssetCreationResult child = GPUIPaletteAssetFactory.CreatePaletteFolder(
                TestRoot,
                "Child Palette",
                parent.Palette,
                false);

            Assert.That(child.Palette.Parent, Is.EqualTo(parent.Palette));
            Assert.That(child.Palette.Colors.Colors.Any(entry => entry.Override), Is.False);
            Assert.That(child.Palette.Values.Values.Any(entry => entry.Override), Is.False);
            Assert.That(child.Palette.Shadows.Shadows.Any(entry => entry.Override), Is.False);
            Assert.That(child.Palette.Typography.Typography.Any(entry => entry.Override), Is.False);
            Assert.That(child.Palette.Cursor.Cursors.Any(entry => entry.Override), Is.False);
        }

        [Test]
        public void PaletteDiagnostics_ReportParentCycle()
        {
            GPUIPaletteAssetCreationResult palette = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "Cycle Palette");
            palette.Palette.Parent = palette.Palette;

            Assert.That(
                GPUIPaletteDiagnostics.Analyze(palette.Palette).Any(diagnostic => diagnostic.Severity == GPUIPaletteDiagnosticSeverity.Error),
                Is.True);
        }

        [Test]
        public void PaletteDiagnostics_ReportDefaultSkinMismatch()
        {
            GPUIPaletteAssetCreationResult palette = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "Mismatch Palette");
            GPUITextSkin textSkin = ScriptableObject.CreateInstance<GPUITextSkin>();
            try
            {
                palette.Palette.Defaults.Bindings.Add(new GPUIDefaultSkinBinding
                {
                    DefaultId = GPUIDefaultSkinIds.Button,
                    Skin = textSkin
                });

                Assert.That(
                    GPUIPaletteDiagnostics.Analyze(palette.Palette).Any(diagnostic => diagnostic.Message.Contains("expects GPUIButtonSkin")),
                    Is.True);
            }
            finally
            {
                Object.DestroyImmediate(textSkin);
            }
        }

        [Test]
        public void PaletteDiagnostics_ReportReplacementSkinKeyMismatch()
        {
            GPUIPaletteAssetCreationResult palette = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "Replacement Mismatch Palette");
            GPUISkinKey bindingKey = ScriptableObject.CreateInstance<GPUISkinKey>();
            GPUISkinKey skinKey = ScriptableObject.CreateInstance<GPUISkinKey>();
            GPUIButtonSkin buttonSkin = ScriptableObject.CreateInstance<GPUIButtonSkin>();
            try
            {
                bindingKey.name = "Binding Key";
                skinKey.name = "Skin Key";
                buttonSkin.name = "Mismatched Button";
                buttonSkin.SkinKey = skinKey;
                palette.Palette.Replacements.Add(new GPUISkinReplacementBinding
                {
                    Key = bindingKey,
                    Skin = buttonSkin
                });

                Assert.That(
                    GPUIPaletteDiagnostics.Analyze(palette.Palette).Any(diagnostic => diagnostic.Message.Contains("different Skin Key")),
                    Is.True);
            }
            finally
            {
                Object.DestroyImmediate(bindingKey);
                Object.DestroyImmediate(skinKey);
                Object.DestroyImmediate(buttonSkin);
            }
        }

        [Test]
        public void CreateSkin_CreatesConcreteSkinAndCanBindDefault()
        {
            GPUIPaletteAssetCreationResult palette = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "Skin Palette");

            GPUISkinAssetCreationResult skin = GPUISkinAssetFactory.CreateSkin(
                palette.Palette,
                GPUISkinAssetKind.Button,
                "Primary Button",
                true);

            Assert.That(skin.Skin, Is.TypeOf<GPUIButtonSkin>());
            Assert.That(AssetDatabase.LoadAssetAtPath<GPUIButtonSkin>(skin.AssetPath), Is.EqualTo(skin.Skin));
            Assert.That(palette.Palette.Defaults.TryGet(GPUIDefaultSkinIds.Button, out GPUISkin boundSkin), Is.True);
            Assert.That(boundSkin, Is.EqualTo(skin.Skin));
        }

        [Test]
        public void CreateSkin_SeedsTokenDrivenSelectablePreset()
        {
            GPUIPaletteAssetCreationResult palette = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "Preset Palette");

            GPUISkinAssetCreationResult skin = GPUISkinAssetFactory.CreateSkin(
                palette.Palette,
                GPUISkinAssetKind.Button,
                "Preset Button");

            GPUIButtonSkin buttonSkin = (GPUIButtonSkin)skin.Skin;
            Assert.That(buttonSkin.States.Normal.Background.Fill.Source, Is.EqualTo(GPUITokenValueSource.PaletteToken));
            Assert.That(buttonSkin.States.Normal.Background.Fill.Token, Is.EqualTo(GPUIColorToken.SurfaceRaised));
            Assert.That(buttonSkin.States.Pressed.Background.Fill.Token, Is.EqualTo(GPUIColorToken.Primary));
            Assert.That(buttonSkin.States.Pressed.Details.Text.Token, Is.EqualTo(GPUIColorToken.PrimaryContrast));
            Assert.That(buttonSkin.States.Disabled.Details.Text.Token, Is.EqualTo(GPUIColorToken.TextDisabled));
        }

        [Test]
        public void CreateSkin_SeedsProgressTrackAndFillPreset()
        {
            GPUIPaletteAssetCreationResult palette = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "Progress Palette");

            GPUISkinAssetCreationResult skin = GPUISkinAssetFactory.CreateSkin(
                palette.Palette,
                GPUISkinAssetKind.Progress,
                "Progress");

            GPUIProgressSkin progressSkin = (GPUIProgressSkin)skin.Skin;
            Assert.That(progressSkin.Track.Background.Fill.Token, Is.EqualTo(GPUIColorToken.SurfaceBase));
            Assert.That(progressSkin.Fill.Background.Fill.Token, Is.EqualTo(GPUIColorToken.Primary));
            Assert.That(progressSkin.Fill.Shape.Radius.Token, Is.EqualTo(GPUIFloatToken.RadiusPill));
        }

        [Test]
        public void SkinKeyFactory_AssignsKeyAndBindsReplacement()
        {
            GPUIPaletteAssetCreationResult palette = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "Replacement Palette");
            GPUISkinAssetCreationResult authored = GPUISkinAssetFactory.CreateSkin(
                palette.Palette,
                GPUISkinAssetKind.Button,
                "Authored Button");

            GPUISkinKey key = GPUISkinKeyAssetFactory.CreateSkinKey(palette.Palette, "Primary Button");
            GPUISkinKeyAssetFactory.AssignSkinKey(authored.Skin, key);
            GPUISkinAssetCreationResult variant = GPUISkinKeyAssetFactory.CreateSkinVariant(
                palette.Palette,
                authored.Skin,
                "Replacement Button",
                key,
                true);

            Assert.That(authored.Skin.SkinKey, Is.EqualTo(key));
            Assert.That(variant.Skin, Is.TypeOf<GPUIButtonSkin>());
            Assert.That(variant.Skin.SkinKey, Is.EqualTo(key));
            Assert.That(palette.Palette.Replacements.Count, Is.EqualTo(1));
            Assert.That(palette.Palette.Replacements[0].Key, Is.EqualTo(key));
            Assert.That(palette.Palette.Replacements[0].Skin, Is.EqualTo(variant.Skin));
        }

        [Test]
        public void ThemeStudioAssetIndex_FindsManagedSkinsAndSkinKeys()
        {
            GPUIPaletteAssetCreationResult palette = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "Indexed Palette");
            GPUISkinAssetCreationResult skin = GPUISkinAssetFactory.CreateSkin(
                palette.Palette,
                GPUISkinAssetKind.Button,
                "Indexed Button");
            GPUISkinKey key = GPUISkinKeyAssetFactory.CreateSkinKey(palette.Palette, "Indexed Key");

            GPUIThemeStudioAssetIndex index = GPUIThemeStudioAssetIndex.Build(palette.Palette);

            Assert.That(index.Palette, Is.EqualTo(palette.Palette));
            Assert.That(index.PaletteFolder, Is.EqualTo(palette.PaletteFolder));
            Assert.That(index.Skins, Contains.Item(skin.Skin));
            Assert.That(index.SkinKeys, Contains.Item(key));
        }

        [Test]
        public void ThemeStudioAssetIndex_FiltersSkinsAndSkinKeys()
        {
            GPUIPaletteAssetCreationResult palette = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "Filter Palette");
            GPUISkinAssetCreationResult button = GPUISkinAssetFactory.CreateSkin(
                palette.Palette,
                GPUISkinAssetKind.Button,
                "Primary Button");
            GPUISkinAssetFactory.CreateSkin(
                palette.Palette,
                GPUISkinAssetKind.Progress,
                "Loading Progress");
            GPUISkinKey buttonKey = GPUISkinKeyAssetFactory.CreateSkinKey(
                palette.Palette,
                "Primary Control",
                "Controls",
                "Used by primary clickable surfaces.");
            GPUISkinKey feedbackKey = GPUISkinKeyAssetFactory.CreateSkinKey(
                palette.Palette,
                "Progress Feedback",
                "Feedback",
                "Used by loading indicators.");
            GPUISkinKeyAssetFactory.AssignSkinKey(button.Skin, buttonKey);

            GPUIThemeStudioAssetIndex index = GPUIThemeStudioAssetIndex.Build(palette.Palette);

            Assert.That(index.FilterSkins("button"), Is.EquivalentTo(new[] { button.Skin }));
            Assert.That(index.FilterSkins("Controls"), Contains.Item(button.Skin));
            Assert.That(index.FilterSkinKeys("feedback"), Is.EquivalentTo(new[] { feedbackKey }));
            Assert.That(index.FilterSkinKeys("clickable"), Is.EquivalentTo(new[] { buttonKey }));
        }

        [Test]
        public void SkinEditingTools_ResetPresetAndCopyNormalState()
        {
            GPUIPaletteAssetCreationResult palette = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "Editing Palette");
            GPUISkinAssetCreationResult skin = GPUISkinAssetFactory.CreateSkin(
                palette.Palette,
                GPUISkinAssetKind.Button,
                "Editable Button");
            GPUIButtonSkin buttonSkin = (GPUIButtonSkin)skin.Skin;

            GPUISelectableAppearanceData states = buttonSkin.States;
            GPUIVisualAppearanceData normal = states.Normal;
            normal.Background.Fill = new GPUIColorValue
            {
                Source = GPUITokenValueSource.PaletteToken,
                Token = GPUIColorToken.Accent,
                Literal = UnityEngine.Color.green
            };
            states.Normal = normal;
            buttonSkin.States = states;

            Assert.That(GPUISkinEditingTools.CopyNormalStateToAll(buttonSkin), Is.True);
            Assert.That(buttonSkin.States.Highlighted.Background.Fill.Token, Is.EqualTo(GPUIColorToken.Accent));
            Assert.That(buttonSkin.States.Pressed.Background.Fill.Token, Is.EqualTo(GPUIColorToken.Accent));
            Assert.That(buttonSkin.States.Selected.Background.Fill.Token, Is.EqualTo(GPUIColorToken.Accent));
            Assert.That(buttonSkin.States.Disabled.Background.Fill.Token, Is.EqualTo(GPUIColorToken.Accent));

            Assert.That(GPUISkinEditingTools.ResetToStarterPreset(buttonSkin), Is.True);
            Assert.That(buttonSkin.States.Normal.Background.Fill.Token, Is.EqualTo(GPUIColorToken.SurfaceRaised));
            Assert.That(buttonSkin.States.Pressed.Background.Fill.Token, Is.EqualTo(GPUIColorToken.Primary));
        }

        [Test]
        public void SkinEditingTools_CopiesArbitrarySelectableState()
        {
            GPUIPaletteAssetCreationResult palette = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "State Copy Palette");
            GPUISkinAssetCreationResult skin = GPUISkinAssetFactory.CreateSkin(
                palette.Palette,
                GPUISkinAssetKind.Button,
                "State Copy Button");
            GPUIButtonSkin buttonSkin = (GPUIButtonSkin)skin.Skin;

            Assert.That(GPUISkinEditingTools.CopySelectableState(
                buttonSkin,
                GPUIThemeStudioPreviewState.Pressed,
                GPUIThemeStudioPreviewState.Disabled), Is.True);

            Assert.That(buttonSkin.States.Disabled.Background.Fill.Token, Is.EqualTo(buttonSkin.States.Pressed.Background.Fill.Token));
            Assert.That(buttonSkin.States.Disabled.Details.Text.Token, Is.EqualTo(buttonSkin.States.Pressed.Details.Text.Token));
            Assert.That(
                GPUISkinEditingTools.GetSelectableState(buttonSkin.States, GPUIThemeStudioPreviewState.Disabled).Background.Fill.Token,
                Is.EqualTo(GPUIColorToken.Primary));
        }

        [Test]
        public void SkinEditingTools_AppliesSelectableStateColorTokens()
        {
            GPUIPaletteAssetCreationResult palette = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "State Token Palette");
            GPUISkinAssetCreationResult skin = GPUISkinAssetFactory.CreateSkin(
                palette.Palette,
                GPUISkinAssetKind.Button,
                "State Token Button");
            GPUIButtonSkin buttonSkin = (GPUIButtonSkin)skin.Skin;

            Assert.That(GPUISkinEditingTools.ApplySelectableStateColorTokens(
                buttonSkin,
                GPUIThemeStudioPreviewState.Highlighted,
                GPUIColorToken.Warning,
                GPUIColorToken.PrimaryContrast), Is.True);

            GPUIVisualAppearanceData highlighted = GPUISkinEditingTools.GetSelectableState(
                buttonSkin.States,
                GPUIThemeStudioPreviewState.Highlighted);
            Assert.That(highlighted.Background.Fill.Source, Is.EqualTo(GPUITokenValueSource.PaletteToken));
            Assert.That(highlighted.Background.Fill.Token, Is.EqualTo(GPUIColorToken.Warning));
            Assert.That(highlighted.Details.Text.Token, Is.EqualTo(GPUIColorToken.PrimaryContrast));
            Assert.That(highlighted.Details.Icon.Token, Is.EqualTo(GPUIColorToken.PrimaryContrast));
        }

        [Test]
        public void SkinEditingTools_AppliesSurfaceColorTokens()
        {
            GPUIPaletteAssetCreationResult palette = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "Surface Token Palette");
            GPUISkinAssetCreationResult skin = GPUISkinAssetFactory.CreateSkin(
                palette.Palette,
                GPUISkinAssetKind.Badge,
                "Surface Token Badge");
            GPUIBadgeSkin badgeSkin = (GPUIBadgeSkin)skin.Skin;

            Assert.That(GPUISkinEditingTools.ApplySurfaceColorTokens(
                badgeSkin,
                GPUIColorToken.Success,
                GPUIColorToken.PrimaryContrast), Is.True);

            Assert.That(badgeSkin.Appearance.Background.Fill.Source, Is.EqualTo(GPUITokenValueSource.PaletteToken));
            Assert.That(badgeSkin.Appearance.Background.Fill.Token, Is.EqualTo(GPUIColorToken.Success));
            Assert.That(badgeSkin.Appearance.Details.Text.Token, Is.EqualTo(GPUIColorToken.PrimaryContrast));
            Assert.That(badgeSkin.Appearance.Details.Icon.Token, Is.EqualTo(GPUIColorToken.PrimaryContrast));
        }

        [Test]
        public void PaletteEditingTools_AppliesColorTokenOverride()
        {
            GPUIPaletteAssetCreationResult palette = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "Color Edit Palette");

            Assert.That(GPUIPaletteEditingTools.ApplyColorToken(
                palette.Palette,
                GPUIColorToken.Primary,
                Color.magenta,
                true), Is.True);

            GPUIColorTokenEntry entry = palette.Palette.Colors.Colors.First(color => color.Token == GPUIColorToken.Primary);
            Assert.That(entry.Override, Is.True);
            Assert.That(entry.Value, Is.EqualTo(Color.magenta));
        }

        [Test]
        public void CssImporter_MapsKnownVariablesIntoPaletteTokens()
        {
            GPUIPaletteAssetCreationResult palette = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "CSS Palette");

            GPUICssImportReport report = GPUICssImporter.ImportVariables(
                palette.Palette,
                @"
                :root {
                    --gpui-color-primary: #3366ff;
                    --gpui-gap-standard: 14px;
                    --brand-special: calc(100% - 4px);
                }",
                "theme.css");

            GPUIColorTokenEntry color = palette.Palette.Colors.Colors.First(entry => entry.Token == GPUIColorToken.Primary);
            GPUIFloatTokenEntry gap = palette.Palette.Values.Values.First(entry => entry.Token == GPUIFloatToken.GapStandard);

            Assert.That(report.MappedCount, Is.EqualTo(2));
            Assert.That(report.UnmappedCount, Is.EqualTo(1));
            Assert.That(color.Override, Is.True);
            Assert.That(color.Value, Is.EqualTo(new Color32(51, 102, 255, 255)));
            Assert.That(gap.Override, Is.True);
            Assert.That(gap.Value, Is.EqualTo(14f));
            Assert.That(palette.Palette.ImportedRawTokens.Any(token => token.Name == "brand-special"), Is.True);
        }

        [Test]
        public void CssImporter_PreservesUnsupportedKnownVariablesAsRawTokens()
        {
            GPUIPaletteAssetCreationResult palette = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "CSS Unsupported Palette");

            GPUICssImportReport report = GPUICssImporter.ImportVariables(
                palette.Palette,
                ":root { --gpui-color-primary: linear-gradient(red, blue); }",
                "theme.css");

            Assert.That(report.UnsupportedCount, Is.EqualTo(1));
            Assert.That(report.Entries[0].MappedToken, Is.EqualTo(GPUIColorToken.Primary.ToString()));
            Assert.That(palette.Palette.ImportedRawTokens.Single().Name, Is.EqualTo("gpui-color-primary"));
            Assert.That(palette.Palette.ImportedRawTokens.Single().Value, Is.EqualTo("linear-gradient(red, blue)"));
        }

        [Test]
        public void CssImporter_CreatesMappedSkinAndReplacementBinding()
        {
            GPUIPaletteAssetCreationResult palette = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "CSS Skin Palette");
            GPUISkinKey key = GPUISkinKeyAssetFactory.CreateSkinKey(palette.Palette, "CSS Button Key");

            GPUICssImportReport report = GPUICssImporter.ImportSelectorSkins(
                palette.Palette,
                @"
                .button-primary {
                    background-color: var(--gpui-color-primary);
                    color: #ffffff;
                    border-radius: 9px;
                    border-width: 2px;
                }",
                new[]
                {
                    new GPUICssSelectorSkinMapping(
                        ".button-primary",
                        GPUISkinAssetKind.Button,
                        "Imported Button",
                        false,
                        key,
                        true)
                },
                "buttons.css");

            GPUIButtonSkin skin = AssetDatabase.LoadAssetAtPath<GPUIButtonSkin>(report.Entries[0].AffectedAsset);
            Assert.That(report.MappedCount, Is.EqualTo(1));
            Assert.That(skin, Is.Not.Null);
            Assert.That(skin.SkinKey, Is.EqualTo(key));
            Assert.That(palette.Palette.Replacements.Single().Key, Is.EqualTo(key));
            Assert.That(palette.Palette.Replacements.Single().Skin, Is.EqualTo(skin));
            Assert.That(skin.States.Normal.Background.Fill.Source, Is.EqualTo(GPUITokenValueSource.PaletteToken));
            Assert.That(skin.States.Normal.Background.Fill.Token, Is.EqualTo(GPUIColorToken.Primary));
            Assert.That(skin.States.Normal.Details.Text.Literal, Is.EqualTo(Color.white));
            Assert.That(skin.States.Normal.Shape.Radius.Literal, Is.EqualTo(9f));
            Assert.That(skin.States.Normal.Outline.Enabled, Is.True);
            Assert.That(skin.States.Normal.Outline.Thickness.Literal, Is.EqualTo(2f));
        }

        [Test]
        public void CssImporter_CreatesStaticLayoutPresetFromFlexRule()
        {
            GPUIPaletteAssetCreationResult palette = GPUIPaletteAssetFactory.CreatePaletteFolder(TestRoot, "CSS Layout Palette");

            GPUICssImportReport report = GPUICssImporter.ImportLayoutPresets(
                palette.Palette,
                @"
                .toolbar {
                    display: flex;
                    flex-direction: row;
                    flex-wrap: wrap;
                    align-items: center;
                    gap: var(--gpui-gap-standard);
                    padding: 4px 8px;
                }",
                "layout.css");

            GPUILayoutPreset preset = AssetDatabase.LoadAssetAtPath<GPUILayoutPreset>(report.Entries[0].AffectedAsset);
            Assert.That(report.MappedCount, Is.EqualTo(1));
            Assert.That(preset, Is.Not.Null);
            Assert.That(preset.Mode, Is.EqualTo(GPUILayoutMode.HorizontalWrap));
            Assert.That(preset.CrossAlignment, Is.EqualTo(GPUILayoutAlignment.Center));
            Assert.That(preset.HorizontalSpacing.Source, Is.EqualTo(GPUITokenValueSource.PaletteToken));
            Assert.That(preset.HorizontalSpacing.Token, Is.EqualTo(GPUIFloatToken.GapStandard));
            Assert.That(preset.Padding.Literal.left, Is.EqualTo(8));
            Assert.That(preset.Padding.Literal.top, Is.EqualTo(4));
        }

        [Test]
        public void UguiConverter_AnalyzesSupportedComponents()
        {
            GameObject root = new GameObject("Legacy Button", typeof(RectTransform), typeof(Image), typeof(Button));
            try
            {
                GPUIUguiConversionReport report = GPUIUguiConverter.Analyze(root);

                Assert.That(report.SupportedCount, Is.EqualTo(2));
                Assert.That(report.Entries.Any(entry => entry.SourceType == nameof(Button) && entry.TargetType == nameof(GPUIButton)), Is.True);
                Assert.That(report.Entries.Any(entry => entry.SourceType == nameof(Image) && entry.TargetType == nameof(GPUIImage)), Is.True);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void UguiConverter_AddsGpuiButtonAndCopiesSelectableState()
        {
            GameObject root = new GameObject("Legacy Button", typeof(RectTransform), typeof(Image), typeof(Button));
            try
            {
                Image image = root.GetComponent<Image>();
                image.color = Color.red;
                Button button = root.GetComponent<Button>();
                button.interactable = false;
                button.targetGraphic = image;

                GPUIUguiConversionReport report = GPUIUguiConverter.Convert(root);
                GPUIButton converted = root.GetComponent<GPUIButton>();
                GPUIImage convertedImage = root.GetComponent<GPUIImage>();

                Assert.That(report.ConvertedCount, Is.EqualTo(2));
                Assert.That(converted, Is.Not.Null);
                Assert.That(converted.interactable, Is.False);
                Assert.That(converted.targetGraphic, Is.EqualTo(image));
                Assert.That(convertedImage, Is.Not.Null);
                Assert.That(convertedImage.color, Is.EqualTo(Color.red));
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void UguiConverter_MapsHorizontalLayoutGroupToGpuiLayoutGroup()
        {
            GameObject root = new GameObject("Legacy Layout", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            try
            {
                HorizontalLayoutGroup source = root.GetComponent<HorizontalLayoutGroup>();
                source.spacing = 11f;
                source.padding = new RectOffset(1, 2, 3, 4);
                source.childAlignment = TextAnchor.MiddleCenter;

                GPUIUguiConversionReport report = GPUIUguiConverter.Convert(root);
                GPUILayoutGroup converted = root.GetComponent<GPUILayoutGroup>();

                Assert.That(report.ConvertedCount, Is.EqualTo(1));
                Assert.That(converted, Is.Not.Null);
                Assert.That(converted.Mode, Is.EqualTo(GPUILayoutMode.Horizontal));
                Assert.That(converted.Spacing, Is.EqualTo(new Vector2(11f, 11f)));
                Assert.That(converted.padding.left, Is.EqualTo(1));
                Assert.That(converted.padding.bottom, Is.EqualTo(4));
                Assert.That(converted.childAlignment, Is.EqualTo(TextAnchor.MiddleCenter));
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void AtomicFactory_CreatesWiredButtonWithVisibleFallback()
        {
            GameObject buttonObject = GPUIAtomicElementFactory.CreateButton();
            try
            {
                GPUIButton button = buttonObject.GetComponent<GPUIButton>();
                GPUIShapeRect background = buttonObject.GetComponent<GPUIShapeRect>();
                TMP_Text label = buttonObject.GetComponentInChildren<TMP_Text>();

                Assert.That(button, Is.Not.Null);
                Assert.That(background, Is.Not.Null);
                Assert.That(label, Is.Not.Null);
                Assert.That(button.Background, Is.EqualTo(background));
                Assert.That(button.Label, Is.EqualTo(label));
                Assert.That(button.targetGraphic, Is.EqualTo(background));
                Assert.That(background.FillColor.a, Is.GreaterThan(0f));
                Assert.That(label.text, Is.EqualTo("Button"));
            }
            finally
            {
                Object.DestroyImmediate(buttonObject);
            }
        }

        [Test]
        public void AtomicFactory_CreatesWiredToggleWithCheckmarkAndLabel()
        {
            GameObject toggleObject = GPUIAtomicElementFactory.CreateToggle();
            try
            {
                GPUIToggle toggle = toggleObject.GetComponent<GPUIToggle>();
                GPUIShapeRect[] shapes = toggleObject.GetComponentsInChildren<GPUIShapeRect>();
                TMP_Text label = toggleObject.GetComponentInChildren<TMP_Text>();

                Assert.That(toggle, Is.Not.Null);
                Assert.That(shapes.Length, Is.EqualTo(2));
                Assert.That(label, Is.Not.Null);
                Assert.That(toggle.Background, Is.EqualTo(shapes[0]));
                Assert.That(toggle.Checkmark, Is.EqualTo(shapes[1]));
                Assert.That(toggle.graphic, Is.EqualTo(shapes[1]));
                Assert.That(label.text, Is.EqualTo("Toggle"));
            }
            finally
            {
                Object.DestroyImmediate(toggleObject);
            }
        }

        [Test]
        public void AtomicFactory_CreatesProgressBarWithFill()
        {
            GameObject progressObject = GPUIAtomicElementFactory.CreateProgressBar();
            try
            {
                GPUIProgressBar progress = progressObject.GetComponent<GPUIProgressBar>();
                GPUIShapeRect[] shapes = progressObject.GetComponentsInChildren<GPUIShapeRect>();

                Assert.That(progress, Is.Not.Null);
                Assert.That(shapes.Length, Is.EqualTo(2));
                Assert.That(progress.Track, Is.EqualTo(shapes[0]));
                Assert.That(progress.Fill, Is.EqualTo(shapes[1]));
                Assert.That(((RectTransform)shapes[1].transform).anchorMax.x, Is.EqualTo(0.5f));
            }
            finally
            {
                Object.DestroyImmediate(progressObject);
            }
        }

        [Test]
        public void ThemeStudioWindow_UxmlLayoutContainsRequiredSlots()
        {
            VisualTreeAsset layout = FindThemeStudioAsset<VisualTreeAsset>(
                "GPUIThemeStudioWindow t:VisualTreeAsset",
                "Editor/ThemeStudio/GPUIThemeStudioWindow.uxml");
            StyleSheet styleSheet = FindThemeStudioAsset<StyleSheet>(
                "GPUIThemeStudioWindow t:StyleSheet",
                "Editor/ThemeStudio/GPUIThemeStudioWindow.uss");

            Assert.That(layout, Is.Not.Null);
            Assert.That(styleSheet, Is.Not.Null);

            VisualElement root = new VisualElement();
            layout.CloneTree(root);
            Assert.That(root.Q<VisualElement>("theme-studio-toolbar"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("refresh-button"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("create-palette-button"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("create-child-palette-button"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("ping-selected-button"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("reveal-selected-button"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("palette-name-slot"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("selected-palette-slot"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("body-split"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("asset-tree-slot"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("palette-list-slot"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("skin-search-field"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("skin-list-slot"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("skin-key-search-field"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("skin-key-list-slot"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("main-split"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("details-scroll"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("preview-slot"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("preview-skin-slot"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("preview-state-slot"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("preview-size-slot"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("render-preview-button"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("preview-pane"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("skin-creation-controls-slot"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("replacement-controls-slot"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("css-import-controls-slot"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("scene-element-controls-slot"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("inspector-target-slot"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("skin-edit-actions-slot"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("inspector-host-slot"), Is.Not.Null);
            Assert.That(root.Q<VisualElement>("diagnostics-pane"), Is.Not.Null);
        }

        private static T FindThemeStudioAsset<T>(string search, string expectedSuffix)
            where T : UnityEngine.Object
        {
            string[] guids = AssetDatabase.FindAssets(search);
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.EndsWith(expectedSuffix, System.StringComparison.Ordinal))
                {
                    return AssetDatabase.LoadAssetAtPath<T>(path);
                }
            }

            return null;
        }

        private static void DeleteTestRoot()
        {
            if (AssetDatabase.IsValidFolder(TestRoot))
            {
                AssetDatabase.DeleteAsset(TestRoot);
                AssetDatabase.Refresh();
            }
        }
    }
}
