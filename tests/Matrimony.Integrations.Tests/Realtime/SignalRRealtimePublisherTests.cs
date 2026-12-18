using Matrimony.Integrations.Abstractions.Realtime;
using Matrimony.Integrations.SignalR.Publishing;
using Matrimony.Integrations.Tests.Support;

namespace Matrimony.Integrations.Tests.Realtime;

public sealed class SignalRRealtimePublisherTests
{
    private static readonly RealtimeMessage Message = new(RealtimeTopics.NotificationCreated, """{"notificationId":"n-1"}""", DateTimeOffset.UnixEpoch);

    [Fact]
    public async Task Sends_the_envelope_to_each_requested_user_group_on_the_realtime_method()
    {
        var (hub, publisher) = CreatePublisher();
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();

        await publisher.PublishToUsersAsync([first, second, first, Guid.Empty], Message, CancellationToken.None);

        Assert.Equal([$"realtime user:{first:D}", $"realtime user:{second:D}"], hub.Recorder.Calls.SelectMany(call => call.Groups.Select(group => $"{call.Method} {group}")));
    }

    [Fact]
    public async Task Carries_topic_payload_and_occurred_on()
    {
        var (hub, publisher) = CreatePublisher();

        await publisher.PublishToUserAsync(Guid.NewGuid(), Message, CancellationToken.None);

        var envelope = Assert.IsType<RealtimeEnvelope>(hub.Recorder.Calls.Single().Arguments.Single());
        Assert.Equal((Message.Topic, "n-1", Message.OccurredOn), (envelope.Topic, envelope.Payload.GetProperty("notificationId").GetString(), envelope.OccurredOn));
    }

    [Fact]
    public async Task Sends_nothing_when_no_user_is_given()
    {
        var (hub, publisher) = CreatePublisher();

        await publisher.PublishToUsersAsync([Guid.Empty], Message, CancellationToken.None);

        Assert.Empty(hub.Recorder.Calls);
    }

    [Fact]
    public async Task Logs_a_failed_send_without_throwing_or_naming_the_recipients()
    {
        var hub = new RecordingHubContext();
        var logger = new CapturingLogger<SignalRRealtimePublisher>();
        hub.Recorder.ShouldFail = true;
        var userId = Guid.NewGuid();

        await new SignalRRealtimePublisher(hub, logger).PublishToUserAsync(userId, Message, CancellationToken.None);

        Assert.DoesNotContain(userId.ToString(), logger.Entries.Single().Message);
    }

    [Fact]
    public async Task Refuses_an_oversized_payload_before_sending()
    {
        var (hub, publisher) = CreatePublisher();
        var oversized = Message with { PayloadJson = $$"""{"text":"{{new string('a', RealtimeEnvelopeMapper.MaximumPayloadBytes)}}"}""" };

        await Assert.ThrowsAsync<ArgumentException>(() => publisher.PublishToUserAsync(Guid.NewGuid(), oversized, CancellationToken.None));

        Assert.Empty(hub.Recorder.Calls);
    }

    private static (RecordingHubContext Hub, SignalRRealtimePublisher Publisher) CreatePublisher()
    {
        var hub = new RecordingHubContext();
        return (hub, new SignalRRealtimePublisher(hub, new CapturingLogger<SignalRRealtimePublisher>()));
    }
}
