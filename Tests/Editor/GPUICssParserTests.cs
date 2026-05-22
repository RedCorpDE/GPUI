using NUnit.Framework;
using System.Linq;
using RedCorp.GPUI.Editor;
using UnityEditor;
using UnityEngine;

namespace RedCorp.GPUI.Tests.Editor
{
    public sealed class GPUICssParserTests
    {
        private const string Root = "Assets/GPUI_CssImport_Tests";

        [TearDown]
        public void TearDown()
        {
            if (AssetDatabase.IsValidFolder(Root))
                AssetDatabase.DeleteAsset(Root);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        [Test]
        public void Parse_ReadsRootVariablesAndFlexClass()
        {
            const string css = @"
:root {
  --color-primary: #3366ff;
  --radius-md: 12px;
}
.button-row {
  display: flex;
  flex-direction: row;
  gap: 8px;
}";

            GPUICssParser parser = new GPUICssParser();
            var rules = parser.Parse(css);

            Assert.AreEqual(2, rules.Count);
            Assert.AreEqual("#3366ff", rules[0].Properties["--color-primary"]);
            Assert.IsTrue(rules.Any(rule => rule.Selector == ".button-row" && rule.Properties["display"] == "flex"));
        }

        [Test]
        public void Analyze_ReportsGeneratedAssetsAndUnsupportedCss()
        {
            const string css = @"
:root {
  --color-primary: #3366ff;
  --unknown-token: 2px;
}
.button-row {
  display: grid;
  border-radius: bad-value;
  box-shadow: 0 2px 8px rgba(0,0,0,0.25);
  grid-template-columns: 1fr 1fr;
}";

            GPUICssSkinGenerator generator = new GPUICssSkinGenerator();
            GPUICssImportReport report = generator.Analyze(css, Root);

            Assert.AreEqual(2, report.RuleCount);
            Assert.AreEqual(2, report.VariableCount);
            Assert.AreEqual(1, report.ClassRuleCount);
            Assert.IsTrue(report.GeneratedAssets.Any(path => path.EndsWith("CssPalette.asset")));
            Assert.IsTrue(report.Unsupported.Any(message => message.Contains("grid-template-columns")));
            Assert.IsTrue(report.Unsupported.Any(message => message.Contains("--unknown-token")));
            Assert.IsTrue(report.Warnings.Any(message => message.Contains("border-radius")));
        }

        [Test]
        public void Generate_CreatesPaletteSkinsBorderShadowAndLayoutPreset()
        {
            const string css = @"
:root {
  --color-primary: #3366ff;
  --color-surface: #20242a;
  --color-text: #f0f4ff;
  --radius-md: 12px;
}
.button-row {
  display: flex;
  flex-direction: row;
  flex-wrap: wrap;
  justify-content: space-between;
  align-items: center;
  gap: 8px;
  padding: 4px 8px;
  background-color: var(--color-surface);
  color: var(--color-text);
  border-radius: 10px;
  border-width: 2px;
  border-color: #ffffff;
  box-shadow: 0 2px 8px rgba(0,0,0,0.25);
}";

            GPUICssSkinGenerator generator = new GPUICssSkinGenerator();
            GPUICssImportResult result = generator.GenerateWithReport(css, Root);

            Assert.IsNotNull(result.Palette);
            Assert.IsNotNull(result.Palette.defaultButton);
            Assert.AreEqual(1, result.Report.FlexRuleCount);
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<GPUILayoutPreset>(Root + "/button-row.layout.asset"));
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<GPUIBorderStyle>(Root + "/button-row.border.asset"));
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<GPUIShadowStyle>(Root + "/button-row.shadow.asset"));
        }
    }
}
