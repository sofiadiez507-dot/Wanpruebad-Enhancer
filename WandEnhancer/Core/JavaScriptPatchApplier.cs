using System;
using System.Collections.Generic;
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

        public static bool CanSearchFile(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return false;

            return fileName.EndsWith(".js", StringComparison.OrdinalIgnoreCase)
                || fileName.EndsWith(".cjs", StringComparison.OrdinalIgnoreCase)
                || fileName.EndsWith(".mjs", StringComparison.OrdinalIgnoreCase);
        }

        public static bool CanSearchFile(string fileName, object targetOrFilter)
        {
            return CanSearchFile(fileName);
        }

        public static string FormatLabel(EnhancerConfig.PatchEntry patch)
        {
            if (patch == null)
                return string.Empty;

            return !string.IsNullOrEmpty(patch.Id) ? patch.Id : (patch.Pattern ?? "patch");
        }

        public static string FormatLabel(EPatchType patchType, EnhancerConfig.PatchEntry patch)
        {
            string label = FormatLabel(patch);
            return string.IsNullOrEmpty(label) ? patchType.ToString() : $"{patchType}: {label}";
        }

        public static string FormatLabel(string id, string description = null)
        {
            return string.IsNullOrEmpty(description) ? (id ?? string.Empty) : $"{id}: {description}";
        }

        public string ApplyPatches(string source, IEnumerable<EnhancerConfig.PatchEntry> patches)
        {
            return Apply(source, patches);
        }

        public string Apply(string source, string fileName, EnhancerConfig.PatchEntry patch, object context, out string detail)
        {
            detail = null;
            if (string.IsNullOrEmpty(source) || patch == null)
                return source;

            string updated = ApplySingle(source, patch, out detail);
            return updated;
        }

        public string Apply(string source, string fileName, EnhancerConfig.PatchEntry patch, object context, out bool applied)
        {
            string updated = ApplySingle(source, patch, out _);
            applied = !ReferenceEquals(updated, source) && updated != source;
            return updated;
        }

        public static string Apply(string source, IEnumerable<EnhancerConfig.PatchEntry> patches)
        {
            if (string.IsNullOrEmpty(source) || patches == null)
                return source;

            string result = source;
            foreach (var patch in patches)
            {
                result = ApplySingle(result, patch, out _);
            }
            return result;
        }

        private static string ApplySingle(string source, EnhancerConfig.PatchEntry patch, out string detail)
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
                detail = $"Applied {FormatLabel(patch)} at offset {offset}";
                return updated;
            }

            return source;
        }
    }
}
