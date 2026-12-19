namespace Cirreum.Messaging;

using Cirreum.Conductor;
using Microsoft.Extensions.Logging;

/// <summary>
/// Optional base class for a handler that runs in the process that publishes a
/// <typeparamref name="TMessage"/>, when it is published.
/// </summary>
/// <typeparam name="TMessage">The distributed message type being handled. Must inherit
/// <see cref="DistributedMessage"/>.</typeparam>
/// <remarks>
/// <para>
/// It does not run for a message that arrives from another process. To handle those, implement
/// <see cref="IDomainEventHandler{TDomainEvent}"/> of <see cref="DistributedMessageReceived{TMessage}"/>.
/// </para>
/// <para>
/// The base class only adds a logger. Implementing <see cref="IDomainEventHandler{TDomainEvent}"/> of
/// <typeparamref name="TMessage"/> does the same.
/// </para>
/// </remarks>
public abstract class DistributedMessageHandler<TMessage>(
	ILogger<DistributedMessageHandler<TMessage>> logger
) : IDomainEventHandler<TMessage> where TMessage : DistributedMessage {

	/// <summary>
	/// Logger for derived handler use.
	/// </summary>
	protected ILogger<DistributedMessageHandler<TMessage>> Logger { get; } = logger;

	/// <inheritdoc/>
	public Task HandleAsync(
		TMessage notification,
		CancellationToken cancellationToken = default) =>
		this.ProcessAsync(notification, cancellationToken);

	/// <summary>
	/// Processes the published message.
	/// </summary>
	protected abstract Task ProcessAsync(TMessage message, CancellationToken cancellationToken);

}
