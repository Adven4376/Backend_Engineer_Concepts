using IdempotencyDemo.Infrastructure;
using IdempotencyDemo.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<IIdempotencyStore, InMemoryIdempotencyStore>();
builder.Services.AddSingleton<OrderService>();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    service = "idempotency-demo",
    usage = "POST /orders with an Idempotency-Key header"
}));

app.MapControllers();

app.Run();
