using System.Collections.Generic;
using RedCorp.GPUI;

namespace RedCorp.GPUI.Editor
{
    public static class GPUIPaletteDiagnostics
    {
        public static List<GPUIPaletteDiagnostic> Analyze(GPUIPalette palette)
        {
            List<GPUIPaletteDiagnostic> diagnostics = new List<GPUIPaletteDiagnostic>();
            if (palette == null)
            {
                diagnostics.Add(new GPUIPaletteDiagnostic(GPUIPaletteDiagnosticSeverity.Info, "No Palette selected."));
                return diagnostics;
            }

            AnalyzeParentChain(palette, diagnostics);
            AnalyzeTokenAssets(palette, diagnostics);
            AnalyzeDefaultBindings(palette, diagnostics);
            AnalyzeReplacementBindings(palette, diagnostics);

            if (diagnostics.Count == 0)
            {
                diagnostics.Add(new GPUIPaletteDiagnostic(GPUIPaletteDiagnosticSeverity.Info, "No Palette diagnostics found."));
            }

            return diagnostics;
        }

        private static void AnalyzeParentChain(GPUIPalette palette, List<GPUIPaletteDiagnostic> diagnostics)
        {
            HashSet<GPUIPalette> visited = new HashSet<GPUIPalette>();
            GPUIPalette current = palette;

            while (current != null)
            {
                if (!visited.Add(current))
                {
                    diagnostics.Add(new GPUIPaletteDiagnostic(
                        GPUIPaletteDiagnosticSeverity.Error,
                        "Palette parent chain contains a cycle."));
                    return;
                }

                current = current.Parent;
            }
        }

        private static void AnalyzeTokenAssets(GPUIPalette palette, List<GPUIPaletteDiagnostic> diagnostics)
        {
            if (palette.Colors == null)
            {
                diagnostics.Add(new GPUIPaletteDiagnostic(GPUIPaletteDiagnosticSeverity.Warning, "Palette has no Color token asset."));
            }

            if (palette.Values == null)
            {
                diagnostics.Add(new GPUIPaletteDiagnostic(GPUIPaletteDiagnosticSeverity.Warning, "Palette has no Value token asset."));
            }

            if (palette.Shadows == null)
            {
                diagnostics.Add(new GPUIPaletteDiagnostic(GPUIPaletteDiagnosticSeverity.Warning, "Palette has no Shadow token asset."));
            }

            if (palette.Typography == null)
            {
                diagnostics.Add(new GPUIPaletteDiagnostic(GPUIPaletteDiagnosticSeverity.Warning, "Palette has no Typography token asset."));
            }

            if (palette.Cursor == null)
            {
                diagnostics.Add(new GPUIPaletteDiagnostic(GPUIPaletteDiagnosticSeverity.Warning, "Palette has no Cursor token asset."));
            }
        }

        private static void AnalyzeDefaultBindings(GPUIPalette palette, List<GPUIPaletteDiagnostic> diagnostics)
        {
            HashSet<string> seenIds = new HashSet<string>();
            foreach (GPUIDefaultSkinBinding binding in palette.Defaults.Bindings)
            {
                if (string.IsNullOrWhiteSpace(binding.DefaultId))
                {
                    diagnostics.Add(new GPUIPaletteDiagnostic(
                        GPUIPaletteDiagnosticSeverity.Warning,
                        "Palette contains an empty default Skin binding id."));
                    continue;
                }

                if (!seenIds.Add(binding.DefaultId))
                {
                    diagnostics.Add(new GPUIPaletteDiagnostic(
                        GPUIPaletteDiagnosticSeverity.Warning,
                        $"Palette contains duplicate default Skin binding id '{binding.DefaultId}'."));
                }

                if (binding.Skin == null)
                {
                    diagnostics.Add(new GPUIPaletteDiagnostic(
                        GPUIPaletteDiagnosticSeverity.Info,
                        $"Default Skin binding '{binding.DefaultId}' has no Skin assigned."));
                }
                else if (!IsCompatibleDefaultSkin(binding.DefaultId, binding.Skin))
                {
                    diagnostics.Add(new GPUIPaletteDiagnostic(
                        GPUIPaletteDiagnosticSeverity.Warning,
                        $"Default Skin binding '{binding.DefaultId}' expects {ExpectedDefaultSkinName(binding.DefaultId)} but references {binding.Skin.GetType().Name}."));
                }
            }
        }

