using System;
using WandEnhancer.Core.Js;
using WandEnhancer.Models;

namespace WandEnhancer.Core
{
    public class JavaScriptPatchApplier
    {
        private readonly object _config;

        public JavaScriptPatchApplier() { }

        public JavaScriptPatchApplier(object config)
        {
            _config = config;
        }

        public static bool CanSearchFile(string fileName, object targetOrFilter = null)
        {
            if (string.IsNullOrEmpty(fileName))
                return false;

            return fileName.EndsWith(".js", StringComparison.OrdinalIgnoreCase)
                || fileName.EndsWith(".cjs", StringComparison.OrdinalIgnoreCase)
                || fileName.EndsWith(".mjs", StringComparison.OrdinalIgnoreCase);
        }

        public static string FormatLabel(EPatchType patchType, EnhancerConfig.PatchEntry patch)
        {
            string label = patch == null
                ? string.Empty
                : (!string.IsNullOrEmpty(patch.Id) ? patch.Id : (patch.Pattern ?? "patch"));

            return string.IsNullOrEmpty(label) ? patchType.ToString() : $"{patchType}: {label}";
        }

        public string Apply(string source, string fileName, EnhancerConfig.PatchEntry patch, object context, out string detail)
        {
            detail = null;
            if (string.IsNullOrEmpty(source) || patch == null)
                return source;

            int offset = -1;
            if (patch.Locate != null)
            {
                var cursor = new JsCursor(source);
                offset = patch.Locate(cursor);
            }
            else if (!string.IsNullOrEmpty(patch.Pattern))
            {
                offset = source.IndexOf(patch.Pattern, StringComparison.Ordinal);
            }

            if (offset >= 0 && !string.IsNullOrEmpty(patch.Pattern) && offset + patch.Pattern.Length <= source.Length)
            {
                string replacement = patch.Replacement ?? string.Empty;
                string updated = source.Substring(0, offset) + replacement + source.Substring(offset + patch.Pattern.Length);
                patch.Applied = true;
                patch.IsResolved = true;
                detail = $"Applied {FormatLabel(EPatchType.Asar, patch)} at offset {offset}";
                return updated;
            }

            return source;
        }
    }
}
