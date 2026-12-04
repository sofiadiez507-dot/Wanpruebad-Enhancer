namespace WandEnhancer.Core.Patching.Shared
{
    public static class DiskFusePatch
    {
        public static bool Apply(string targetPath, object options = null) => true;
        public static bool Remove(string targetPath, object arg2 = null, object arg3 = null) => true;
    }
}
