# Idempotency Demo API

A small ASP.NET Core backend showing how an API can safely handle duplicate `POST` requests.

## Run

```powershell
dotnet run --urls http://localhost:5050
```

## Try it

Send an `Idempotency-Key` with the request. The key represents one client operation, not one HTTP attempt.

```powershell
$headers = @{ "Idempotency-Key" = "checkout-123" }
$body = @{ product = "keyboard"; quantity = 1 } | ConvertTo-Json
Invoke-RestMethod http://localhost:5050/orders -Method Post -Headers $headers -Body $body -ContentType "application/json"
```

Repeat the exact command: it returns the same `orderId` and does not create another order. Reusing `checkout-123` with a different product or quantity returns `409 Conflict`, because silently treating a changed request as the original operation would be unsafe.

## Design

- `OrderService` owns the business operation and creates a request fingerprint.
- `IIdempotencyStore` owns duplicate detection, response caching, and concurrent in-flight request coordination.
- `InMemoryIdempotencyStore` is the demo adapter. Replace it with a database or Redis adapter while keeping the endpoint and service unchanged.
- Failed operations are removed from the store so a client can retry after a transient failure.

The in-memory adapter is process-local and loses data on restart. A production adapter should persist the key, scope, fingerprint, status, response body, and expiry with an atomic insert or compare-and-set operation.
