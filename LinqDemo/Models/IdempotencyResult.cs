namespace IdempotencyDemo.Models;

public sealed record IdempotencyResult(CachedResponse? Response, string? Error)
{
    public bool IsConflict => Error is not null;
}
