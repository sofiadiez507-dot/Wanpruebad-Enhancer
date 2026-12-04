namespace WandEnhancer.Core
{
    public class EnhancerConfig
    {
        public bool AutoPatch { get; set; }
        public string SelectedPatch { get; set; } = string.Empty;

        public class PatchEntry
        {
            public string Id { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public string Pattern { get; set; } = string.Empty;
            public string Replacement { get; set; } = string.Empty;
        }
    }
}
