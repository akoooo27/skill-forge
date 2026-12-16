# Iterator (ch18, pp. 305–319)

**Intent in the book.** An object used to traverse a structure (p. 305). In .NET the pattern is "deliberately hidden" behind the `IEnumerator`/`IEnumerable` "duopoly" (Summary, p. 319). `yield return` builds the state machine for you (p. 319).

## Use it when

- You need to traverse a structure in a particular order, e.g. a tree in order (pp. 309–314).
- You want to iterate an object in a special way, such as a 2D array as 1D or an array in reverse: an iterator adapter (pp. 315–317).
- You need aggregates over a group of related properties without magic numbers: array-backed properties exposed as `IEnumerable<T>` (pp. 306–308).
- You need to iterate all descendants of a nested model (building → floor → room): a composite iterator (pp. 317–319).

## Do not use it, or use something lighter, when

- You were going to hand-write an `IEnumerator<T>` class: "it is very rare for you to have to make your own IEnumerator"; use `yield return` or an existing collection (p. 306). Hand-written iterators are "an unreadable mess" (p. 311); recursion with `yield return` is "way better" (p. 314).
- LINQ already does it: `Reverse()`, `ElementAt()`, `SelectMany()` (pp. 314, 319).
- You need backward or random access: `IEnumerator` is forward-only (pp. 314, 319). Expose an indexable collection instead.

## Forms the book shows

| Form | What it is | Book's stance | Pages |
|---|---|---|---|
| `yield return` method/property | Compiler-generated iterator | The default | 306, 312–314 |
| Hand-written iterator class | `Current`/`MoveNext()` state machine | Works, but "an unreadable mess" | 309–312 |
| Array-backed properties | Properties read/write elements of one array; aggregates via LINQ | "functional, but there are plenty of downsides" | 306–308 |
| Iterator adapter | `IEnumerable<T>` wrapper that changes the iteration scheme | Use a factory method for type inference | 315–317 |
| Composite iterator | Descendants flattened with `SelectMany`; parent references | Automate plumbing with source generators | 317–319 |

The book does not cover `IAsyncEnumerable<T>` (p. 306).

## Pitfalls the book names

- A hand-written `MoveNext()` cannot keep recursion context between calls (pp. 312–313).
- `ElementAt()` is expensive on linked structures (p. 314).
- You cannot `yield return` by `ref` (p. 316).
- Parent references in nested models are tedious and risk dangling references on removal (pp. 317–318). Expose children as `IReadOnlyList<T>` (p. 319).

## Neighbours

- **Composite**: `SelectMany` over a nested model "is effectively a composite iterator" (p. 319).
- **Adapter**: iterator adapters adapt arrays to a different iteration scheme (pp. 315–317).
- **Visitor**: the book does not compare them. Iterator walks elements; Visitor adds operations over a hierarchy (ch26).

## Minimal implementation

In-order traversal with a recursive `yield return`, rewritten from Improved Iteration (pp. 312–314). C# 10.

```csharp
public sealed class Node<T>
{
    public Node(T value, Node<T>? left = null, Node<T>? right = null)
    {
        Value = value;
        Left = left;
        Right = right;
    }

    public T Value { get; }
    public Node<T>? Left { get; }
    public Node<T>? Right { get; }
}

public sealed class BinaryTree<T>
{
    private readonly Node<T> _root;

    public BinaryTree(Node<T> root) => _root = root;

    public IEnumerable<T> InOrder
    {
        get
        {
            IEnumerable<T> Traverse(Node<T>? node)
            {
                if (node is null) yield break;
                foreach (T left in Traverse(node.Left)) yield return left;
                yield return node.Value;
                foreach (T right in Traverse(node.Right)) yield return right;
            }

            return Traverse(_root);
        }
    }
}
```

Iterator adapter, rewritten from pp. 315–316: iterate an array in reverse without copying it.

```csharp
using System.Collections;

public sealed class ReverseIterable<T> : IEnumerable<T>
{
    private readonly T[] _array;

    public ReverseIterable(T[] array) => _array = array;

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = _array.Length - 1; i >= 0; i--)
        {
            yield return _array[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public static class ReverseIterable
{
    // Factory method: constructors cannot infer type arguments (p. 316).
    public static ReverseIterable<T> Of<T>(T[] array) => new(array);
}
```
