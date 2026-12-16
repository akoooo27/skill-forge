# Mediator (ch19, pp. 321–333)

**Intent in the book.** "A mechanism for facilitating communication between the components" (p. 321): an in-between component that everyone in the system can access and use to communicate, possibly through identifiers instead of direct references (Summary, p. 333). The mediator must be reachable by every participant: a public static, or a reference injected into each component (p. 321).

## Use it when

- You don't want components to know about each other, or you don't want them talking through references, because held references keep objects alive (p. 321).
- Many participants must talk to each other, possibly by name or id (chat room, pp. 321–324).
- Participants must be notified whenever any of them does something: the event-based mediator (p. 326).
- Participants are distributed: a service bus or messaging technology plays the mediator role (pp. 332–333).

## Do not use it, or use something lighter, when

- **The chapter states no case where Mediator is unwarranted.** When only one or two objects talk one way, saying "a direct reference or a plain event is enough" is the skill's judgment, grounded in the book's general cost warnings (Intro, pp. xix, xxii).
- One source notifies many listeners and nobody talks back: that is Observer (ch22). See `../neighbours.md` §9.
- With events, a mediator needs "no behaviors" at all: a shared event plus a `Fire()` helper is enough (p. 327).

## Forms the book shows

| Form | What it is | Book's stance | Pages |
|---|---|---|---|
| Chat room | Mediator keeps a member list; colleagues hold a mediator reference and call `Broadcast`/`Message` by name | The classic form, simplest | 321–325 |
| Mediator with events | Mediator only owns an event; participants fire it and subscribe to it; event args are polymorphic | "more sophisticated"; makes unsubscribing easy | 326–329, 333 |
| MediatR | Library: `IMediator.Send` for single-handler requests, `Publish` for notifications to many handlers; designed for an IoC container | Demonstrated neutrally, no recommendation | 330–332 |
| Service bus | SignalR, MSMQ, Azure Service Bus for distributed participants | Conceptual; think about delivery and durability | 332–333 |

Adding MediatR to a project is a new dependency: the skill does not add it unless the user asks or the project already uses it.

## Pitfalls the book names

- Whether a broadcast should go back to the sender is "a point of debate" (p. 324).
- The target of a direct message may have left; guard the lookup (p. 324).
- A shared event with a base args type means subscribers must type-test the args (p. 329).
- Over the wire, delivery is uncertain; durability needs extra machinery such as transactional queues (p. 333).

## Neighbours

- **Observer**: events are a way to implement the mediator; the mediator is the component everyone reaches (pp. 326–327, 333). The Observer chapter never mentions Mediator. See `../neighbours.md` §9.
- **Chain of Responsibility**: the broker chain "represents the Mediator design pattern" and leverages Observer (ch15, p. 265).
- **Façade**: the book does not compare them. See `../neighbours.md` §3.

## Minimal implementation

Chat room, rewritten from pp. 321–325. Participants address each other by name, never by reference. C# 10.

```csharp
public sealed class Participant
{
    private readonly List<string> _log = new();

    public Participant(string name) => Name = name;

    public string Name { get; }
    public ChatRoom? Room { get; set; }
    public IReadOnlyList<string> Log => _log;

    public void Say(string message) => Room?.Broadcast(Name, message);

    public void PrivateMessage(string who, string message) => Room?.Message(Name, who, message);

    public void Receive(string sender, string message) => _log.Add($"{sender}: {message}");
}

public sealed class ChatRoom
{
    private readonly List<Participant> _people = new();

    public void Join(Participant p)
    {
        Broadcast("room", $"{p.Name} joins the chat");
        p.Room = this;
        _people.Add(p);
    }

    public void Broadcast(string source, string message)
    {
        foreach (Participant p in _people.Where(p => p.Name != source))
        {
            p.Receive(source, message);
        }
    }

    public void Message(string source, string destination, string message) =>
        _people.FirstOrDefault(p => p.Name == destination)?.Receive(source, message);
}
```

Mediator with events, rewritten from pp. 326–329: the mediator has no behaviour of its own.

```csharp
public abstract class GameEventArgs : EventArgs { }

public sealed class PlayerScoredEventArgs : GameEventArgs
{
    public PlayerScoredEventArgs(string playerName, int goalsSoFar)
    {
        PlayerName = playerName;
        GoalsSoFar = goalsSoFar;
    }

    public string PlayerName { get; }
    public int GoalsSoFar { get; }
}

public sealed class Match
{
    public event EventHandler<GameEventArgs>? Events;

    public void Fire(object sender, GameEventArgs args) => Events?.Invoke(sender, args);
}

public sealed class Player
{
    private readonly Match _match;
    private int _goals;

    public Player(Match match, string name)
    {
        _match = match;
        Name = name;
    }

    public string Name { get; }

    public void Score() => _match.Fire(this, new PlayerScoredEventArgs(Name, ++_goals));
}

public sealed class Coach
{
    public Coach(Match match)
    {
        match.Events += (_, args) =>
        {
            if (args is PlayerScoredEventArgs scored && scored.GoalsSoFar < 3)
            {
                Messages.Add($"Well done, {scored.PlayerName}!");
            }
        };
    }

    public List<string> Messages { get; } = new();
}
```
