builder.Services.AddDbContext<AppDb>(o => o.UseSqlServer(conn));
builder.Services.AddScoped<ReportService>();
app.MapGet("/reports/{tenantId:guid}", async (Guid tenantId, ReportService reports) => Results.Ok(await reports.Get(tenantId)));
