# Cirreum.Messaging.Distributed

[![NuGet Version](https://img.shields.io/nuget/v/Cirreum.Messaging.Distributed.svg?style=flat-square&labelColor=1F1F1F&color=003D8F)](https://www.nuget.org/packages/Cirreum.Messaging.Distributed/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Cirreum.Messaging.Distributed.svg?style=flat-square&labelColor=1F1F1F&color=003D8F)](https://www.nuget.org/packages/Cirreum.Messaging.Distributed/)
[![GitHub Release](https://img.shields.io/github/v/release/cirreum/Cirreum.Messaging.Distributed?style=flat-square&labelColor=1F1F1F&color=FF3B2E)](https://github.com/cirreum/Cirreum.Messaging.Distributed/releases)
[![License](https://img.shields.io/badge/license-MIT-F2F2F2?style=flat-square&labelColor=1F1F1F)](https://github.com/cirreum/Cirreum.Messaging.Distributed/blob/main/LICENSE)
[![.NET](https://img.shields.io/badge/.NET-10.0-003D8F?style=flat-square&labelColor=1F1F1F)](https://dotnet.microsoft.com/)

**Distributed-envelope orchestration for the Cirreum Messaging track — sibling to Cirreum.Messaging (transport).**

## Overview

**Cirreum.Messaging.Distributed** is the distributed-envelope foundation of the Messaging track. It layers distributed message orchestration (typed envelopes, registry, scanning, transport publishing contracts, options) on top of the transport abstractions provided by `Cirreum.Messaging`.

Cirreum.Messaging.Distributed contains:

- **Envelope types** — `DistributedMessage`, `DistributedMessageEnvelope` (a dumb wire record; receivers resolve the inbound type by identity via the registry's `ResolveType(identifier, version)` and deserialize with `DeserializeMessage(Type)`; the channel's wire format is System.Text.Json), `DistributedMessagePriority`, `DistributedMessageReceived`, and `DistributedMessageHandler` (an optional base class for a handler that runs where the message is published, not where it is received)
- **Routing** — `DistributedMessageTargetAttribute` + `MessageTarget` (queue vs topic, per message type; pairs with `[MessageVersion]` from Cirreum.Kernel)
- **Registry** — `IDistributedMessageRegistry` / `DistributedMessageRegistry` (the channel registry over the Kernel's `IMessageRegistry<TBase>` primitive, adding per-type target lookup)
- **Batching strategy** — `IBatchingPolicy` + `BatchingContext` / `BatchingDecision`, the pass-through `DefaultBatchingPolicy`, and the framework-supplied `TimeOfDayBatchingPolicy` (+ `TimeOfDayBatchingOptions` / `TimeOfDayScalingRule`)
- **Node identity** — `INodeIdProvider`, `DefaultNodeIdProvider`
- **Options** — `DistributedMessagingOptions`, `BackgroundDeliveryOptions`, `ReceiverOptions`
- **Metrics** — `IMessagingMetricsService`

This package is the model; the runtime delivery engine (outbound Conductor bridge, batch processor, transport publisher, inbound receiver) lives in `Cirreum.Runtime.Messaging`. It is also pulled transitively by tracks that publish or consume distributed envelopes (e.g., cross-process auth event propagation).

## Two apps, one Domain

A common use is one app that hands work to another: an API accepts requests, and a separate communications app sends the emails. Each is its own host and can live in its own repository. They share the **Domain**, as a package, and nothing else.

The Domain holds the message, next to the rules both apps follow:

```csharp
[MessageVersion("communications.send-email", "1")]
[DistributedMessageTarget(MessageTarget.Queue)]
public sealed record SendEmail(string To, string TemplateId) : DistributedMessage;
```

The API publishes it, as it would any domain event:

```csharp
await publisher.PublishAsync(new SendEmail(customer.Email, "order-confirmed"), cancellationToken: ct);
```

The communications app handles it when it arrives:

```csharp
public sealed class SendEmailHandler(IEmailSender sender)
	: IDomainEventHandler<DistributedMessageReceived<SendEmail>> {

	public Task HandleAsync(DistributedMessageReceived<SendEmail> received, CancellationToken ct) =>
		sender.SendAsync(received.Message.To, received.Message.TemplateId, ct);

}
```

| Where | What goes there |
| --- | --- |
| Domain | The messages and their versions, validation, authorization |
| Publishing app | `IDomainEventHandler<SendEmail>`, if it has to react itself when it publishes |
| Receiving app | `IDomainEventHandler<DistributedMessageReceived<SendEmail>>` |

- **Keep handlers in the host that runs them.** A handler in the Domain runs in every host that uses it.
- **Never change a version that is in use.** Add a new record with the next version, and deploy the receiving app first.
- **A message can arrive more than once.** The handler has to cope with that.
- **A handler runs as the receiving app**, not as the user behind the request. `ReceiverOptions.TrustEnvelopeSubject` changes that, when every app that can send to the queue is trusted.

`Cirreum.Runtime.Messaging` does the sending and receiving in both hosts.

## Relationship to Cirreum.Messaging

`Cirreum.Messaging` (existing) provides generic queue/topic/transport abstractions (`IMessagingQueue`, `IMessagingTopicSender`, `IMessagingClient`, etc.). `Cirreum.Messaging.Distributed` (this package) provides the higher-level distributed-envelope orchestration that composes on top. The two are peers; both reference Cirreum.Kernel directly; composition happens where concrete transports wire to concrete envelope flows.

## Where it fits

```
Base                  — Cirreum.Kernel, Cirreum.Result, Cirreum.Exceptions
Common                ← Cirreum.Messaging.Distributed lives here (peer of Cirreum.Messaging,
                        Cirreum.Common, etc.)
Above                 — Provider tracks compose on top
```

## Versioning

Cirreum.Messaging.Distributed follows [Semantic Versioning](https://semver.org/).

## License

MIT — see [LICENSE](LICENSE).

---

**Cirreum Foundation Framework**  
*Layered simplicity for modern .NET*
