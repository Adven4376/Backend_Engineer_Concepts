using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace IdempotencyDemo.Application;

public sealed record CreateOrder(string Product, int Quantity);

public sealed record OrderResponse(Guid OrderId, string Product, int Quantity, string Status);

public sealed class OrderService(IIdempotencyStore idempotencyStore)
{
    public Task<IdempotencyResult> CreateAsync(
        string idempotencyKey,
        CreateOrder command,
        CancellationToken cancellationToken)
    {
        var fingerprint = Fingerprint(command);
        return idempotencyStore.ExecuteAsync(
            scope: "create-order",
            key: idempotencyKey,
            requestFingerprint: fingerprint,
            operation: async () =>
            {
                await Task.Delay(50, cancellationToken);
                var response = new OrderResponse(Guid.NewGuid(), command.Product, command.Quantity, "created");
                return new CachedResponse(StatusCodes.Status201Created, response);
            },
            cancellationToken);
    }

    private static string Fingerprint(CreateOrder command)
    {
        var payload = JsonSerializer.Serialize(command);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload)));
    }
}
