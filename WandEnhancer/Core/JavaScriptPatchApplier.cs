using System;
using System.Collections.Generic;
using WandEnhancer.Core.Js;

namespace WandEnhancer.Core
{
    public class JavaScriptPatchApplier
    {
        public string ApplyPatches(string source, IEnumerable<EnhancerConfig.PatchEntry> patches)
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

            return PatchPayload.ApplyEdits(source, edits.ToArray());
        }
    }
}
