using System.Buffers;
using System.Collections.Frozen;

var ids = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { ["A"] = 1 };
var snapshot = ids.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
Require(snapshot["a"] == 1, "Frozen lookup");

var letters = SearchValues.Create("AB");
Require("ZA".AsSpan().ContainsAny(letters), "Character search");
Require(TryResolve(ids, "a", out int id) && id == 1, "Lookup");
var custom = new Dictionary<string, int>(new Keys()) { ["A"] = 1 };
Require(TryResolve(custom, "a", out id) && id == 1, "Custom comparer fallback");

#if NET9_0_OR_GREATER
var words = SearchValues.Create(["red", "blue"], StringComparison.Ordinal);
Require("dark blue".AsSpan().ContainsAny(words), "Multi-string search");
Require(ids.TryGetAlternateLookup<ReadOnlySpan<char>>(out _), "Built-in comparer");
Require(!custom.TryGetAlternateLookup<ReadOnlySpan<char>>(out _), "Custom comparer");
#endif

#if NET10_0_OR_GREATER
string?[] left = ["a", "b", null];
string?[] right = ["a", "a", "d", null];
var matches = left.LeftJoin(right, x => x, x => x, (a, b) => (a, b));
Require(matches.SequenceEqual([("a", "a"), ("a", "a"), ("b", null), (null, null)]), "Left join");
var rightRows = left.RightJoin(right, x => x, x => x, (a, b) => (a, b));
Require(rightRows.SequenceEqual([("a", "a"), ("a", "a"), (null, "d"), (null, null)]), "Right join");
#endif

#if NET11_0_OR_GREATER
var pairs = left.FullJoin(right, x => x, x => x, (a, b) => (a, b)).ToArray();
Require(pairs.Length == 6 && pairs.Count(p => p == (null, null)) == 2
    && pairs.Count(p => p == ("a", "a")) == 2
    && pairs.Contains(("b", null)) && pairs.Contains((null, "d")), "Full join");
#endif

Console.WriteLine($"API checks passed on {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}");

static bool TryResolve(Dictionary<string, int> ids, ReadOnlySpan<char> key, out int value)
{
#if NET9_0_OR_GREATER
    if (ids.TryGetAlternateLookup<ReadOnlySpan<char>>(out var lookup))
        return lookup.TryGetValue(key, out value);
#endif
    return ids.TryGetValue(key.ToString(), out value);
}

static void Require(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

sealed class Keys : IEqualityComparer<string>
{
    public bool Equals(string? x, string? y) => StringComparer.OrdinalIgnoreCase.Equals(x, y);
    public int GetHashCode(string key) => StringComparer.OrdinalIgnoreCase.GetHashCode(key);
}
