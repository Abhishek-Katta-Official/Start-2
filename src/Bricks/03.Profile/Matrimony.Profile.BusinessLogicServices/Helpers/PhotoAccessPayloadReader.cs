using System.Text.Json;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public static class PhotoAccessPayloadReader
{
    public static Guid? ReadRequesterUserId(string payload) =>
        Guid.TryParse(ReadProperty(payload, "requesterUserId"), out var userId) ? userId : null;

    public static string ReadRequestId(string payload) => ReadProperty(payload, "requestId") ?? string.Empty;

    private static string? ReadProperty(string payload, string name)
    {
        using var document = JsonDocument.Parse(payload);
        return document.RootElement.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
    }
}
