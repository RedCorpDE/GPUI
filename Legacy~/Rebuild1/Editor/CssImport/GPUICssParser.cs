using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace RedCorp.GPUI.Editor
{
    public sealed class GPUICssParser
    {
        private static readonly Regex RuleRegex = new Regex(@"(?<selector>[^{}]+)\{(?<body>[^{}]+)\}", RegexOptions.Compiled);
        private static readonly Regex PropertyRegex = new Regex(@"(?<name>[-\w]+)\s*:\s*(?<value>[^;]+);?", RegexOptions.Compiled);

        public IReadOnlyList<GPUICssRule> Parse(string css)
        {
            List<GPUICssRule> rules = new List<GPUICssRule>();
            if (string.IsNullOrWhiteSpace(css))
                return rules;

            css = StripComments(css);
            foreach (Match ruleMatch in RuleRegex.Matches(css))
            {
                GPUICssRule rule = new GPUICssRule(ruleMatch.Groups["selector"].Value.Trim());
                string body = ruleMatch.Groups["body"].Value;
                foreach (Match propertyMatch in PropertyRegex.Matches(body))
                    rule.Properties[propertyMatch.Groups["name"].Value.Trim()] = propertyMatch.Groups["value"].Value.Trim();
                rules.Add(rule);
            }

            return rules;
        }

        private static string StripComments(string css)
        {
            return Regex.Replace(css, @"/\*.*?\*/", string.Empty, RegexOptions.Singleline);
        }
    }

    public sealed class GPUICssRule
    {
        public GPUICssRule(string selector)
        {
            Selector = selector;
        }

        public string Selector { get; }
        public Dictionary<string, string> Properties { get; } = new Dictionary<string, string>();
    }
}
