# Proxy (ch13, pp. 227–249)

**Intent in the book.** Like Decorator, but the goal is to "preserve exactly (or as closely as possible) the object's original API while offering certain internal enhancements" (p. 227). Unlike Decorator, Proxy does not try to expand the public API by adding new members "unless it can't be helped"; it only enhances or modifies the behaviour of existing members (Summary, p. 248). The pattern "isn't really homogeneous" (p. 227): there are many kinds, and yours will often be domain-specific (p. 249).

## Use it when

- You need access control on an object without putting the check in the object itself (SRP) — protection proxy (pp. 227–229).
- Lazy creation must be added later behind an API you cannot change — virtual proxy (p. 237).
- An object moves to another process or machine and callers should keep the same interface — communication proxy (p. 240).
- In tests you want calls counted or recorded without modifying the class — logging/dynamic proxy (p. 242).
- Data layout matters (Structure of Arrays) and you want to keep per-object syntax — composite proxy (pp. 232–234).

## Do not use it, or use something lighter, when

- Laziness is part of the design from the start: use `Lazy<T>`, which is thread-safe by design. A virtual proxy is for retrofitting laziness (p. 237, footnote p. 239).
- You need to add new members or stack several enhancements: that is Decorator (p. 248). See `../neighbours.md` §5.
- You only want change notification on every property: wrapping each property in a `Property<T>` proxy "is a bit overkill"; a base-class helper method is enough (ch22, p. 372).
- Call logging across many types: AOP weaving or profiling/tracing tools are alternatives the book lists (p. 242), and popular IoC containers support dynamic proxies (p. 249). The book does not name a container.

## Forms the book shows

| Form | What it is | Book's verdict | Pages |
|---|---|---|---|
| Protection proxy | Same interface; checks a condition before forwarding | Shows "the benefits of using an IoC container with constructor injection" | 227–229 |
| Property proxy | `Property<T>` replacing a field, with logic on get/set | Has "associated performance costs"; needs a backing field behind an ordinary property | 229–232 |
| Composite proxy (SoA) | Struct with container reference + index and `ref` properties over parallel arrays | "only motivated by syntactic convenience" | 232–235 |
| Array-backed composite proxy | Individual flags backed by a `bool[]`; aggregate `All` as `bool?` | Fixes the three-state checkbox case | 235–237 |
| Virtual proxy | Same interface; creates the real object on first use | For retrofitting; hand-rolled null check is not thread-safe | 237–239 |
| Communication proxy | Same interface; forwards over the network | API becomes "a shim for a remote service" | 240–242, 249 |
| Dynamic logging proxy | `DynamicObject`-based wrapper created at runtime | Reflection, not thread-safe, does not forward `ToString`/`Equals`/`GetHashCode` | 242–245 |
| Composite proxy over builders | One API in front of several `StringBuilder`s | Changes the indexer's meaning, "break the interface somewhat" | 245–248 |

## Pitfalls the book names

- A proxy with a different constructor forces client changes. With DIP and constructor injection this is painless; with code that news up the concrete class it is search-and-replace work (p. 229).
- C# cannot overload assignment, so a `Property<T>` exposed as a public field is silently replaced on assignment (p. 231).
- A hand-rolled virtual proxy is not thread-safe; `Lazy<T>` is (footnote, p. 239).

## Neighbours

- **Decorator**: same mechanics; the criterion is the API surface (pp. 227, 248). See `../neighbours.md` §5.
- **Adapter**: the book does not compare them. Adapter changes the interface (ch7, p. 157), Proxy keeps it (p. 227).
- **Value Object**: "From a certain perspective, a value object can be considered as a proxy or decorator" (ch14, p. 252).
- **Null Object**: a virtual proxy over a log that may be null is "a proxy/decorator over a log" (ch21, p. 346).
- **Factories**: `ThemeRef` is a "transparent proxy" over a replaceable theme (ch4, p. 89).

## Minimal implementation

Protection proxy, rewritten from pp. 227–229. Unlike the book, the proxy receives the real object so it can be composed by a container. C# 10.

```csharp
public interface ICar
{
    string Drive();
}

public sealed class Car : ICar
{
    public string Drive() => "Car being driven";
}

public sealed class Driver
{
    public Driver(int age) => Age = age;
    public int Age { get; }
}

public sealed class CarProxy : ICar
{
    private readonly ICar _car;
    private readonly Driver _driver;

    public CarProxy(ICar car, Driver driver)
    {
        _car = car;
        _driver = driver;
    }

    // Same member, same signature: only the behaviour changes.
    public string Drive() => _driver.Age >= 16 ? _car.Drive() : "Driver too young";
}
```

Virtual proxy, rewritten from pp. 237–239, using `Lazy<T>` for thread safety as the book's footnote suggests (p. 239).

```csharp
public interface IImage
{
    string Draw();
}

public sealed class Bitmap : IImage
{
    private readonly string _filename;

    public Bitmap(string filename)
    {
        _filename = filename; // imagine an expensive load here
    }

    public string Draw() => $"Drawing image {_filename}";
}

public sealed class LazyBitmap : IImage
{
    private readonly Lazy<Bitmap> _bitmap;

    public LazyBitmap(string filename) => _bitmap = new Lazy<Bitmap>(() => new Bitmap(filename));

    public string Draw() => _bitmap.Value.Draw();
}
```
