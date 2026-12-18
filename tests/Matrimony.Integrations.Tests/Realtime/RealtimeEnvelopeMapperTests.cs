using Matrimony.Integrations.Abstractions.Realtime;
using Matrimony.Integrations.SignalR.Publishing;

namespace Matrimony.Integrations.Tests.Realtime;

public sealed class RealtimeEnvelopeMapperTests
{
    [Fact]
    public void Maps_an_empty_payload_to_an_empty_object()
    {
        var envelope = new RealtimeMessage(RealtimeTopics.ChatMessageSent, "", DateTimeOffset.UnixEpoch).MapToEnvelope();

        Assert.Equal("{}", envelope.Payload.GetRawText());
    }

    [Fact]
    public void Refuses_a_payload_over_four_kilobytes()
    {
        var payload = $$"""{"text":"{{new string('a', RealtimeEnvelopeMapper.MaximumPayloadBytes)}}"}""";

        Assert.Throws<ArgumentException>(() => new RealtimeMessage(RealtimeTopics.ChatMessageSent, payload, DateTimeOffset.UnixEpoch).MapToEnvelope());
    }
}
