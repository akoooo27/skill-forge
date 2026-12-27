using System.Text.Json;

namespace Dispatch;

internal sealed class Snapshot<T>(string path)
{
    public Dictionary<Guid, T> Load() => File.Exists(path)
        ? JsonSerializer.Deserialize<Dictionary<Guid, T>>(File.ReadAllBytes(path))
          ?? throw new InvalidDataException(path)
        : [];

    public void Replace(Dictionary<Guid, T> items)
    {
        var staging = path + ".next";
        File.WriteAllBytes(staging, JsonSerializer.SerializeToUtf8Bytes(items));
        File.Move(staging, path, overwrite: true);
    }
}

// Models the courier's own durable idempotency table, separate from the depot.
public sealed class SimulatedCourier(string path) : ICourier
{
    private readonly Snapshot<Collection> bookings = new(path);
    private readonly Lock gate = new();

    public string Book(Request request)
    {
        lock (gate)
        {
            var all = bookings.Load();
            if (all.TryGetValue(request.Id, out var old))
                return old.Request == request ? old.Receipt! : throw new InvalidOperationException("Key reused");
            var receipt = Guid.NewGuid().ToString("N");
            all.Add(request.Id, new Collection(request, receipt));
            bookings.Replace(all);
            return receipt;
        }
    }
}
