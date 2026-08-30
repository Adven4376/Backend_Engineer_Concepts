using System.Collections.Concurrent;
using IdempotencyDemo.Application;

namespace IdempotencyDemo.Infrastructure;

public sealed class InMemoryIdempotencyStore : IIdempotencyStore
{
    private readonly ConcurrentDictionary<string, Entry> entries = new();

    public async Task<IdempotencyResult> ExecuteAsync(
        string scope,
        string key,
        string requestFingerprint,
        Func<Task<CachedResponse>> operation,
        CancellationToken cancellationToken = default)
    {
        var storageKey = $"{scope}:{key}";
        var candidate = new Entry(requestFingerprint);
        var entry = entries.GetOrAdd(storageKey, candidate);

        if (!string.Equals(entry.RequestFingerprint, requestFingerprint, StringComparison.Ordinal))
        {
            return new(null, "This Idempotency-Key was already used with a different request.");
        }

        if (ReferenceEquals(entry, candidate))
        {
            try
            {
                entry.Completion = operation();
                var response = await entry.Completion.WaitAsync(cancellationToken);
                return new(response, null);
            }
            catch
            {
                entries.TryRemove(new KeyValuePair<string, Entry>(storageKey, entry));
                throw;
            }
        }

        var cachedResponse = await entry.Completion!.WaitAsync(cancellationToken);
        return new(cachedResponse, null);
    }

    private sealed class Entry(string requestFingerprint)
    {
        public string RequestFingerprint { get; } = requestFingerprint;
        public Task<CachedResponse>? Completion { get; set; }
    }
}
