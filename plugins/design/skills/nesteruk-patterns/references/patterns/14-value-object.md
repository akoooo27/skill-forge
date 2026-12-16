# Value Object (ch14, pp. 251–257)

**Intent in the book.** Promote a primitive value into an OOP-like construct, to give it additional information: at least type information, often attributes and behaviour too (Summary, p. 257). Often what we want is a "value plus": a wrapper around a single value that carries extra data, adds behaviour, or adds indirection (p. 251). New in the third edition; there is no GoF structure (Preface, p. xxi).

## Use it when

- A primitive has a domain meaning the bare number does not express: multiplying by 50 is not multiplying by 50% (p. 253); money needs a currency (p. 251).
- Method signatures should demand a semantic type, e.g. `GiveSalaryBonus(Percentage pc)`, rather than a general-purpose floating-point value (p. 255).
- Units of measure should travel with values; unit mismatches cause real disasters (p. 255).
- Code creates many small objects and GC pressure matters: structs can live on the stack, "provided, of course, that you do not exceed stack space" (p. 257).

## Do not use it, or use something lighter, when

- **The chapter states no case where a value object is not worth it.** Saying "keep the primitive" is the skill's judgment, to be marked as such.
- You are about to hand-write equality, hashing and comparison: use a `record struct` or IDE generation instead; "there is no need to type all this boilerplate code manually" (p. 252).

## Forms the book shows

| Form | What it is | Pages |
|---|---|---|
| `readonly struct` with hand-written members | Equality (`IEquatable<T>`, `Equals`, `==`, `!=`) and `GetHashCode` required; `ToString`, deconstruction, comparison optional; domain operators taking `in` parameters | 252–253 |
| `readonly record struct` | Equality and hashing generated; write a domain `ToString()` yourself; add operators and extension-method constructors (`5.Percent()`) | 253–255 |
| F# units of measure | Compile-time dimensional analysis; units erased at runtime | 255–257 |

The book does not show a class-based value object, a C# units-of-measure type, or code for the `Money` and `Discount` types it mentions (pp. 251, 255).

## Pitfalls the book names

- Mutable structs: changing a member often changes a copy, a silent no-op. Keep structs immutable (p. 251); mutable structs are "generally dangerous" (ch10, p. 183).
- A percentage type needs many operator overloads to behave the way users expect (p. 254).
- Keeping units in C# types would need "an endless number of struct definitions" (p. 257).

## Neighbours

- **Proxy / Decorator**: "From a certain perspective, a value object can be considered as a proxy or decorator" (p. 252). The book does not elaborate.

## Minimal implementation

Percentage value, rewritten from pp. 253–255. C# 10 (record structs are C# 10).

```csharp
using System.Diagnostics;

[DebuggerDisplay("{Value * 100.0m}%")]
public readonly record struct Percentage(decimal Value)
{
    public static decimal operator *(decimal amount, Percentage p) => amount * p.Value;

    public static Percentage operator +(Percentage a, Percentage b) => new(a.Value + b.Value);

    public override string ToString() => $"{Value * 100m}%";
}

public static class PercentageExtensions
{
    public static Percentage Percent(this int value) => new(value / 100.0m);

    public static Percentage Percent(this decimal value) => new(value / 100.0m);
}

public static class Payroll
{
    // The signature says what the number means.
    public static decimal Bonus(decimal salary, Percentage rate) => salary * rate;
}
```
