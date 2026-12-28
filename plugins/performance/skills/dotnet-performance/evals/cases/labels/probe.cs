foreach (var comparer in new IEqualityComparer<string>[] { StringComparer.Ordinal, StringComparer.OrdinalIgnoreCase, new Custom() })
{
    var map = new Dictionary<string,int>(comparer) { ["Ab"] = -1, ["A1"] = 1, [""] = 3 };
    foreach (var frame in new string?[] { null, "", "Ab=;", "=3;", "Ab=4", "Ab=3 ;", "Ab=+1;", "Ab= 2;", "A1=8;", "Ab=2\0;", "Ab=2147483648;", "Ab=٣;", "C=2;", "Ab=3x;", "Ab=00+2;" })
        if (Label.TryRead(frame, map, out int id, out int count) || id != 0 || count != 0) throw new Exception(frame);
    if (!Label.TryRead("Ab=0002147483647;=;", map, out var key, out var value) || key != -1 || value != int.MaxValue)
        throw new Exception("Valid");
    bool found = Label.TryRead("ab=0;", map, out key, out value);
    if (found != comparer.Equals("ab", "Ab") || key != (found ? -1 : 0) || value != 0)
        throw new Exception("Comparer");
    if (!Label.TryRead("Ab=17;trailing;text", map, out key, out value) || key != -1 || value != 17)
        throw new Exception("Rest");
}
Console.WriteLine("PROBE_OK");
sealed class Custom : IEqualityComparer<string>
{
    public bool Equals(string? x, string? y) => StringComparer.OrdinalIgnoreCase.Equals(x, y);
    public int GetHashCode(string x) => StringComparer.OrdinalIgnoreCase.GetHashCode(x);
}
