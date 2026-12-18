using Matrimony.Integrations.Messaging;

namespace Matrimony.Integrations.Tests.Messaging;

public sealed class IntegrationEventSerializerTests
{
    [Fact]
    public void Writes_and_reads_the_payload_with_the_envelope()
    {
        var header = new IntegrationEventHeader("notification.requested.v1", 1, "interest", DateTimeOffset.UtcNow, TenantId: Guid.NewGuid());

        var integrationEvent = IntegrationEventSerializer.Create(header, new SamplePayload(Guid.NewGuid(), "interest.received"));

        Assert.NotEqual(Guid.Empty, integrationEvent.EventId);
        Assert.Contains("\"typeCode\":\"interest.received\"", integrationEvent.PayloadJson);
        Assert.Equal("interest.received", IntegrationEventSerializer.ReadPayload<SamplePayload>(integrationEvent).TypeCode);
    }

    [Fact]
    public void Keeps_a_given_event_id_so_retries_deduplicate()
    {
        var eventId = Guid.NewGuid();

        var integrationEvent = IntegrationEventSerializer.Create(new IntegrationEventHeader("notification.requested.v1", 1, "interest", DateTimeOffset.UtcNow, EventId: eventId), new SamplePayload(Guid.NewGuid(), "x"));

        Assert.Equal(eventId, integrationEvent.EventId);
    }
}
