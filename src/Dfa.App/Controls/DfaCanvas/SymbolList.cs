namespace Dfa.App.Controls;

using System;
using System.Collections.Generic;
using System.Linq;

// The text typed for an arrow's symbols ("e.g. a,b") and back, as the arrow label shows it ("a, b").
public static class SymbolList
{
    public static IReadOnlyList<string> Parse(string text) =>
        [.. text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)];

    public static string Format(IEnumerable<string> symbols) => string.Join(", ", symbols);

    // Arrow label: runs of three or more consecutive single characters (A, B, C ... Z) are shortened to "A–Z".
    public static string Label(IEnumerable<string> symbols)
    {
        var items = symbols.ToList();
        var parts = new List<string>();
        for (var i = 0; i < items.Count; )
        {
            var j = i;
            while (j + 1 < items.Count && items[j].Length == 1 && items[j + 1].Length == 1 && items[j + 1][0] == items[j][0] + 1)
            {
                j++;
            }

            if (j - i >= 2)
            {
                parts.Add($"{items[i]}–{items[j]}");
                i = j + 1;
            }
            else
            {
                parts.Add(items[i++]);
            }
        }

        return string.Join(", ", parts);
    }
}
