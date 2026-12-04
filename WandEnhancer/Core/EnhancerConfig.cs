using System;
using System.Collections.Generic;

namespace WandEnhancer.Core
{
    public class EnhancerConfig
    {
        private static readonly EnhancerConfig _instance = new EnhancerConfig();
        public static EnhancerConfig GetInstance() => _instance;

        public bool AutoPatch { get; set; }
        public string SelectedPatch { get; set; } = string.Empty;
        public List<PatchEntry> Patches { get; set; } = new List<PatchEntry>();

        public class PatchEntry
        {
            public string Id { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string Pattern { get; set; } = string.Empty;
            public string Replacement { get; set; } = string.Empty;
            public bool Applied { get; set; }
            public bool CapabilityDetected { get; set; }
            public string[] CapabilityHints { get; set; } = Array.Empty<string>();
            public string[] SearchHints { get; set; } = Array.Empty<string>();
            public string[] CandidateFileNames { get; set; } = Array.Empty<string>();
            public Func<string, int> Locate { get; set; }
        }
    }
}
