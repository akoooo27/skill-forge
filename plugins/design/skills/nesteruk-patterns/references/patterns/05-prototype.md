# Prototype (ch5, pp. 93–111)

**Intent in the book.** Instead of building an object from scratch, take a preconstructed object, copy it, customize the copy and use it independently of the original (p. 93; Summary, p. 111). "The challenge of the Prototype pattern is really the copying part; everything else is easy" (p. 93). Prototype embodies **deep** copying (Summary, p. 111).

## Use it when

- New objects are mostly the same as an existing one and differ in a few fields (John and Jane at the same street) (Deep vs. Shallow Copying, pp. 93–94).
- You have a fixed set of predefined configurations and want creation restricted to them: a prototype factory (Prototype Factory, pp. 109–110).

## Do not use it, or use something lighter, when

- The type is a value type made only of trivially copyable members, or a `string`: plain assignment already copies (Trivially Copyable Types, p. 103; Summary, p. 111).
- A reference type whose members are all trivially copyable: shallow equals deep, so `MemberwiseClone()` is fine "with impunity" (pp. 103, 105).
- A shallow copy is genuinely what you want: calling `Clone()` on BCL types is fine then (ICloneable Is Bad, p. 95).

## The rules the book insists on

- **Do not implement `ICloneable`, and do not call your method `Clone()`.** `ICloneable` does not say whether the copy is shallow or deep, and it returns `object` (ICloneable Is Bad, pp. 94–95; p. 98; MemberwiseClone Is Not Terrible, p. 105; Summary, p. 111).
- Name the operation for what it does: an `IDeepCopyable<T>` with `T DeepCopy()`; he dislikes `ICloneable<T>` because "cloning is a very vague concept, whereas deep copying is clearly defined" (Deep Copying with a Special Interface, p. 97 footnote 2).
- **Records and `with` copy shallowly.** The synthesized copy constructor copies references "just like all those BCL collection types"; record structs deep copy only if made of value types alone (Note on Record Classes, p. 97 and footnote 1).
- **BCL collection copy constructors are shallow.** `new List<T>(items)` copies references; deep copy the elements with `ConvertAll`, `Select(...).ToList()`, or `ToDictionary` (Common Collection Types, pp. 104–105).
- Arrays of trivially copyable elements: `(T[])array.Clone()`; otherwise build a new array of deep copies (Arrays, pp. 103–104).

## Forms the book shows

The Summary says there are "really only two ways" (p. 111): hand-written deep copy (copy constructor or a well-named method, "but not ICloneable"), or serialize then deserialize.

| Form | What it is | Use when | Book's verdict | Pages |
|---|---|---|---|---|
| Copy constructor | `T(T other)` copying every member, calling members' copy constructors | Small, stable composition chain you own | Acceptable, but poorly discoverable, intrusive (every class must do it right), adding it later breaks OCP "on a massive scale", and BCL copy constructors are shallow (Principle of Least Surprise) | 96–97 |
| `IDeepCopyable<T>` | Explicit, strongly typed `T DeepCopy()` | Default choice for your own types | Recommended: explicit intent, no casts | 97–98 |
| `CopyTo` + default interface member | `void CopyTo(T target)` per class; `DeepCopy()` provided once | Inheritance hierarchies | Scales better than passing every field through constructors; loses covariance; needs extension methods | 98–102 |
| `MemberwiseClone` behind a `DeepCopy()` | Shallow copy that is deep for trivially copyable types | Every member trivially copyable | "100% acceptable" in that case | 105–106 |
| Serialization round trip | Serialize, deserialize | Graphs you cannot modify much; fear of forgetting a member | "much safer", little modification, extra CPU cost | 107–108, 111 |
| Prototype factory | Private static prototypes + methods that deep copy and adjust | Fixed set of presets | DRY: deep copy in one place | 109–110 |

## Pitfalls the book names

- `=` copies a reference: changing the "copy" changes the original (p. 94).
- `MemberwiseClone()` shares reference-typed fields (p. 95).
- A derived class inheriting `IDeepCopyable<Base>` silently loses its type on copy (pp. 98–99).
- Binary serialization needs `[Serializable]` everywhere; `XmlSerializer` cannot handle `IDictionary` without a surrogate (p. 108). (In current .NET, `BinaryFormatter` is obsolete and removed; **the book does not address this**. Use a supported serializer such as `System.Text.Json` and see `../stacks/dotnet.md`.)
- Keeping prototypes as static fields on the class itself is unintuitive and mixes responsibilities (SRP) (p. 109).

## Neighbours

- **Factory/Builder** build from scratch; **Prototype** starts from an existing object (p. 93).
- **Memento** may "leverage the Prototype pattern" when state is too complicated to serialize explicitly (ch20, p. 341).
- See `../neighbours.md` §4.

## Minimal implementation

Explicit deep copy through a dedicated interface, rewritten from pp. 97–98. C# 10.

```csharp
public interface IDeepCopyable<out T>
{
    T DeepCopy();
}

public sealed class Address : IDeepCopyable<Address>
{
    public Address(string street, int houseNumber)
    {
        Street = street;
        HouseNumber = houseNumber;
    }

    public string Street { get; set; }
    public int HouseNumber { get; set; }

    // Every member is trivially copyable, so a member-wise copy is a deep copy (p. 105).
    public Address DeepCopy() => (Address)MemberwiseClone();
}

public sealed class Person : IDeepCopyable<Person>
{
    public Person(string[] names, Address address, List<string> tags)
    {
        Names = names;
        Address = address;
        Tags = tags;
    }

    public string[] Names { get; set; }
    public Address Address { get; set; }
    public List<string> Tags { get; }

    public Person DeepCopy() =>
        new((string[])Names.Clone(),      // array of strings: Clone() suffices (p. 103)
            Address.DeepCopy(),           // member that can deep copy itself
            new List<string>(Tags));      // copy constructor is shallow, fine for strings (p. 104)
}

public static class PrototypeUsage
{
    public static Person NeighbourOf(Person john)
    {
        Person jane = john.DeepCopy();
        jane.Names = new[] { "Jane", "Smith" };
        jane.Address.HouseNumber = 124; // john's address is unaffected
        return jane;
    }
}
```

When a member is a collection of mutable objects, deep copy each element (pp. 104–105):

```csharp
public sealed class LineItem
{
    public LineItem(string sku, int quantity)
    {
        Sku = sku;
        Quantity = quantity;
    }

    public string Sku { get; set; }
    public int Quantity { get; set; }

    public LineItem DeepCopy() => new(Sku, Quantity);
}

public sealed class Basket
{
    public List<LineItem> Items { get; } = new();

    public Basket DeepCopy()
    {
        var copy = new Basket();
        copy.Items.AddRange(Items.Select(i => i.DeepCopy())); // not new List<LineItem>(Items)
        return copy;
    }
}
```
