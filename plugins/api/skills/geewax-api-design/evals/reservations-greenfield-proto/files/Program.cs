var builder = WebApplication.CreateBuilder(args);
builder.Services.AddGrpc().AddJsonTranscoding();

var app = builder.Build();
// Map gRPC services here, for example: app.MapGrpcService<ReservationService>();
app.Run();
