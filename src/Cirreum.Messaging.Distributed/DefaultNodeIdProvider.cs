namespace Cirreum.Messaging;

/// <summary>
/// Default <see cref="INodeIdProvider"/>: the name of the replica or machine, followed by a random suffix that
/// belongs to this process.
/// </summary>
/// <remarks>
/// <para>
/// The suffix keeps two processes with the same name apart, such as two apps that share an App Service instance. With
/// the same id, each would take the messages of the other for its own and skip them.
/// </para>
/// <para>
/// The name is the first non-empty value of:
/// (1) <c>CONTAINER_APP_REPLICA_NAME</c> — Azure Container Apps replica name.
/// (2) <c>WEBSITE_INSTANCE_ID</c> — Azure App Service instance ID.
/// (3) <c>HOSTNAME</c> — container hostname (Kubernetes, generic container runtimes).
/// (4) <see cref="Environment.MachineName"/> — local development and unmanaged environments.
/// </para>
/// </remarks>
public sealed class DefaultNodeIdProvider : INodeIdProvider {

	/// <summary>
	/// Resolves the node id once at construction and caches the result.
	/// </summary>
	public DefaultNodeIdProvider() {
		this.NodeId = $"{ResolveName()}:{Guid.NewGuid().ToString("N")[..8]}";
	}

	/// <inheritdoc />
	public string NodeId { get; }

	private static string ResolveName() {
		var containerAppReplica = Environment.GetEnvironmentVariable("CONTAINER_APP_REPLICA_NAME");
		if (!string.IsNullOrWhiteSpace(containerAppReplica)) {
			return containerAppReplica;
		}
		var appServiceInstance = Environment.GetEnvironmentVariable("WEBSITE_INSTANCE_ID");
		if (!string.IsNullOrWhiteSpace(appServiceInstance)) {
			return appServiceInstance;
		}
		var hostname = Environment.GetEnvironmentVariable("HOSTNAME");
		if (!string.IsNullOrWhiteSpace(hostname)) {
			return hostname;
		}
		return Environment.MachineName;
	}

}
