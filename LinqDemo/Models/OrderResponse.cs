namespace IdempotencyDemo.Models;

public sealed record OrderResponse(Guid OrderId, string Product, int Quantity, string Status);
