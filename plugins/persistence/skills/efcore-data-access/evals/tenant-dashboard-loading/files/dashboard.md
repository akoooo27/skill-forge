```csharp
var projects = await db.Projects
    .Where(p => p.IsActive)
    .OrderByDescending(p => p.LastUpdatedUtc)
    .ThenByDescending(p => p.LocalId)
    .Take(20)
    .Include(p => p.Tickets.Where(t => t.IsOpen))
    .Include(p => p.Webhooks.Where(w => w.IsEnabled))
    .ToListAsync(ct);
return projects.Select(p => new ProjectRow(
    p.LocalId, p.Name, p.Tickets.Count, p.Webhooks.Count)).ToList();
```

SqlCommand #1: joins a bounded Project subquery to Ticket and Webhook on both TenantId and ProjectLocalId. For tenant 7, project 19, the joined data contains 3,200 rows with repeat occurrences of each open TicketId and enabled WebhookId. The current result is semantically correct but too expensive. Tenant 9 also owns project 19.