        private static void AnalyzeReplacementBindings(GPUIPalette palette, List<GPUIPaletteDiagnostic> diagnostics)
        {
            HashSet<GPUISkinKey> seenKeys = new HashSet<GPUISkinKey>();
            foreach (GPUISkinReplacementBinding binding in palette.Replacements)
            {
                if (binding.Key == null)
                {
                    diagnostics.Add(new GPUIPaletteDiagnostic(
                        GPUIPaletteDiagnosticSeverity.Warning,
                        "Palette contains a replacement binding with no Skin Key."));
                    continue;
                }

                if (!seenKeys.Add(binding.Key))
                {
                    diagnostics.Add(new GPUIPaletteDiagnostic(
                        GPUIPaletteDiagnosticSeverity.Warning,
                        $"Palette contains duplicate replacement binding for Skin Key '{binding.Key.name}'."));
                }

                if (binding.Skin == null)
                {
                    diagnostics.Add(new GPUIPaletteDiagnostic(
                        GPUIPaletteDiagnosticSeverity.Info,
                        $"Replacement binding for Skin Key '{binding.Key.name}' has no Skin assigned."));
                }
                else if (binding.Skin.SkinKey != null && binding.Skin.SkinKey != binding.Key)
                {
                    diagnostics.Add(new GPUIPaletteDiagnostic(
                        GPUIPaletteDiagnosticSeverity.Warning,
                        $"Replacement binding for Skin Key '{binding.Key.name}' references Skin '{binding.Skin.name}' with different Skin Key '{binding.Skin.SkinKey.name}'."));
                }
            }
        }

        private static bool IsCompatibleDefaultSkin(string defaultId, GPUISkin skin)
        {
            System.Type expectedType = ExpectedDefaultSkinType(defaultId);
            return expectedType == null || expectedType.IsInstanceOfType(skin);
        }

        private static string ExpectedDefaultSkinName(string defaultId)
        {
            System.Type expectedType = ExpectedDefaultSkinType(defaultId);
            return expectedType != null ? expectedType.Name : "a compatible Skin";
        }

        private static System.Type ExpectedDefaultSkinType(string defaultId)
        {
            switch (defaultId)
            {
                case GPUIDefaultSkinIds.Text:
                    return typeof(GPUITextSkin);
                case GPUIDefaultSkinIds.Image:
                    return typeof(GPUIImageSkin);
                case GPUIDefaultSkinIds.Icon:
                    return typeof(GPUIIconSkin);
                case GPUIDefaultSkinIds.Surface:
                    return typeof(GPUISurfaceSkin);
                case GPUIDefaultSkinIds.Button:
                    return typeof(GPUIButtonSkin);
                case GPUIDefaultSkinIds.Toggle:
                    return typeof(GPUIToggleSkin);
                case GPUIDefaultSkinIds.Slider:
                    return typeof(GPUISliderSkin);
                case GPUIDefaultSkinIds.Dropdown:
                    return typeof(GPUIDropdownSkin);
                case GPUIDefaultSkinIds.Input:
                    return typeof(GPUIInputSkin);
                case GPUIDefaultSkinIds.Tabs:
                    return typeof(GPUIButtonSkin);
                case GPUIDefaultSkinIds.ScrollView:
                    return typeof(GPUIScrollViewSkin);
                case GPUIDefaultSkinIds.Window:
                case GPUIDefaultSkinIds.Modal:
                    return typeof(GPUIWindowSkin);
                case GPUIDefaultSkinIds.Tooltip:
                    return typeof(GPUITooltipSkin);
                case GPUIDefaultSkinIds.Toast:
                    return typeof(GPUIToastSkin);
                case GPUIDefaultSkinIds.Badge:
                    return typeof(GPUIBadgeSkin);
                case GPUIDefaultSkinIds.Progress:
                    return typeof(GPUIProgressSkin);
                default:
                    return null;
            }
        }
    }

    public readonly struct GPUIPaletteDiagnostic
    {
        public GPUIPaletteDiagnostic(GPUIPaletteDiagnosticSeverity severity, string message)
        {
            Severity = severity;
            Message = message;
        }

        public GPUIPaletteDiagnosticSeverity Severity { get; }
        public string Message { get; }
    }

    public enum GPUIPaletteDiagnosticSeverity
    {
        Info,
        Warning,
        Error
    }
}
