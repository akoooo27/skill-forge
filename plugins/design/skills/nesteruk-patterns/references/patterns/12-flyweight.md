# Flyweight (ch12, pp. 219–226)

**Intent in the book.** A space-saving technique (Summary, p. 226). The book also calls a flyweight a token or a cookie: a short-lived object that works as a "smart reference" to larger data kept somewhere else (pp. 219, 221). It is used when you have a very large number of very similar objects and want to minimize the memory they take (p. 219).

## Use it when

- Very many objects repeat the same values (e.g. common first and last names), which can be stored once and referred to by index (pp. 219–221).
- Per-element attribute arrays (one flag per character, one array per formatting type) waste memory even when unused and are hard to maintain when the data changes (pp. 222–223).
- Native code owns an object and the managed side only needs to refer back to it: return a token instead of serializing the object, so that only one side manages its lifetime (pp. 225–226).

## Do not use it, or use something lighter, when

- **The chapter states no explicit "do not use" criterion.** The book's own stance is to measure: memory savings are "unscientific (but indicative)" and "may vary drastically between different .NET platform incarnations" (pp. 221–222). The skill's rule is: no Flyweight without a measured memory problem.
- You need to describe a slice of an array or string: .NET already has `Span<T>`, "the principal flyweight-like object" (p. 226).
- Interop only passes numbers or arrays: .NET can pin arrays, no token is needed (p. 225).

## Forms the book shows

| Form | What it is | Use when | Book's verdict | Pages |
|---|---|---|---|---|
| Hidden flyweight (shared store + indices) | Instances keep small indices into a static store of distinct values; the public API is unchanged | Many objects repeat the same strings/values | Client does not know a flyweight is in use | 219–222 |
| Range flyweight | Small `TextRange` objects (start, end, flags) instead of per-element arrays | Formatting or annotating parts of a large sequence | Saves memory "in the long run"; the book's version is "fairly inefficient" | 222–225 |
| Interop token | A handle (id, pointer) returned to managed code instead of the object | Native side owns object lifetime | Copies of tokens may need reference counting: "extra complexity" | 225–226 |
| `Span<T>` | Built-in view over part of an array | Slicing without copying | "the principal flyweight-like object" in .NET | 226 |

The book does not use the GoF terms "intrinsic" and "extrinsic" state and does not show a separate flyweight-factory class. The get-or-add logic sits inside the constructor (p. 220).

## Pitfalls the book names

- Results are platform-dependent; measure with a memory profiler (pp. 221–222).
- Checking every character against every range is inefficient (p. 225).
- Interop tokens bring lifetime problems: copied tokens lead to reference counting, stale tokens need validity checks (p. 226).
- The book does not discuss the thread safety or lookup cost of a shared static store. Say so if it matters.

## Neighbours

- **Singleton**: the book never compares them. See `../neighbours.md` §7.
- **Proxy**: the hollow `Creature` struct in ch13 (a container reference plus an index) looks like the index-as-flyweight idea, but the book does not connect them (pp. 233–234).

## Minimal implementation

Hidden flyweight, rewritten from User Names (pp. 219–221). The client still writes `new User("John Smith")`. C# 10.

```csharp
public sealed class User
{
    private static readonly List<string> Parts = new();
    private readonly int[] _names;

    public User(string fullName)
    {
        _names = fullName.Split(' ').Select(GetOrAdd).ToArray();
    }

    public string FullName => string.Join(" ", _names.Select(i => Parts[i]));

    private static int GetOrAdd(string part)
    {
        int index = Parts.IndexOf(part);
        if (index != -1)
        {
            return index;
        }

        Parts.Add(part);
        return Parts.Count - 1;
    }
}
```

Range flyweight, rewritten from Text Formatting (pp. 223–225): formatting is stored per range, not per character.

```csharp
using System.Text;

public sealed class FormattedText
{
    private readonly string _plainText;
    private readonly List<TextRange> _formatting = new();

    public FormattedText(string plainText) => _plainText = plainText;

    public TextRange GetRange(int start, int end)
    {
        var range = new TextRange(start, end);
        _formatting.Add(range);
        return range;
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        for (int i = 0; i < _plainText.Length; i++)
        {
            char c = _plainText[i];
            bool upper = _formatting.Any(r => r.Covers(i) && r.Capitalize);
            sb.Append(upper ? char.ToUpperInvariant(c) : c);
        }

        return sb.ToString();
    }

    public sealed class TextRange
    {
        public TextRange(int start, int end)
        {
            Start = start;
            End = end;
        }

        public int Start { get; }
        public int End { get; }
        public bool Capitalize { get; set; }

        public bool Covers(int position) => position >= Start && position <= End;
    }
}
```
