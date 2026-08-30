using IdempotencyDemo.Models;

namespace IdempotencyDemo.Infrastructure;

public interface IIdempotencyStore
{
    Task<IdempotencyResult> ExecuteAsync(
        string scope,
        string key,
        string requestFingerprint,
        Func<Task<CachedResponse>> operation,
        CancellationToken cancellationToken = default);
}
