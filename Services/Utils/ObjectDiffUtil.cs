using Services.Modals;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;

namespace Services.Utils
{

    public static class ObjectDiffUtil
    {
        public static List<AuditChange> Diff(JsonElement? before, JsonElement? after, bool includeUnchanged = false)
        {
            var changes = new List<AuditChange>();

            JsonElement? beforeObj = (before.HasValue && before.Value.ValueKind == JsonValueKind.Object)
                ? before.Value
                : (JsonElement?)null;

            JsonElement? afterObj = (after.HasValue && after.Value.ValueKind == JsonValueKind.Object)
                ? after.Value
                : (JsonElement?)null;

            var beforeDict = beforeObj?.EnumerateObject()
                .ToDictionary(p => p.Name, p => p.Value, StringComparer.OrdinalIgnoreCase)
                ?? new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);

            var afterDict = afterObj?.EnumerateObject()
                .ToDictionary(p => p.Name, p => p.Value, StringComparer.OrdinalIgnoreCase)
                ?? new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
            var keys = new HashSet<string>(beforeDict.Keys, StringComparer.OrdinalIgnoreCase);
            foreach (var k in afterDict.Keys) keys.Add(k);

            foreach (var key in keys)
            {
                beforeDict.TryGetValue(key, out var beforeVal);
                afterDict.TryGetValue(key, out var afterVal);

                var b = ConvertElement(beforeVal);
                var a = ConvertElement(afterVal);

                bool different = !AreEqual(b, a);
                if (different || includeUnchanged)
                {
                    changes.Add(new AuditChange
                    {
                        Column = key,
                        OldValue = b,
                        NewValue = a
                    });
                }
            }

            return changes;
        }

        private static string? ConvertElement(JsonElement element)
        {
            return element.ValueKind switch
            {
                JsonValueKind.Null => null,
                JsonValueKind.Undefined => null,
                _ => element.ToString()
            };
        }

        private static bool AreEqual(string? left, string? right)
        {
            return string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
        }

    }

}
