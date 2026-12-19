namespace Cirreum.Messaging.Distributed.Tests;

public class DefaultNodeIdProviderTests {

	[Theory]
	[InlineData("CONTAINER_APP_REPLICA_NAME")]
	[InlineData("WEBSITE_INSTANCE_ID")]
	[InlineData("HOSTNAME")]
	public void Two_processes_with_the_same_environment_get_different_ids(string variable) {
		var previous = Environment.GetEnvironmentVariable(variable);
		Environment.SetEnvironmentVariable(variable, "shared-host");
		try {
			var first = new DefaultNodeIdProvider();
			var second = new DefaultNodeIdProvider();

			first.NodeId.Should().NotBe(second.NodeId);
			first.NodeId.Should().Be(first.NodeId);
		} finally {
			Environment.SetEnvironmentVariable(variable, previous);
		}
	}

	[Fact]
	public void The_id_starts_with_the_replica_name() {
		var previous = Environment.GetEnvironmentVariable("CONTAINER_APP_REPLICA_NAME");
		Environment.SetEnvironmentVariable("CONTAINER_APP_REPLICA_NAME", "my-app--abc");
		try {
			new DefaultNodeIdProvider().NodeId.Should().StartWith("my-app--abc:");
		} finally {
			Environment.SetEnvironmentVariable("CONTAINER_APP_REPLICA_NAME", previous);
		}
	}

}
