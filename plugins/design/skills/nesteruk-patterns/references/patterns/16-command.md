# Command (ch16, pp. 273–286)

**Intent in the book.** Send objects instructions instead of manipulating them through their API. "A command is nothing more than a data class with its members describing what to do and how to do it" (p. 273). A plain assignment leaves no record, so you cannot roll back, audit, serialize or replay it (p. 273).

## Use it when

- You need a record of changes for undo, audit or history-based debugging (p. 273).
- You must record operations on a class that is already designed, implemented and tested, without changing it (p. 274).
- Several operations must run as one unit, e.g. a transfer: a composite command or macro (pp. 279–283).
- One UI action must be triggered from a menu, a toolbar, a context menu and a shortcut, or actions must be recorded and replayed (p. 286).

## Do not use it, or use something lighter, when

- All you need is invocation: a `Func`/`Action` can stand in for a one-method command, but "Use with caution!" — functions are hard to inspect, hard to serialize, and captured context extends lifetimes (pp. 283–285).
- No command needs undo: then `Undo()` does not belong in the interface (ISP, p. 276).
- Failure-aware or all-or-nothing composite commands: the book shows how quickly this gets complicated and says whether you need it "is up to you" (p. 283). Build it only for a stated requirement.

## Forms the book shows

| Form | What it is | Book's stance | Pages |
|---|---|---|---|
| Command object | `ICommand` with `Call()`; a class holding the receiver, an action and its arguments | The basic form | 274–276 |
| Undoable command | Adds `Undo()`; records whether `Call()` succeeded, undoes only then | Split interfaces if some commands can't undo (ISP) | 276–279 |
| Composite command (macro) | A list of commands that is itself a command; undo in reverse order | "fits the definition of the Composite design pattern" | 279–283 |
| Functional command | `Action`/`Func` as the command | Hard to inspect, serialize, log; lifetime issues | 283–285 |
| Query | A command that does not mutate state | Both halves of CQS fall under Command | 285 |

The book does not implement a separate invoker, a command processor, an undo/redo history stack or `Redo()` listings (only mentioned, pp. 280–285), and its undo uses inverse operations, not state snapshots. For snapshots see Memento (ch20).

## Pitfalls the book names

- Naive undo assumes the operation succeeded; record success and skip undo otherwise (p. 277).
- Undo a composite in reverse order; `List<T>.Reverse()` mutates the list (p. 280).
- Composite commands that ignore failure can leave things half-done; dependent and all-or-nothing composites get "quite complicated" (pp. 280–283).
- Commands do not hide the receiver's original API (p. 276).

## Neighbours

- **Memento**: the Command chapter does not mention it. See `../neighbours.md` §10.
- **Composite**: a macro command is both a list and a command (p. 280).
- **Chain of Responsibility**: the broker chain's query object "is the Command pattern" (ch15, p. 266).
- **Strategy**: the book does not compare them.

## Minimal implementation

Undoable command, rewritten from pp. 274–279. C# 10.

```csharp
public sealed class BankAccount
{
    private const int OverdraftLimit = -500;

    public int Balance { get; private set; }

    public void Deposit(int amount) => Balance += amount;

    public bool Withdraw(int amount)
    {
        if (Balance - amount < OverdraftLimit)
        {
            return false;
        }

        Balance -= amount;
        return true;
    }
}

public interface ICommand
{
    void Call();
    void Undo();
}

public sealed class BankAccountCommand : ICommand
{
    public enum Action { Deposit, Withdraw }

    private readonly BankAccount _account;
    private readonly Action _action;
    private readonly int _amount;
    private bool _succeeded;

    public BankAccountCommand(BankAccount account, Action action, int amount)
    {
        _account = account;
        _action = action;
        _amount = amount;
    }

    public void Call()
    {
        switch (_action)
        {
            case Action.Deposit:
                _account.Deposit(_amount);
                _succeeded = true;
                break;
            case Action.Withdraw:
                _succeeded = _account.Withdraw(_amount);
                break;
        }
    }

    public void Undo()
    {
        if (!_succeeded)
        {
            return; // never undo what did not happen
        }

        switch (_action)
        {
            case Action.Deposit:
                _account.Withdraw(_amount);
                break;
            case Action.Withdraw:
                _account.Deposit(_amount);
                break;
        }
    }
}

public sealed class CompositeCommand : ICommand
{
    private readonly List<ICommand> _commands;

    public CompositeCommand(params ICommand[] commands) => _commands = commands.ToList();

    public void Call() => _commands.ForEach(c => c.Call());

    public void Undo()
    {
        for (int i = _commands.Count - 1; i >= 0; i--)
        {
            _commands[i].Undo();
        }
    }
}
```
