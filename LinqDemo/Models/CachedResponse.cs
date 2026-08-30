namespace IdempotencyDemo.Models;

public sealed record CachedResponse(int StatusCode, object Body);
