# Idempotency and C# Concepts Notes

This file summarizes the main ideas discussed while building the small idempotency demo in C#.

## 1. What is idempotency?

Idempotency means the same request can be retried without causing a second side effect.

Example:
- First `POST /orders` with `Idempotency-Key: checkout-123` creates the order.
- If the client sends the same request again with the same key, the server returns the same result instead of creating another order.
- If the client reuses the same key but sends different data, the server rejects it with a conflict.

This is important for network retries, duplicate requests, and user double-clicks.

---

## 2. `sealed` in C#

`sealed` means a class cannot be inherited.

```csharp
public sealed class InMemoryIdempotencyStore
{
}
```

This is similar to Java's `final class`.

It is not the same as Java's `permits` feature. Java's `permits` restricts which classes may implement or extend a type. C# does not have a direct equivalent to that syntax.

---

## 3. `record` in C#

A record is a special data-focused type used to represent values.

```csharp
public sealed record CachedResponse(int StatusCode, object Body);
```

Records automatically provide:
- a constructor
- properties
- value-based equality
- useful `ToString()`

This is ideal for DTOs and response models.

---

## 4. `sealed record`

```csharp
public sealed record IdempotencyResult(CachedResponse? Response, string? Error)
{
    public bool IsConflict => Error is not null;
}
```

This means:
- the record cannot be inherited
- it stores a response and an optional error
- `IsConflict` returns `true` when an error exists

In plain English:

> The result is either a normal cached response or a conflict/error result.

---

## 5. `IdempotencyResult` breakdown

```csharp
public sealed record IdempotencyResult(CachedResponse? Response, string? Error)
{
    public bool IsConflict => Error is not null;
}
```

### `CachedResponse? Response`
The response the operation produced or cached.

It can be `null`.

### `string? Error`
An optional error message.

It can be `null`.

### `IsConflict`
A computed property.

```csharp
Error is not null
```

If error exists, the request is conflict-like.

Example:

```csharp
var result = new IdempotencyResult(
    response: null,
    error: "Same key used with different payload.");

Console.WriteLine(result.IsConflict); // true
```

---

## 6. Interface explanation

```csharp
public interface IIdempotencyStore
{
    Task<IdempotencyResult> ExecuteAsync(
        string scope,
        string key,
        string requestFingerprint,
        Func<Task<CachedResponse>> operation,
        CancellationToken cancellationToken = default);
}
```

This defines a contract for all idempotency storage implementations.

### `Task<IdempotencyResult>`
The method is asynchronous and eventually returns an `IdempotencyResult`.

### `string scope`
A logical grouping for the operation, for example `create-order`.

### `string key`
The client-provided idempotency key.

### `string requestFingerprint`
A hash or signature of the request body to detect if the same key is being reused with different data.

### `Func<Task<CachedResponse>> operation`
A function that runs the actual business logic and returns a `CachedResponse`.

This is one of the most important design patterns here: the store decides whether to run the operation or return the earlier result.

### `CancellationToken cancellationToken = default`
Allows the request to be cancelled if the client disconnects or the server stops processing.

---

## 7. Why this block matters

This block is the core of the architecture:

- the interface describes the contract
- the implementation decides if a request is duplicate
- the operation is only executed once
- repeated requests reuse the first result
- changed payloads are rejected with conflict

This keeps the business code and the idempotency logic separated.

---

## 8. High-level flow

The flow is:

1. Client sends request with `Idempotency-Key`.
2. Service creates a fingerprint from the payload.
3. `IIdempotencyStore.ExecuteAsync(...)` checks for an existing result for that key and scope.
4. If the same request is retried, return the same response.
5. If the key is reused with different payload, return a conflict.
6. If it is a new request, execute the business logic and store the response.

---

## 9. Why the design is good for future changes

This is better than hardcoding one store or one business rule.

The application depends on the interface, not a concrete class.

That means later you can replace:
- in-memory storage
- Redis storage
- database storage

without changing the actual endpoint logic.

This is the same idea as using interfaces in Spring Boot services: the implementation can change while the contract stays stable.

---

## 10. revise these core concepts in order:

To understand this block properly, revise these concepts in this exact order:

1. **Interfaces**  
   Learn how contracts work and why `IIdempotencyStore` is useful.

2. **Classes vs objects**  
   Understand how a class defines behavior and an object stores runtime state.

3. **Records**  
   Learn why `record` is used for data transfer and value-based equality.

4. **Nullable reference types**  
   Understand `?`, such as `CachedResponse?` and `string?`.

5. **Generics**  
   Understand `Task<IdempotencyResult>` and why generic types matter.

6. **Async and await**  
   Learn how asynchronous methods return a `Task` and complete later.

7. **Delegates and `Func<>`**  
   Understand how a method can receive another function as an argument.

8. **Optional parameters**  
   Learn what `cancellationToken = default` means.

9. **CancellationToken**  
   Understand how operations can be cancelled safely.

10. **Dependency injection**  
   Learn how interfaces are injected into services.

11. **Idempotency and request fingerprinting**  
   Understand how same-key duplicate requests are detected and why the fingerprint matters.

---

## 11. Key C# concepts to revise

To understand this fully, revise these topics:

- interfaces
- records
- async/await
- Task and generic types
- Func delegates
- nullable reference types
- dependency injection
- cancellation tokens
- idempotency and request fingerprinting

---

## 12. In one sentence

This design says: “For a given operation and idempotency key, either return the original successful result for the same request, or reject it if the same key is used with different data.”
