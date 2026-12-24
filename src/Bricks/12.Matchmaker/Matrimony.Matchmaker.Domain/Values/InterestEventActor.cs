using System.Text.Json;

namespace Matrimony.Matchmaker.Domain.Values;

public sealed record InterestEventActor(Guid UserId, Guid? MemberUserId)
{
    public static InterestEventActor? Read(string payload)
    {
        using var document = JsonDocument.Parse(payload);
        return ReadId(document.RootElement, "ActorUserId") is { } userId ? new(userId, ReadId(document.RootElement, nameof(MemberUserId))) : null;
    }

    private static Guid? ReadId(JsonElement payload, string name) =>
        payload.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String && value.TryGetGuid(out var id) ? id : null;
}
