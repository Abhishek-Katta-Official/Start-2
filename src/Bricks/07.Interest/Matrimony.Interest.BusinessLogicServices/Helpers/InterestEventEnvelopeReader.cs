using System.Text.Json;
using Matrimony.Interest.Domain.Entities;
using Matrimony.SharedKernel.Interests;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public static class InterestEventEnvelopeReader
{
    public static InterestEventEnvelope Read(InterestOutboxMessage message)
    {
        using var payload = JsonDocument.Parse(message.Payload);
        return new(message.Id, message.EventType, message.InterestRequestId, message.ConnectionId, ReadGuid(payload, "SenderUserId", "MemberAUserId"), ReadGuid(payload, "ReceiverUserId", "MemberBUserId"), message.Payload, message.OccurredOn);
    }

    public static string? ReadText(InterestEventEnvelope envelope, string name)
    {
        using var payload = JsonDocument.Parse(envelope.Payload);
        return payload.RootElement.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
    }

    public static Guid? ReadActorUserId(InterestEventEnvelope envelope) =>
        Guid.TryParse(ReadText(envelope, "ActorUserId"), out var actorUserId) ? actorUserId : null;

    private static Guid? ReadGuid(JsonDocument payload, params string[] names) =>
        names.Select(name => payload.RootElement.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String && Guid.TryParse(value.GetString(), out var id) ? id : (Guid?)null)
            .FirstOrDefault(id => id is not null);
}
