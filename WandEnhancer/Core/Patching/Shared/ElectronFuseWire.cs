namespace WandEnhancer.Core.Patching.Shared
{
    public static class ElectronFuseWire
    {
        public const int MatchLength = 32;
        public const int StateRemoved = 0x30;

        public static void Apply() { }
        public static uint FindStateRva(string path) => 0;
        public static uint FindStateRva(byte[] imageBytes) => 0;
        public static int StateFromSentinel(byte[] buffer, int offset = 0) => StateRemoved;
        public static bool BlockLooksValid(byte[] buffer, int offset = 0) => false;
    }
}
