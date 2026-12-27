public record DispatchCard(long Id, DateTime CreatedAt, string Subject);
public async Task<IResult> GetCards(DispatchDb db, int tenantId, int pageSize, Cursor? cursor, CancellationToken ct) {
    var query = db.Jobs.AsNoTracking()
        .Where(j => j.TenantId == tenantId && j.State == JobState.Ready);
    if (cursor is not null) {
        var beforeTime = cursor.CreatedAt;
        var beforeId = cursor.Id;
        query = query.Where(j => j.CreatedAt < beforeTime ||
            (j.CreatedAt == beforeTime && j.Id < beforeId));
    }
    var rows = await query.OrderByDescending(j => j.CreatedAt).ThenByDescending(j => j.Id)
        .Select(j => new DispatchCard(j.Id, j.CreatedAt, j.Subject))
        .Take(pageSize + 1).ToListAsync(ct);
    var hasMore = rows.Count > pageSize;
    if (hasMore) rows.RemoveAt(rows.Count - 1);
    return Results.Ok(new { rows, next = hasMore ? SignCursor(tenantId, rows[^1].CreatedAt, rows[^1].Id) : null });
}
// Jobs has no AutoInclude navigations or global query filters.
// Model: State is HasConversion<string>(); CreatedAt maps timestamp with time zone.
