# Template Method (ch25, pp. 411–416)

**Intent in the book.** Define the skeleton of an algorithm in one place and its details elsewhere, through *inheritance*: a base class's public method calls abstract or virtual steps that subclasses override (Game Simulation, pp. 411–413). It is "very similar" to Strategy; he is tempted to merge both into a "Skeleton Method" pattern (p. 411). It observes OCP: "we simply extend systems" (p. 411).

## Use it when

- Several variants share one overall algorithm (setup, repeated turns until a condition, announce the result) and differ only in the steps (p. 411).
- Fixing the variant when the object is constructed is acceptable: Template Method "can only be static", since inheritance cannot change after construction (Summary, p. 416).
- The class already has a base class, or needs two templates: use the default-interface-member mixin (Template Method Mixin, p. 414).

## Do not use it, or use something lighter, when

- The variant must change at runtime: inheritance cannot, so this is Strategy's dynamic form (p. 416; ch24, p. 410).
- Some subclasses do not need a step: do not make that step abstract; give it an empty body to comply with ISP (pp. 412, 416). "If you foresee some methods unnecessary for all inheritors, go ahead and make them empty/non-abstract so as to comply with the ISP" (p. 416).
- **The chapter makes no statement that Template Method is over-engineering.**

## Forms the book shows

| Form | What it is | Use when | Book's verdict | Pages |
|---|---|---|---|---|
| Abstract base class | Public `Run()` calls `protected abstract` steps | Default form | "that's pretty much all there is to it" | 411–413 |
| Mixin (default interface methods) | Interface with a default `Run()` and bodiless steps | Class already has a parent; several templates on one class | "very flexible" if you accept default-interface-method behavior; steps become public; call through the interface type | 413–415 |
| Functional | A function taking the step functions and a state record | Functional style | Possible if you accept record types and mutability | 415–416 |

The only design decision the Summary names: are the steps abstract or do they have (possibly empty) bodies (p. 416).

## Pitfalls the book names

- All-abstract steps can violate ISP (p. 412).
- Mixin members are likely public, "somewhat annoying since you probably want to hide details" (p. 414).
- Mixin callers need a variable of the interface type (p. 414).

## Neighbours

- **Strategy**: same goal; composition vs inheritance; static and dynamic vs static only (pp. 411, 416; ch24, p. 402; Part IV introduction, p. 259).
- **State**: making the functional template immutable by passing state snapshots "would effectively turn a template method into a kind of templated state pattern" (p. 416).
- **Factory Method (GoF)**: a creation step inside a template is the GoF factory method, which the book does not cover (see `04-factories.md`, beyond the book).

## Minimal implementation

Rewritten from Game Simulation (pp. 411–413), with an optional step given an empty body per the ISP advice (p. 416). C# 10.

```csharp
public abstract class Game
{
    protected Game(int numberOfPlayers) => NumberOfPlayers = numberOfPlayers;

    protected int NumberOfPlayers { get; }
    protected int CurrentPlayer { get; set; }

    // The template method: the algorithm is fixed here.
    public IReadOnlyList<string> Run()
    {
        var log = new List<string>();
        Start(log);
        while (!HaveWinner)
        {
            TakeTurn(log);
        }

        log.Add($"Player {WinningPlayer} wins.");
        return log;
    }

    protected virtual void Start(List<string> log) { } // optional step: empty body, not abstract
    protected abstract void TakeTurn(List<string> log);
    protected abstract bool HaveWinner { get; }
    protected abstract int WinningPlayer { get; }
}

public sealed class Chess : Game
{
    private const int MaxTurns = 10;
    private int _turn;

    public Chess() : base(2) { }

    protected override void Start(List<string> log) => log.Add("Starting chess.");

    protected override void TakeTurn(List<string> log)
    {
        log.Add($"Turn {_turn++} by player {CurrentPlayer}.");
        CurrentPlayer = (CurrentPlayer + 1) % NumberOfPlayers;
    }

    protected override bool HaveWinner => _turn == MaxTurns;
    protected override int WinningPlayer => CurrentPlayer;
}
```

Mixin form for a class that already has a base class (pp. 413–414):

```csharp
public interface IGame
{
    void Start();
    void TakeTurn();
    bool HaveWinner { get; }

    // Default interface member: the template lives in the interface.
    int Run()
    {
        Start();
        int turns = 0;
        while (!HaveWinner)
        {
            TakeTurn();
            turns++;
        }

        return turns;
    }
}

public abstract class Toy
{
}

public sealed class CoinToss : Toy, IGame
{
    private int _tosses;

    public void Start() => _tosses = 0;
    public void TakeTurn() => _tosses++;
    public bool HaveWinner => _tosses == 3;
}
// Call through the interface type: IGame game = new CoinToss(); game.Run();
```
