Our .NET 8 ASP.NET Core process added an in-memory counter in the following method. It is a singleton.

```csharp
public async Task<bool> Accept(Order o, CancellationToken token)
{
    if (Volatile.Read(ref open) >= cap) return false;
    await verify(o, token);
    Interlocked.Increment(ref open);
    token.ThrowIfCancellationRequested();
    return true;
}
```

cap is a positive constant, open starts at zero and has no other writers. verify is side-effect-free, can be slow, and may throw. A successful acceptance consumes one slot. A rejected, faulted or canceled call must consume none. Review without changes and give us a regression test plan, in at most 300 words.
