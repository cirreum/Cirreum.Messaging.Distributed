namespace Cirreum.Messaging.Distributed.Tests;

/// <summary>
/// Overrides the delivery settings, which belong to the sending process and not to the message.
/// </summary>
[MessageVersion("test.delivery-preference", "1")]
public sealed record DeliveryPreferenceTestMessage(string Payload) : DistributedMessage {

	public override bool? UseBackgroundDelivery { get; set; } = true;

	public override DistributedMessagePriority Priority { get; set; } = DistributedMessagePriority.TimeSensitive;

}
