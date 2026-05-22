using System.Collections.Generic;
using System.Text;

namespace RedCorp.GPUI.Editor
{
    public sealed class GPUICssImportReport
    {
        private readonly List<string> generatedAssets = new List<string>();
        private readonly List<string> unsupported = new List<string>();
        private readonly List<string> warnings = new List<string>();

        public int RuleCount { get; set; }
        public int VariableCount { get; set; }
        public int ClassRuleCount { get; set; }
        public int FlexRuleCount { get; set; }

        public IReadOnlyList<string> GeneratedAssets => generatedAssets;
        public IReadOnlyList<string> Unsupported => unsupported;
        public IReadOnlyList<string> Warnings => warnings;
        public bool HasIssues => unsupported.Count > 0 || warnings.Count > 0;

        public void AddGeneratedAsset(string path)
        {
            if (!string.IsNullOrEmpty(path))
                generatedAssets.Add(path);
        }

        public void AddUnsupported(string message)
        {
            if (!string.IsNullOrEmpty(message))
                unsupported.Add(message);
        }

        public void AddWarning(string message)
        {
            if (!string.IsNullOrEmpty(message))
                warnings.Add(message);
        }

        public string ToPreviewText()
        {
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("GPUI CSS Import Preview");
            builder.AppendLine($"Rules: {RuleCount}");
            builder.AppendLine($"Variables: {VariableCount}");
            builder.AppendLine($"Class skins: {ClassRuleCount}");
            builder.AppendLine($"Flex layout presets: {FlexRuleCount}");
            builder.AppendLine();

            if (generatedAssets.Count > 0)
            {
                builder.AppendLine("Assets to generate:");
                for (int i = 0; i < generatedAssets.Count; i++)
                    builder.AppendLine("  - " + generatedAssets[i]);
                builder.AppendLine();
            }

            if (warnings.Count > 0)
            {
                builder.AppendLine("Warnings:");
                for (int i = 0; i < warnings.Count; i++)
                    builder.AppendLine("  - " + warnings[i]);
                builder.AppendLine();
            }

            if (unsupported.Count > 0)
            {
                builder.AppendLine("Unsupported CSS skipped:");
                for (int i = 0; i < unsupported.Count; i++)
                    builder.AppendLine("  - " + unsupported[i]);
                builder.AppendLine();
            }

            if (!HasIssues)
                builder.AppendLine("No unsupported properties or invalid values detected.");

            return builder.ToString();
        }
    }

    public readonly struct GPUICssImportResult
    {
        public GPUICssImportResult(GPUISkinPalette palette, GPUICssImportReport report)
        {
            Palette = palette;
            Report = report;
        }

        public GPUISkinPalette Palette { get; }
        public GPUICssImportReport Report { get; }
    }
}
