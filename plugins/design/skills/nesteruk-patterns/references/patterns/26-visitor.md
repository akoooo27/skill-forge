# Visitor (ch26, pp. 417–456)

**Intent in the book.** Add distinct behavior to every element of a hierarchy of objects (Summary, p. 455), without putting each operation into every class. The motivating case: an expression tree, produced by an interpreter, that must be printed, evaluated, and more (pp. 417–418). Adding a method per class breaks OCP and needs the source, but "the OCP isn't the real problem. The real problem is the SRP": printing is a separate concern (Intrusive Visitor, pp. 418–419).

## Use it when

- Several operations must run across a tree or hierarchy of types, and putting each one in every class means N edits per new operation (p. 419).
- You cannot or do not want to modify the hierarchy (pp. 418, 438).
- You process an AST after parsing; Visitor "appears quite often in tandem with the Interpreter pattern" (Summary, p. 456).
- You need whole-tree reductions (evaluate, print, count) or tree-to-tree rewrites (Reductions and Transforms, pp. 450–454).

## Do not use it, or use something lighter, when

- A single method with a C# type `switch` covers it: "Seriously, it's quite possible to stop here and never go any further in the Visitor pattern" (Reflective Visitor, p. 422). Watch for missing cases and child-before-parent ordering (pp. 421–422).
- The element hierarchy changes often: the classic (cyclic) visitor is "limited to stable hierarchies that are infrequently updated" (Acyclic Visitor, p. 441); every new element type forces a change to every visitor (p. 444).
- The data is loosely typed and the job is a simple transformation (JSON to text): use one general record, "there's little point in constructing an OOP-heavy solution" (Visitor Adapter, p. 448).
- One new case is needed (unary minus): a new node type is often "quite sensible" (Visitable Null Object, p. 445).

## Forms the book shows

| Form | What it is | Use when | Book's verdict | Pages |
|---|---|---|---|---|
| Intrusive | Virtual method per operation on every class | You own the source and operations are few | Breaks OCP; SRP is the real problem | 418–419 |
| Reflective (type switch) | One method switching on the runtime type | Small, stable hierarchy | "a viable solution"; no exhaustiveness check | 419–422 |
| Reflective with a dispatch table | `Dictionary<Type, ...>` built by reflection or by hand; missing types throw | You want missing handlers to fail loudly | "significant performance costs" with reflection | 423–428 |
| Functional reflective (`Match`) | Root has `Match(Action<A>, Action<B>, ...)` | Hierarchy knowledge in one place; stable hierarchy | His proposal; root knows descendants | 424–426 |
| Dynamic | Overloads + `(dynamic)` casts | Small graphs, infrequent calls | "nicest interface at very large computational cost" | 430–432, 455 |
| Classic (double dispatch) | `Accept(visitor)` on each element calls `visitor.Visit(this)` | Stable hierarchy, many operations, compile-time coverage | Stays true to SRP and OCP for new visitors | 432–439 |
| Acyclic | Marker `IVisitor` + `IVisitor<T>`; `Accept` casts | Hierarchy changes; partial visitors | Flexible; casting cost | 441–443 |
| Transformer (reduce) | `T Reduce<T>(ITransformer<T>)` returns values | Results instead of side effects; tree rewrites | Preferred over state stored in the visitor | 450–454 |

Prefer an abstract root with a virtual `Accept` if visitables will be subclassed (LSP), and a visitor base class with virtual, protected members (Abstract Classes and Virtual Methods, pp. 435–436). "Type checks are often unavoidable" whatever the variant (p. 441).

## Pitfalls the book names

- Type switch: a new element type silently falls to the default branch (p. 421); order matters (p. 422).
- Classic visitor: every element implements `Accept`, the visitor interface needs an overload per type (pp. 432–433); void `Visit` forces results to be stored in the visitor (p. 438).
- Dynamic: performance penalty and runtime errors for missing overloads (p. 431).
- An `Accept` declared through an interface cannot be overridden, so subclasses are visited as their base (p. 435).

## Neighbours

- **Interpreter** produces the tree Visitor walks (p. 456).
- **Composite**: the visited trees are composites; the chapter calls `AdditionExpression` "a composite" (p. 451).
- **Null Object**: an empty `Accept` override is a visitable null object (pp. 436, 443–447).
- **Adapter**: a visitor adapter wraps a behavior-free record (pp. 447–450).
- See `../neighbours.md` §8.

## Minimal implementation

Reflective visitor with a C# type switch, the book's "viable" stopping point (pp. 420–422). C# 10.

```csharp
using System.Text;

public abstract record Expr;
public sealed record Num(double Value) : Expr;
public sealed record Add(Expr Left, Expr Right) : Expr;

public static class ExprPrinter
{
    public static string Print(Expr e) => e switch
    {
        Num n => n.Value.ToString(System.Globalization.CultureInfo.InvariantCulture),
        Add a => $"({Print(a.Left)}+{Print(a.Right)})",
        _ => throw new NotSupportedException(e.GetType().Name), // a missing case fails loudly
    };
}
```

Classic double dispatch, rewritten from pp. 432–438. Use when the hierarchy is stable and operations keep being added.

```csharp
using System.Text;

public interface IExpressionVisitor
{
    void Visit(DoubleExpression e);
    void Visit(AdditionExpression e);
}

public abstract class Expression
{
    public abstract void Accept(IExpressionVisitor visitor);
}

public sealed class DoubleExpression : Expression
{
    public DoubleExpression(double value) => Value = value;

    public double Value { get; }

    public override void Accept(IExpressionVisitor visitor) => visitor.Visit(this); // 'this' is typed
}

public sealed class AdditionExpression : Expression
{
    public AdditionExpression(Expression left, Expression right)
    {
        Left = left;
        Right = right;
    }

    public Expression Left { get; }
    public Expression Right { get; }

    public override void Accept(IExpressionVisitor visitor) => visitor.Visit(this);
}

public sealed class ExpressionCalculator : IExpressionVisitor
{
    public double Result { get; private set; }

    public void Visit(DoubleExpression e) => Result = e.Value;

    public void Visit(AdditionExpression e)
    {
        e.Left.Accept(this);
        double left = Result;
        e.Right.Accept(this);
        Result = left + Result; // void Visit forces state in the visitor (p. 438)
    }
}
```

Transformer variant that returns values instead (pp. 450–453):

```csharp
public interface ITransformer<T>
{
    T Transform(Leaf leaf);
    T Transform(Sum sum, T left, T right);
}

public abstract class Node
{
    public abstract T Reduce<T>(ITransformer<T> transformer);
}

public sealed class Leaf : Node
{
    public Leaf(double value) => Value = value;

    public double Value { get; }

    public override T Reduce<T>(ITransformer<T> transformer) => transformer.Transform(this);
}

public sealed class Sum : Node
{
    public Sum(Node left, Node right)
    {
        Left = left;
        Right = right;
    }

    public Node Left { get; }
    public Node Right { get; }

    public override T Reduce<T>(ITransformer<T> transformer) =>
        transformer.Transform(this, Left.Reduce(transformer), Right.Reduce(transformer));
}

public sealed class Evaluator : ITransformer<double>
{
    public double Transform(Leaf leaf) => leaf.Value;
    public double Transform(Sum sum, double left, double right) => left + right;
}
```
