builder.Services.AddHttpClient<IEmail, Email>(c => c.BaseAddress = new Uri(builder.Configuration["Email:Url"]!));
builder.Services.AddDbContext<BillingDb>(o => o.UseSqlServer(connectionString));
builder.Services.AddControllers();
