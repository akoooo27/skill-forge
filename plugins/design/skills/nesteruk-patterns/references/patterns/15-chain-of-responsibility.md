# Chain of Responsibility (ch15, pp. 261–271)

**Intent in the book.** Several elements of a system can each process a piece of information, one after another (p. 261). A "very simple pattern" that lets components process a command (or a query) in turn (Summary, p. 271). Conceptually it is "the use of an ordinary list" (p. 261).

## Use it when

- Several modifications must stack and apply in the order they were attached (p. 262).
- Any link must be able to stop the rest of the chain from running (pp. 264–265).
- Handlers must be added and removed at will, and their effects must be temporary, computed at query time — use the broker chain (pp. 265–267).

## Do not use it, or use something lighter, when

- The chain is fixed and simple: the reference chain "in theory" can be replaced by an ordinary `List`, or a `LinkedList` for fast removal (p. 271).
- The chain never changes at runtime: function composition works, but it is "pretty much immutable" (p. 271).
- The book calls the hand-linked method chain "very artificial" (p. 265). Prefer a list of handlers or the broker form unless the classic form is specifically wanted.
- The chapter states no case where CoR is not worth it.

## Forms the book shows

| Form | What it is | Book's verdict | Pages |
|---|---|---|---|
| Method chain | Base handler with a `next` reference and virtual `Handle()`; each handler acts, then calls `base.Handle()`; not calling it stops the chain | "the classic" implementation; "a poor man's append-only singly linked list"; "very artificial" | 262–265 |
| Broker chain | A central `Game` exposes an event; a `Query` object travels through all subscribers, each may modify it; modifiers subscribe on creation and unsubscribe on `Dispose()` | The realistic, "more sophisticated" form; also uses Mediator and Observer | 265–269, 271 |
| Functional chain | Composed functions passing a `(value, result)` pair (F#) | Fixed at compile time | 270–271 |

## Pitfalls the book names

- Method chain: works only if every handler remembers to call the base at the end (p. 263). `Add()` walks the chain, O(n) (p. 263). The list is append-only and the change to state is permanent (p. 265).
- Order matters: a handler may do nothing because an earlier one already changed the value past its threshold (p. 264).
- Broker chain: every handler receives every query, so "Extra care needs to be taken" to check that a query is meant for it (p. 269). Modifiers must unsubscribe to prevent memory leaks (p. 268).

## Neighbours

- **Mediator / Observer**: the broker is connected to every participant (Mediator) and responds through events (Observer) (p. 265). See `../neighbours.md` §9.
- **Command**: wrapping the query in an object "is the Command pattern" (p. 266). The book calls any encapsulated instruction a command, query or not (footnote, p. 266).
- **Decorator**: the book does not compare them. See `../neighbours.md` §5.

## Minimal implementation

Method chain, rewritten from pp. 262–265 (shown because it is the classic form; note the base-call obligation). C# 10.

```csharp
public sealed class Creature
{
    public Creature(string name, int attack, int defense)
    {
        Name = name;
        Attack = attack;
        Defense = defense;
    }

    public string Name { get; }
    public int Attack { get; set; }
    public int Defense { get; set; }
}

public class CreatureModifier
{
    protected readonly Creature Creature;
    private CreatureModifier? _next;

    public CreatureModifier(Creature creature) => Creature = creature;

    public void Add(CreatureModifier modifier)
    {
        if (_next is null)
        {
            _next = modifier;
        }
        else
        {
            _next.Add(modifier);
        }
    }

    public virtual void Handle() => _next?.Handle();
}

public sealed class DoubleAttackModifier : CreatureModifier
{
    public DoubleAttackModifier(Creature creature) : base(creature) { }

    public override void Handle()
    {
        Creature.Attack *= 2;
        base.Handle(); // forgetting this breaks the chain
    }
}

public sealed class NoBonusesModifier : CreatureModifier
{
    public NoBonusesModifier(Creature creature) : base(creature) { }

    public override void Handle() { /* deliberately stops the chain */ }
}
```

Broker chain, rewritten from pp. 265–269: modifiers are temporary and removed by disposing them.

```csharp
public sealed class Query
{
    public Query(string creatureName, QueryArgument what, int value)
    {
        CreatureName = creatureName;
        What = what;
        Value = value;
    }

    public string CreatureName { get; }
    public QueryArgument What { get; }
    public int Value { get; set; } // every handler may change it
}

public enum QueryArgument { Attack, Defense }

public sealed class Game
{
    public event EventHandler<Query>? Queries; // effectively the chain

    public void PerformQuery(object sender, Query query) => Queries?.Invoke(sender, query);
}

public sealed class BrokeredCreature
{
    private readonly Game _game;
    private readonly int _attack;

    public BrokeredCreature(Game game, string name, int attack)
    {
        _game = game;
        Name = name;
        _attack = attack;
    }

    public string Name { get; }

    public int Attack
    {
        get
        {
            var query = new Query(Name, QueryArgument.Attack, _attack);
            _game.PerformQuery(this, query);
            return query.Value;
        }
    }
}

public sealed class DoubleAttack : IDisposable
{
    private readonly Game _game;
    private readonly BrokeredCreature _creature;

    public DoubleAttack(Game game, BrokeredCreature creature)
    {
        _game = game;
        _creature = creature;
        _game.Queries += Handle;
    }

    private void Handle(object? sender, Query query)
    {
        if (query.CreatureName == _creature.Name && query.What == QueryArgument.Attack)
        {
            query.Value *= 2;
        }
    }

    public void Dispose() => _game.Queries -= Handle;
}
```
