using NUnit.Framework;
using System.Linq;
using RedCorp.GPUI.Editor;

namespace RedCorp.GPUI.Tests.Editor
{
    public sealed class GPUICssParserTests
    {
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
    }
}
