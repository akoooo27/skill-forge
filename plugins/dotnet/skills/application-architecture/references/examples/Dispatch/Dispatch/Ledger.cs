namespace Dispatch;

public sealed record Request(Guid Id, int Crates, string Destination);
public sealed record Collection(Request Request, string? Receipt = null);
public enum Decision { Invalid, Accepted, Duplicate, Full, Conflict }

// One depot, one departure with 12 spaces, one writer process.
// The accepted row is also the inbox record and the pending work item.
public sealed class Ledger(string path)
{
    private readonly Lock gate = new();
    private readonly Snapshot<Collection> rows = new(path);

    public Decision Accept(Request request)
    {
        if (request.Id == Guid.Empty || request.Crates < 1 || string.IsNullOrWhiteSpace(request.Destination))
            return Decision.Invalid;

        lock (gate)
        {
            var all = rows.Load();
            if (all.TryGetValue(request.Id, out var item))
                return item.Request == request ? Decision.Duplicate : Decision.Conflict;
            if (request.Crates > 12 - all.Values.Sum(x => x.Request.Crates))
                return Decision.Full;
            all.Add(request.Id, new Collection(request));
            rows.Replace(all);
            return Decision.Accepted;
        }
    }

    public Collection? Find(Guid id)
    {
        lock (gate) return rows.Load().GetValueOrDefault(id);
    }

    internal Request[] Pending()
    {
        lock (gate)
            return rows.Load().Values.Where(x => x.Receipt is null).Select(x => x.Request).ToArray();
    }

    internal void Confirm(Guid id, string receipt)
    {
        lock (gate)
        {
            var all = rows.Load();
            all[id] = all[id] with { Receipt = receipt };
            rows.Replace(all);
        }
    }
}
