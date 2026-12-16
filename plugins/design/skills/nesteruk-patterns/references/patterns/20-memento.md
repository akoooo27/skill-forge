# Memento (ch20, pp. 335–342)

**Intent in the book.** Hand out tokens that can restore the system to a prior state (Summary, p. 341). A memento is a dedicated, read-only object with no behaviour of its own, good only for feeding back into the system (p. 335). Use it when you don't need to replay every change, only to roll back to particular states (p. 335).

## Use it when

- You need to return to a particular earlier state, not replay every operation (p. 335).
- You want undo/redo and each state is small enough to keep all of them (pp. 337, 341).
- A command's effects are "far-reaching and difficult to predict", so undo by inverse operation is unrealistic: snapshot state inside the command and restore it in `Undo()` (pp. 340–341).

## Do not use it, or use something lighter, when

- The inverse operation is simple and predictable (deposit/withdraw): Command's do-the-opposite undo is enough (ch16, pp. 276–279; p. 340).
- State is large: making a memento for every change is "quite often unrealistic" (p. 340); recording all states assumes small tokens (p. 341).

## Forms the book shows

| Form | What it is | Pages |
|---|---|---|
| Returned token | Each state-changing method returns an immutable memento; `Restore(memento)` jumps back | 335–337 |
| Undo and redo | The originator keeps a list of mementos and a current index; `Undo()`/`Redo()` move the index | 337–340 |
| Memento inside Command | A command snapshots state before acting and restores it in `Undo()` | 340–341 |

Prototype can produce the snapshot when the state is too complex to copy by hand; keep salient and temporary data apart (p. 341).

## Pitfalls the book names

- A mutable memento lets you restore a state that never existed: make it immutable (p. 336).
- A constructor cannot hand out the initial memento; store it internally (p. 337).
- Redo needs an explicit current pointer; `Restore` must append to the history or undo breaks afterwards (pp. 338–339).
- Class vs struct: a class lets `null` mean "no memento"; a struct needs `Nullable<T>`, an option type or a sentinel value (p. 342).
- The book's undo/redo code does not discard redo history when a new change follows an undo. The book does not discuss it; the version below does it as the skill's own fix.

## Neighbours

- **Command**: Command records operations and undoes by inversion; Memento records state and restores it; combine them when inversion is unpredictable (pp. 335, 340–341). See `../neighbours.md` §10.
- **Prototype**: may produce the snapshot (p. 341).
- **Observer**: the `IDisposable` returned by `Subscribe()` is "the Memento pattern at work!" (ch22, p. 357).

## Minimal implementation

Bank account with undo and redo, rewritten from pp. 335–340. Unlike the book, a change after an undo drops the redo history. C# 10.

```csharp
public sealed class Memento
{
    public Memento(int balance) => Balance = balance;
    public int Balance { get; } // immutable: no state that never existed
}

public sealed class BankAccount
{
    private readonly List<Memento> _history = new();
    private int _current;
    private int _balance;

    public BankAccount(int balance)
    {
        _balance = balance;
        _history.Add(new Memento(balance));
    }

    public int Balance => _balance;

    public Memento Deposit(int amount)
    {
        _balance += amount;
        return Record();
    }

    public void Restore(Memento memento)
    {
        _balance = memento.Balance;
        Record();
    }

    public Memento? Undo() => Move(-1);

    public Memento? Redo() => Move(+1);

    private Memento Record()
    {
        _history.RemoveRange(_current + 1, _history.Count - _current - 1); // drop redo history
        var memento = new Memento(_balance);
        _history.Add(memento);
        _current = _history.Count - 1;
        return memento;
    }

    private Memento? Move(int step)
    {
        int target = _current + step;
        if (target < 0 || target >= _history.Count)
        {
            return null;
        }

        _current = target;
        _balance = _history[_current].Balance;
        return _history[_current];
    }
}
```
