using System;
using System.Collections.Generic;
using WandEnhancer.Core.Js;
using WandEnhancer.Models;

namespace WandEnhancer.Core
{
    public class EnhancerConfig : Dictionary<EPatchType, EnhancerConfig.PatchEntry[]>
    {
        private static readonly EnhancerConfig _instance = new EnhancerConfig();
        public static EnhancerConfig GetInstance() => _instance;

        public bool AutoPatch { get; set; }
        public string SelectedPatch { get; set; } = string.Empty;

        public class PatchEntry
        {
            public string Id { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string Pattern { get; set; } = string.Empty;
            public string Replacement { get; set; } = string.Empty;
            public bool Applied { get; set; }
            public bool IsResolved { get; set; }
            public bool CapabilityDetected { get; set; }
            public string[] CapabilityHints { get; set; } = Array.Empty<string>();
            public string[] SearchHints { get; set; } = Array.Empty<string>();
            public string[] CandidateFileNames { get; set; } = Array.Empty<string>();
            internal Func<JsCursor, int> Locate { get; set; }
        }
    }
}
