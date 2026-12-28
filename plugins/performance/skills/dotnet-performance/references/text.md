# Text, parsing and serialization

Use [W6 and M10](books.md) and [T, R9–R11](source-map.md). Decide what must become an owned string, how long it lives, and which comparisons and encodings the format defines.

## Parse only what the caller needs

For a short UI string a split or substring can be the clearest choice. For repeated headers, find delimiters once and slice `ReadOnlySpan<char>` over existing text. Stop at the required field. A range on a string or array can create a copy. A range on a span is a view. Materialize the small field if it must live independently of a large or reusable buffer. Check a null string before converting when null and empty differ.

Use the grammar's culture, number style and units. TryParse avoids exceptions for expected misses but can be more permissive than a wire format. For example, validate **each** ASCII digit for a digits-only field, even when using NumberStyles.None. Check overflow and any trailing characters including NUL. For prefix parsers such as Utf8Parser require the correct bytes consumed. Assign output values after the whole record succeeds. A CSV delimiter inside quotes, an escaped quote or a newline in a field needs a real CSV parser.

On .NET 9 with C# 13 or later, an existing dictionary can often answer without allocating a string for each span key. With an arbitrary comparer guard the optimization. Here the input is already validated.

```csharp
static bool TryResolve(Dictionary<string, int> ids, ReadOnlySpan<char> key, out int value)
{
    if (ids.TryGetAlternateLookup<ReadOnlySpan<char>>(out var lookup))
        return lookup.TryGetValue(key, out value);

    return ids.TryGetValue(key.ToString(), out value);
}
```

For many fields try obtaining the alternate view once per batch. New stored keys still require ownership. On earlier targets use ordinary keys or an existing string. Use ordinal or ordinal-ignore-case for identifiers **when specified**, linguistic comparison for human text as appropriate. Avoid allocating normalized keys just to compare. Casing, Unicode normalization, accent handling and database collation can encode different contracts.

## Construct or scan

- Prefer interpolation or concatenation for a few known pieces. Compiler lowering varies with operand types and target overloads. For successive additions in a loop, repeated copying of the growing prefix can become quadratic. Use Join for a sequence, a reasonably sized StringBuilder for variable assembly or write directly to the destination. A builder still pays for the final string.
- When formatting directly into existing space, use TryFormat and honor the success flag and written count. Retry with a bounded larger destination or a simple allocating fallback. Consider string.Create for a measured path with a cheaply known exact length. Fill all positions and preserve format providers.
- Prefer StartsWith, IndexOf, Contains or a span search for simple tests. For repeated searches with the same delimiter set amortize SearchValues creation over many scans (.NET 8 byte/char, .NET 9 adds string needles). Do not build a search plan per small input.
- For repeated fixed patterns consider GeneratedRegex (.NET 7+, compatible SDK and partial declaration). Compare startup, code size and throughput against a reused regex. For untrusted input bound lengths and time. Check NonBacktracking feature support and capture differences. Generation alone does not prevent catastrophic backtracking.

## Cross a byte boundary once

Stay in UTF-8 when the protocol, parser and destination support it. Keep a stateful decoder across split multibyte characters and flush the final block using the required invalid-input policy. Do not treat bytes, UTF-16 code units, Unicode scalars and user-perceived characters as interchangeable lengths.

For JSON, reuse configured JsonSerializerOptions after configuration. Prefer typed serialization and existing contracts. Source-generated metadata can reduce reflection and startup cost and helps trimming or Native AOT. Fast-path serialization has option and operation limits. Test the deployed mode, converters, number handling, naming, null/default policy and escaping. Keep a DOM for genuine random access. Dispose JsonDocument and clone an element that must survive it.

For large streams consider DeserializeAsyncEnumerable where the shape fits. For a measured selective parser use Utf8JsonReader with a synchronous parse step, carry JsonReaderState plus unconsumed bytes across reads and set the final-block flag accurately. Handle segmented values, escaped tokens, BOM policy and incomplete input. Bound token size, whitespace runs, nesting and total body size. Do not advance or return memory while a token still aliases it. Exercise every split around delimiters and multibyte sequences, malformed tails, cancellation and destination failures. Compare throughput **and** peak live data to the straightforward serializer.
