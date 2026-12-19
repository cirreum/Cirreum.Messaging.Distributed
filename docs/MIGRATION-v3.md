# Cirreum.Messaging.Distributed v2 → v3 Migration

## Why v3

v3 is the package's move to .NET 11. It also removes a base class whose name promised something it did not do.

## Breaking Changes — Find/Replace Table

| Removed or changed | Replace with |
|---|---|
| `net10.0` | `net11.0`. A `net10.0` application stays on 2.x. |
| `DistributedMessageHandler<T>`, to react where the message is published | `IDomainEventHandler<T>` |
| `DistributedMessageHandler<T>`, meant to handle a received message | `IDomainEventHandler<DistributedMessageReceived<T>>` |

## Migration Walkthrough

1. **Target `net11.0`** and use the .NET 11 SDK.
2. **Decide where each `DistributedMessageHandler<T>` should run.** It only ever ran in the application that published the
   message. Where that was intended, implement `IDomainEventHandler<T>`:

   ```csharp
   public sealed class OrderPlacedHandler(ILogger<OrderPlacedHandler> logger)
   	: IDomainEventHandler<OrderPlaced> {

   	public Task HandleAsync(OrderPlaced message, CancellationToken cancellationToken) {
   		logger.LogInformation("Published {Number}", message.Number);
   		return Task.CompletedTask;
   	}

   }
   ```

   To handle the message in the application that receives it, implement the handler for
   `DistributedMessageReceived<OrderPlaced>` there, and read `message.Message`.
3. **Rename `ProcessAsync` to `HandleAsync`**, make it public, and take an `ILogger<T>` in the constructor if you used
   `Logger`.

## What Didn't Change

- The wire format. An application on 3.x and one on 2.x read each other's messages, so they can move one at a time.
- `DistributedMessage`, the envelope, the registry, batching and the options.

## Downstream Package Impact

`Cirreum.Runtime.Messaging` moves to `net11.0` with its own major. It does not use the removed class.
