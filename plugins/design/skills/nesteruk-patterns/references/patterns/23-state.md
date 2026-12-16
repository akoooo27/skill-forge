# State (ch23, pp. 383–400)

**Intent in the book.** State controls behavior, and state can change; the open question is who triggers the change (p. 383). There are two ways to model it: (a) states are classes whose behaviors cause transitions, or (b) states and triggers are enumerations and a *state machine* performs the transitions. "Both of these approaches are viable, but it's really the second approach that is the most common" (p. 383).

**The book's position in one line.** Prefer an explicit state machine (enum states + triggers, transitions in one place) over the classic class-per-state form, unless the states have genuinely class-specific behavior (State-Driven State Transitions, p. 386).

## Use it when

- Behavior depends on the current state and triggers move the object between states (p. 383).
- Transitions are scattered through `switch` or `if` blocks in several methods, and you want them defined in one place, which he frames as SRP (p. 386).
- You need entry/exit actions, guards, reentrancy, hierarchical states, parameterized triggers, externally stored state or a list of permitted triggers: that is library territory (Stateless) (pp. 394–398).

## Do not use it, or use something lighter, when

- States have no class-specific behavior: "There is no need to have actual classes modeling states unless they have class-specific behaviors" (p. 386).
- The machine is tiny or a quick patch: a switch-based loop is viable, though not for production unless it is generated (Switch-Based State Machine, p. 392).
- The language already gives you one: `yield` and `async`/`await` build state machines for you (Implicit State Machines, p. 399).

## Forms the book shows

| Form | What it is | Use when | Book's verdict | Pages |
|---|---|---|---|---|
| Classic (state-driven transitions) | Context holds a `State` object; each state subclass replaces it | States carry real class-specific behavior | "the implementation presented here is terrible"; states should not switch themselves; transitions should not be scattered | 384–386 |
| Enum + transition table | `State` and `Trigger` enums; `Dictionary<State, List<(Trigger, State)>>` | Simple hand-rolled machine whose rules you want as data | "very easy to understand"; the table is "a little clumsy" | 387–390 |
| Switch statement loop | `switch` on the state inside a loop | Very small machine, quick patch | Not for production; no structure; OK if code-generated | 390–392 |
| Switch expression over a tuple | `(state, trigger, guard) switch { ... }` returns the next state | Simple machine with guard conditions | "great for simple state machines", "not exactly an 'enterprise' solution": rules are not data, entry/exit actions need extra code | 392–394 |
| Stateless library | `StateMachine<TState, TTrigger>` configured with `Permit`, `Ignore`, `OnEntry`, `PermitIf`, `SubstateOf`, driven by `Fire` | Anything beyond the simplest cases | "you probably want to leverage an industrial-strength state machine framework" | 394–398 |

Adding the Stateless package is a dependency decision: propose it, do not add it unasked (see `SKILL.md` non-negotiable 4).

## Pitfalls the book names

- In the classic form the abstract `State` performs switching, which "to a reasonable person, makes no sense" (p. 385); states typically should not switch themselves (p. 386).
- A switch-statement machine hides the set of states and transitions; it does not scale (p. 392).
- A switch expression cannot be turned into a report or diagram, and entry/exit behaviors need a separate method (p. 394).
- Several interacting machines make complexity "jump" (Concurrent State Machines, p. 398).
- Stateless throws `InvalidOperationException` for a trigger that is neither permitted nor ignored (p. 396).

## Neighbours

- **Strategy** and **Template Method**: the State chapter never compares itself with them. The skill's discriminating question (who changes the behavior, and when) is in `../neighbours.md` §1 and is marked as this skill's reading.
- **Builder**: Stateless' `StateMachine` "is a builder with a fluent interface" (p. 395).
- **Iterator**: `yield` creates an implicit state machine (p. 399; ch18, p. 313).

## Minimal implementation

Switch expression over a tuple for the transition rules, with the actions kept in the owning class (pp. 392–394). The transitions live in one place; the public methods of the owning class only fire triggers. C# 10 (switch expressions need C# 8).

```csharp
public enum DoorState { Open, Closed, Locked }

public enum DoorTrigger { Open, Close, Lock, Unlock }

public static class DoorRules
{
    // Every legal transition in one place (SRP, p. 386). Anything else is rejected.
    public static DoorState? Next(DoorState state, DoorTrigger trigger, bool hasKey) =>
        (state, trigger, hasKey) switch
        {
            (DoorState.Closed, DoorTrigger.Open, _) => DoorState.Open,
            (DoorState.Open, DoorTrigger.Close, _) => DoorState.Closed,
            (DoorState.Closed, DoorTrigger.Lock, true) => DoorState.Locked,
            (DoorState.Locked, DoorTrigger.Unlock, true) => DoorState.Closed,
            _ => null,
        };
}

public sealed class Door
{
    private readonly List<string> _log = new();

    public DoorState State { get; private set; } = DoorState.Closed;
    public IReadOnlyList<string> Log => _log;

    public void Fire(DoorTrigger trigger, bool hasKey = false)
    {
        DoorState next = DoorRules.Next(State, trigger, hasKey)
            ?? throw new InvalidOperationException($"Cannot {trigger} a door that is {State}.");
        _log.Add($"{State} -> {next}");   // a transition action stays in the context
        State = next;
    }
}
```

Enum + transition table, when the rules must be inspectable as data (pp. 387–389):

```csharp
public enum CallState { OffHook, Connecting, Connected, OnHold }

public enum CallTrigger { CallDialed, HungUp, CallConnected, PlacedOnHold, TakenOffHold }

public static class CallRules
{
    public static readonly Dictionary<CallState, List<(CallTrigger Trigger, CallState To)>> Transitions = new()
    {
        [CallState.OffHook] = new() { (CallTrigger.CallDialed, CallState.Connecting) },
        [CallState.Connecting] = new() { (CallTrigger.HungUp, CallState.OffHook), (CallTrigger.CallConnected, CallState.Connected) },
        [CallState.Connected] = new() { (CallTrigger.HungUp, CallState.OffHook), (CallTrigger.PlacedOnHold, CallState.OnHold) },
        [CallState.OnHold] = new() { (CallTrigger.TakenOffHold, CallState.Connected), (CallTrigger.HungUp, CallState.OffHook) },
    };

    public static IEnumerable<CallTrigger> Permitted(CallState state) =>
        Transitions[state].Select(t => t.Trigger);
}
```

Classic form, only when each state has behavior of its own beyond choosing the next state (pp. 384–386). Note the book's objection: here the states switch the context themselves.

```csharp
public abstract class LightState
{
    public virtual LightState On() => this;   // default: already in a state where On does nothing
    public virtual LightState Off() => this;
    public abstract string Describe();
}

public sealed class LightOn : LightState
{
    public override LightState Off() => new LightOff();
    public override string Describe() => "on";
}

public sealed class LightOff : LightState
{
    public override LightState On() => new LightOn();
    public override string Describe() => "off";
}

public sealed class LightSwitch
{
    private LightState _state = new LightOff();

    public void On() => _state = _state.On();
    public void Off() => _state = _state.Off();
    public string Status => _state.Describe();
}
```
