# Composite (ch9, pp. 167–178)

**Intent in the book.** Give single objects and groups of objects an identical interface, with every member working correctly whichever is underneath (p. 167; Summary, p. 178). Examples: dragging one shape or a selected group as one; connecting a neuron or a whole layer to another neuron or layer with one method (pp. 167, 171–172).

## Use it when

- Clients must treat one item and a group of items the same way (p. 167).
- You are about to write an overload for every combination of single and group types: four for two types, nine for three (Neural Networks, p. 172).
- A combinator is arbitrarily limited to two operands and should take any number (Composite Specification, p. 176).

## Do not use it, or use something lighter, when

- The group type already is a collection (`Collection<T>`, `List<T>`): "it is already enumerable", only the scalar side needs work (p. 172).
- **The chapter states no case where Composite is not worth using.** If the "group" is a one-off with no uniform treatment needed, say that the decision not to use it is the skill's judgment.

## Forms the book shows

| Form | What it is | Use when | Book's verdict | Pages |
|---|---|---|---|---|
| Base class with optional children | One base type that may hold a `Lazy<List<T>>` of children; leaves derive from it | Quick tree of heterogeneous nodes | "the simplest implementation"; leaves inherit a meaningless `Children` | 167–170 |
| Scalars act as collections | Scalar implements `IEnumerable<T>` with `yield return this`; one extension method works over `IEnumerable<T>` on both sides | Operations between singles and groups | "aesthetically better and has a smaller computational cost" | 170–173, 178 |
| Shrink-wrapped scalar | `Scalar<T>` base class or `IScalar<T>` with default interface members | Many scalar types | "a certain amount of trickery"; base class uses the only inheritance slot | 173–175 |
| Composite specification | `CompositeSpecification<T>` holding any number of child specifications (`All`, `Any`) | Combining rules | Generalizes ch1's binary AND/OR | 175–178 |

Both summary forms are "unidiomatic" in his words; use `Lazy<T>` to avoid allocating child storage that is not needed (p. 178).

## Pitfalls the book names

- Leaves inheriting child management "would make very little sense" as an API (p. 170).
- `GetEnumerator()` cannot come from an extension method for `foreach` (p. 174).
- Value-tuple helpers need one method per arity (p. 178).

## Neighbours

- **Decorator**: the book never compares them. See `../neighbours.md` §6 for the skill's discriminating question.
- **Command**: a composite command "is both a list and a Command, which fits the definition of the Composite design pattern" (ch16, pp. 279–280).
- **Proxy**: composite proxies are stand-ins that help you access composite objects (ch13 Summary, p. 248).
- **Iterator**: composite iteration walks the tree (ch18, p. 317).
- **Visitor** operates on composite trees (ch26, p. 451).

## Minimal implementation

Uniform interface for leaves and groups, rewritten from Grouping Graphic Objects (pp. 167–170) with leaves kept free of child storage, as the book's flaw note suggests (p. 170). C# 10.

```csharp
public interface IPriced
{
    string Name { get; }
    decimal Price { get; }
}

public sealed class Item : IPriced
{
    public Item(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public string Name { get; }
    public decimal Price { get; }
}

// The composite: same interface, forwards the operation to its children.
public sealed class Group : IPriced
{
    private readonly List<IPriced> _children = new();

    public Group(string name) => Name = name;

    public string Name { get; }
    public IReadOnlyList<IPriced> Children => _children;
    public decimal Price => _children.Sum(c => c.Price);

    public Group Add(IPriced child)
    {
        _children.Add(child);
        return this;
    }
}
```

Scalars that act as collections, rewritten from Neural Networks (pp. 172–173): one operation for every single/group combination.

```csharp
using System.Collections;
using System.Collections.ObjectModel;

public sealed class Neuron : IEnumerable<Neuron>
{
    public List<Neuron> In { get; } = new();
    public List<Neuron> Out { get; } = new();

    public IEnumerator<Neuron> GetEnumerator()
    {
        yield return this; // a single neuron is a collection of one
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public sealed class NeuronLayer : Collection<Neuron>
{
    public NeuronLayer(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Add(new Neuron());
        }
    }
}

public static class NeuronExtensions
{
    public static void ConnectTo(this IEnumerable<Neuron> self, IEnumerable<Neuron> other)
    {
        if (ReferenceEquals(self, other))
        {
            return;
        }

        foreach (Neuron from in self)
        {
            foreach (Neuron to in other)
            {
                from.Out.Add(to);
                to.In.Add(from);
            }
        }
    }
}
```
