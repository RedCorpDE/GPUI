using System.Collections.Generic;

namespace RedCorp.GPUI.Editor
{
    public enum GPUICssImportMappingStatus
    {
        Mapped,
        Unmapped,
        Unsupported
    }

    public enum GPUICssImportValueKind
    {
        Raw,
        Color,
        Float
    }

    public sealed class GPUICssImportReport
    {
        private readonly List<GPUICssImportEntry> entries = new List<GPUICssImportEntry>();

        public IReadOnlyList<GPUICssImportEntry> Entries => entries;
        public int MappedCount { get; private set; }
        public int UnmappedCount { get; private set; }
        public int UnsupportedCount { get; private set; }

        public void Add(GPUICssImportEntry entry)
        {
            entries.Add(entry);
            switch (entry.Status)
            {
                case GPUICssImportMappingStatus.Mapped:
                    MappedCount++;
                    break;
                case GPUICssImportMappingStatus.Unsupported:
                    UnsupportedCount++;
                    break;
                default:
                    UnmappedCount++;
                    break;
            }
        }
    }

    public readonly struct GPUICssImportEntry
    {
        public GPUICssImportEntry(
            string source,
            string name,
            string rawValue,
            GPUICssImportMappingStatus status,
            GPUICssImportValueKind valueKind,
            string mappedToken,
            string parsedValue,
            string affectedAsset = "")
        {
            Source = source;
            Name = name;
            RawValue = rawValue;
            Status = status;
            ValueKind = valueKind;
            MappedToken = mappedToken;
            ParsedValue = parsedValue;
            AffectedAsset = affectedAsset;
        }

        public string Source { get; }
        public string Name { get; }
        public string RawValue { get; }
        public GPUICssImportMappingStatus Status { get; }
        public GPUICssImportValueKind ValueKind { get; }
        public string MappedToken { get; }
        public string ParsedValue { get; }
        public string AffectedAsset { get; }
    }
}
