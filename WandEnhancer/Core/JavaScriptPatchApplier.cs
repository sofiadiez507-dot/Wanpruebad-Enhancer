using System;
using System.Collections.Generic;
using System.Linq;
using WandEnhancer.Core.Js;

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

        public static string FormatLabel(EnhancerConfig.PatchEntry patch)
        {
            if (patch == null)
                return string.Empty;

            return !string.IsNullOrEmpty(patch.Id) ? patch.Id : (patch.Pattern ?? "patch");
        }

        public static string FormatLabel(string id, string description = null)
        {
            return string.IsNullOrEmpty(description) ? (id ?? string.Empty) : $"{id}: {description}";
        }

        public string ApplyPatches(string source, IEnumerable<EnhancerConfig.PatchEntry> patches)
        {
            return Apply(source, patches);
        }

        public string Apply(string source, IEnumerable<EnhancerConfig.PatchEntry> patches, string fileName = null, object arg4 = null, object arg5 = null)
        {
            return Apply(source, patches);
        }

        public static string Apply(string source, IEnumerable<EnhancerConfig.PatchEntry> patches)
        {
            if (string.IsNullOrEmpty(source) || patches == null)
                return source;

            var edits = new List<JsEdit>();
            foreach (var patch in patches)
            {
                if (patch == null)
                    continue;

                if (patch.Locate != null)
                {
                    var cursor = new JsCursor(source);
                    int offset = patch.Locate(cursor);
                    if (offset >= 0 && !string.IsNullOrEmpty(patch.Pattern))
                    {
                        edits.Add(new JsEdit(offset, patch.Pattern.Length, patch.Replacement ?? string.Empty));
                        patch.Applied = true;
                        patch.IsResolved = true;
                    }
                }
                else if (!string.IsNullOrEmpty(patch.Pattern))
                {
                    int idx = source.IndexOf(patch.Pattern, StringComparison.Ordinal);
                    if (idx >= 0)
                    {
                        edits.Add(new JsEdit(idx, patch.Pattern.Length, patch.Replacement ?? string.Empty));
                        patch.Applied = true;
                        patch.IsResolved = true;
                    }
                }
            }

            if (edits.Count == 0)
                return source;

            string result = source;
            foreach (var edit in edits.OrderByDescending(e => e.Offset))
            {
                if (edit.Offset >= 0 && edit.Offset + edit.Length <= result.Length)
                {
                    result = result.Substring(0, edit.Offset)
                           + (edit.Replacement ?? string.Empty)
                           + result.Substring(edit.Offset + edit.Length);
                }
            }

            return result;
        }
    }
}
