using System.Globalization;
using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
[ShortRunJob]
public class ParseBenchmarks
{
    private static readonly string[] Manifest =
    [
        "east-ramp|36", "WEST-RAMP|+18", "east-ramp|-3", "north-ramp|128",
        "west-ramp|0", "unknown-ramp|8", "west-ramp|4|5", "north-ramp|40"
    ];

    private static readonly Dictionary<string, int> Lanes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["east-ramp"] = 1,
        ["west-ramp"] = 2,
        ["north-ramp"] = 3
    };

    private static readonly Dictionary<string, int>.AlternateLookup<ReadOnlySpan<char>> SpanLanes =
        Lanes.GetAlternateLookup<ReadOnlySpan<char>>();

    [Benchmark(Baseline = true)]
    public long SplitAndLookup() => SumManifest(ParseSplit);

    [Benchmark]
    public long SliceAndLookupString() => SumManifest(ParseSlice);

    [Benchmark]
    public long SliceAndLookupSpan() => SumManifest(ParseAlternate);

    private static long SumManifest(Func<string, (int Lane, int Units)?> parse)
    {
        long checksum = 0;
        foreach (string line in Manifest)
        {
            if (parse(line) is { } entry)
                checksum += (long)entry.Lane * entry.Units;
        }

        return checksum;
    }

    private static (int Lane, int Units)? ParseSplit(string line)
    {
        string[] parts = line.Split('|');
        if (parts.Length == 2 && TryParseUnits(parts[1], out int units) &&
            Lanes.TryGetValue(parts[0], out int lane))
            return (lane, units);

        return null;
    }

    private static (int Lane, int Units)? ParseSlice(string line)
    {
        ReadOnlySpan<char> text = line;
        int separator = text.IndexOf('|');
        if (separator >= 0 && TryParseUnits(text[(separator + 1)..], out int units) &&
            Lanes.TryGetValue(text[..separator].ToString(), out int lane))
            return (lane, units);

        return null;
    }

    private static (int Lane, int Units)? ParseAlternate(string line)
    {
        ReadOnlySpan<char> text = line;
        int separator = text.IndexOf('|');
        if (separator >= 0 && TryParseUnits(text[(separator + 1)..], out int units) &&
            SpanLanes.TryGetValue(text[..separator], out int lane))
            return (lane, units);

        return null;
    }

    private static bool TryParseUnits(ReadOnlySpan<char> text, out int units) =>
        int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out units);

    internal static void Verify()
    {
        (string Line, (int Lane, int Units)? Expected)[] cases =
        [
            ("WEST-RAMP|+18", (2, 18)), ("east-ramp|-3", (1, -3)),
            ("east-ramp|-2147483648", (1, int.MinValue)), ("east-ramp|2147483647", (1, int.MaxValue)),
            ("unknown-ramp|8", null), ("east-ramp|2147483648", null), ("east-ramp| 1", null),
            ("east-ramp|", null), ("|1", null), ("east-ramp", null), ("", null), ("east-ramp|4|5", null)
        ];
        foreach (var (line, expected) in cases)
        {
            Check.Equal(expected, ParseSplit(line));
            Check.Equal(expected, ParseSlice(line));
            Check.Equal(expected, ParseAlternate(line));
        }

        var sample = new ParseBenchmarks();
        Check.Equal(573L, sample.SplitAndLookup());
        Check.Equal(573L, sample.SliceAndLookupString());
        Check.Equal(573L, sample.SliceAndLookupSpan());
    }
}
