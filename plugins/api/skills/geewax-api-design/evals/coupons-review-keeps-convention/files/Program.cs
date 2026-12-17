using Promo.Api.Data;
using Promo.Api.Endpoints;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<PromoStore>();

var app = builder.Build();
app.MapCampaignEndpoints();
app.MapCouponEndpoints();
app.Run();
