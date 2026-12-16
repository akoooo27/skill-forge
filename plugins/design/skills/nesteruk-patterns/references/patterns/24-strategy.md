# Strategy (ch24, pp. 401–410)

**Intent in the book.** Define the skeleton of an algorithm and use *composition* to supply the details of a particular strategy (Summary, p. 410). Example: rendering a list as Markdown or HTML follows the same steps (start, each item, end), and a strategy per format is fed into "a general, non-changing algorithm" (p. 401). It comes in dynamic (runtime-replaceable) and static (generics-based) incarnations (p. 401).

## Use it when

- An algorithm has fixed steps and some steps vary by variant (output format) (p. 401).
- The variant must be switchable at runtime, for example from a UI setting: dynamic strategy (pp. 404, 410).
- A type needs more than one ordering or equality rule: its single `CompareTo`/`Equals` is not enough, so supply an `IComparer<T>`/`IEqualityComparer<T>` or a lambda (Equality and Comparison Strategies, pp. 406–408). This is "the most well-known use of the Strategy pattern inside .NET" (p. 406).

## Do not use it, or use something lighter, when

- A one-off ordering: pass a lambda to `Sort` instead of writing a comparer class (p. 407).
- The context has a single operation: a function that takes functions is the idiomatic form, at the cost of a signature that "gives absolutely no hints" about what to pass (Functional Strategy, pp. 408–409).
- The choice is made once at compile time: a generic type parameter (static strategy) (pp. 404–405).
- **The chapter makes no remark that Strategy is over-engineering.** Whether a single variant justifies an interface is the skill's gate (`../decision-guide.md` §1), not the book's statement.

## Forms the book shows

| Form | What it is | Use when | Book's verdict | Pages |
|---|---|---|---|---|
| Dynamic strategy | Context holds an `IListStrategy` reference that can be replaced | Choice changes at runtime | Main form | 401–404 |
| Static strategy | `TextProcessor<TStrategy> where TStrategy : IListStrategy, new()` | Choice fixed per instance at compile time | Cannot change midstream | 404–405 |
| BCL comparison/equality | `IComparable<T>`, `IComparer<T>`, `IEquatable<T>`, `IEqualityComparer<T>`, lambdas | Ordering and equality rules | Three options, "Your choice!"; keep common comparers as static members of the class | 406–408 |
| Functional strategy | Higher-order function receiving the varying parts | Single operation | "idiomatic (i.e., the right thing to do)" but less self-documenting | 408–409 |
| Declarative strategy | Attributes read by a framework, container or IL weaver | Framework already supplies the mechanism | Fixed at compile time unless read by reflection | 409–410 |

Dynamic or static: "It's really up to you" (p. 410).

## Pitfalls the book names

- A static strategy is baked into the type; switching means another instance (p. 405).
- A class has only one default `CompareTo`; varying orderings need comparers or lambdas (p. 407).
- The functional signature does not tell the caller what to provide (p. 409).

## Neighbours

- **Template Method**: "Strategy and Template Method do the same thing in different ways" (Part IV introduction, p. 259). Strategy uses composition (static or dynamic); Template Method uses inheritance and "can only be static" (ch25, pp. 402, 411, 416).
- **State**: the book never compares them. See `../neighbours.md` §1 (this skill's reading).
- **Decorator**: Decorator Cycle Policies combine Dynamic Decorator and Strategy (ch10, p. 194).

## Minimal implementation

Dynamic strategy, with the strategy injected rather than chosen by an enum inside the context (the book's context picks from an enum, p. 404; injecting it is the same composition). C# 10.

```csharp
using System.Text;

public interface IListStrategy
{
    void Start(StringBuilder sb);
    void AddListItem(StringBuilder sb, string item);
    void End(StringBuilder sb);
}

public sealed class MarkdownListStrategy : IListStrategy
{
    public void Start(StringBuilder sb) { }
    public void AddListItem(StringBuilder sb, string item) => sb.AppendLine($" * {item}");
    public void End(StringBuilder sb) { }
}

public sealed class HtmlListStrategy : IListStrategy
{
    public void Start(StringBuilder sb) => sb.AppendLine("<ul>");
    public void AddListItem(StringBuilder sb, string item) => sb.AppendLine($"  <li>{item}</li>");
    public void End(StringBuilder sb) => sb.AppendLine("</ul>");
}

public sealed class TextProcessor
{
    private readonly StringBuilder _sb = new();

    public TextProcessor(IListStrategy strategy) => Strategy = strategy;

    public IListStrategy Strategy { get; set; } // replaceable at runtime: the "dynamic" form

    public TextProcessor AppendList(IEnumerable<string> items)
    {
        Strategy.Start(_sb);
        foreach (string item in items)
        {
            Strategy.AddListItem(_sb, item);
        }

        Strategy.End(_sb);
        return this;
    }

    public override string ToString() => _sb.ToString();
}
```

Comparison strategy kept with the class, plus the lambda alternative (pp. 407–408):

```csharp
public sealed class Person
{
    public Person(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public int Id { get; }
    public string Name { get; }

    public static IComparer<Person> NameComparer { get; } = new NameRelationalComparer();

    private sealed class NameRelationalComparer : IComparer<Person>
    {
        public int Compare(Person? x, Person? y) =>
            string.Compare(x?.Name, y?.Name, StringComparison.Ordinal);
    }
}

public static class StrategyUsage
{
    public static void Sort(List<Person> people)
    {
        people.Sort(Person.NameComparer);           // reusable strategy
        people.Sort((a, b) => a.Id.CompareTo(b.Id)); // one-off strategy as a lambda
    }
}
```
