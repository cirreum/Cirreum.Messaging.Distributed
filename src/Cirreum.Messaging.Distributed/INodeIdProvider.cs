namespace Cirreum.Messaging;

/// <summary>
/// Provides a stable identifier for the current process replica/node for use in
/// distributed message echo prevention and audit.
/// </summary>
/// <remarks>
/// <para>
/// Distinct from <see cref="DistributedMessageEnvelope.ProducerId"/>, which identifies
/// the application/head and is shared across all replicas of the same deployed head.
/// <c>NodeId</c> uniquely identifies a single running process — every replica of every
/// head has a different <c>NodeId</c>.
/// </para>
/// <para>
/// The distinction matters for echo prevention. When a head subscribes to a topic it also publishes to, the broker
/// delivers its own messages back to it. The replica that published one has already handled it locally and skips it;
/// another replica of the same head (different <c>NodeId</c>, same <c>ProducerId</c>) handles it. Two processes must
/// never share an id, or each skips the messages of the other.
/// </para>
/// <para>
/// <see cref="DefaultNodeIdProvider"/> uses the name of the replica or machine with a random suffix. Apps that need
/// deterministic identifiers
/// (e.g., for integration tests) register a custom implementation.
/// </para>
/// </remarks>
public interface INodeIdProvider {

	/// <summary>
	/// Gets the unique identifier for the current process replica.
	/// Stable for the lifetime of the process; not stable across restarts.
	/// </summary>
	string NodeId { get; }

}
