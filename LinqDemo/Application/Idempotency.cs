using System.Collections.Concurrent;

namespace IdempotencyDemo.Application;

public sealed record CachedResponse(int StatusCode, object Body);

public sealed record IdempotencyResult(CachedResponse? Response, string? Error)
{
    public bool IsConflict => Error is not null;
}

public interface IIdempotencyStore
{
    Task<IdempotencyResult> ExecuteAsync(
        string scope,
        string key,
        string requestFingerprint,
        Func<Task<CachedResponse>> operation,
        CancellationToken cancellationToken = default);
}
