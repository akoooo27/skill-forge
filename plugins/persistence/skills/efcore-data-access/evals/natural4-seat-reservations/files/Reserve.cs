// One scoped BookingDb per HTTP request. No ambient transaction.
public async Task<IResult> Reserve(BookingDb db, int tenantId, ReserveInput input, CancellationToken ct) {
    var prior = await db.Reservations.AsNoTracking().SingleOrDefaultAsync(
        r => r.TenantId == tenantId && r.RequestKey == input.RequestKey, ct);
    if (prior is not null) return Results.Ok(new { prior.Id });
    var workshop = await db.Workshops.AsNoTracking().SingleAsync(
        w => w.TenantId == tenantId && w.Id == input.WorkshopId, ct);
    if (workshop.Capacity - workshop.Allocated < input.Quantity)
        return Results.Conflict("Full");
    await db.Workshops.Where(w => w.TenantId == tenantId && w.Id == input.WorkshopId)
        .ExecuteUpdateAsync(s => s.SetProperty(w => w.Allocated, w => w.Allocated + input.Quantity), ct);
    var reservation = new Reservation { Id = Guid.NewGuid(), TenantId = tenantId,
        RequestKey = input.RequestKey, WorkshopId = input.WorkshopId, Quantity = input.Quantity };
    db.Add(reservation);
    try { await db.SaveChangesAsync(ct); }
    catch (DbUpdateException ex) when (IsUniqueKeyViolation(ex)) {
        var existing = await db.Reservations.AsNoTracking().SingleAsync(
            r => r.TenantId == tenantId && r.RequestKey == input.RequestKey, ct);
        return Results.Ok(new { existing.Id });
    }
    return Results.Ok(new { reservation.Id });
}
public record ReserveInput(string RequestKey, long WorkshopId, int Quantity);
// IsUniqueKeyViolation recognizes SQL Server 2601 and 2627.
