using Microsoft.EntityFrameworkCore;

public enum Outcome { Consumed, Unavailable, InvalidQuantity }

public sealed class ConsumptionHandler(IDbContextFactory<StockDb> contexts)
{
    public async Task<Outcome> Consume(Guid plant, int component, int amount, CancellationToken ct)
    {
        if (amount <= 0) return Outcome.InvalidQuantity;

        await using var db = await contexts.CreateDbContextAsync(ct);
        var changed = await db.ComponentBins
            .Where(b => b.PlantId == plant && b.ComponentId == component && b.Available >= amount)
            .ExecuteUpdateAsync(s => s.SetProperty(b => b.Available, b => b.Available - amount), ct);

        return changed == 1 ? Outcome.Consumed : Outcome.Unavailable;
    }
}
