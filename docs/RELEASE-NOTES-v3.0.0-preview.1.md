# Cirreum.Messaging.Distributed 3.0.0-preview.1 — one way to handle a received message

The first preview of Cirreum.Messaging.Distributed 3.0.0, the package's move to .NET 11.

## What's in this preview

**Targets `net11.0`**, on `Cirreum.Kernel` 3.0. `net10.0` applications stay on 2.x, which continues to be serviced.

**`DistributedMessageHandler<T>` is gone.** It ran where a message was published, never where it was received. Implement
`IDomainEventHandler<DistributedMessageReceived<T>>` for received messages, or `IDomainEventHandler<T>` to react when
publishing.

**The wire format is the same.** Applications on 2.x and 3.x can exchange messages.

## Compatibility

Breaking: see [MIGRATION-v3.md](MIGRATION-v3.md). This is a prerelease; the 3.0.0 surface may still change
before GA.

## See also

- [MIGRATION-v3.md](MIGRATION-v3.md)
- [CHANGELOG.md](CHANGELOG.md) — `[Unreleased]` collects every 3.0.0 change across the previews.
