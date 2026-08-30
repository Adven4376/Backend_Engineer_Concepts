using IdempotencyDemo.Application;
using IdempotencyDemo.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IIdempotencyStore, InMemoryIdempotencyStore>();
builder.Services.AddSingleton<OrderService>();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    service = "idempotency-demo",
    usage = "POST /orders with an Idempotency-Key header"
}));

app.MapPost("/orders", async (HttpRequest request, CreateOrder command, OrderService orders, CancellationToken cancellationToken) =>
{
    var key = request.Headers["Idempotency-Key"].ToString();
    if (string.IsNullOrWhiteSpace(key))
    {
        return Results.BadRequest(new { error = "The Idempotency-Key header is required." });
    }

    var result = await orders.CreateAsync(key, command, cancellationToken);
    return result.IsConflict
        ? Results.Conflict(new { error = result.Error })
        : Results.Json(result.Response!.Body, statusCode: result.Response.StatusCode);
});

app.Run();
