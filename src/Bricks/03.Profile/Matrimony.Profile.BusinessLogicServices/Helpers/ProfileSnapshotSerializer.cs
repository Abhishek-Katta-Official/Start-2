using System.Text.Json;
using System.Text.Json.Serialization;
using Matrimony.Profile.Domain.Values;

namespace Matrimony.Profile.BusinessLogicServices.Helpers;

public static class ProfileSnapshotSerializer
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    public static string Serialize(ProfileSnapshot snapshot) => JsonSerializer.Serialize(snapshot, Options);

    public static string SerializePayload(object payload) => JsonSerializer.Serialize(payload, Options);

    public static ProfileSnapshot Deserialize(string snapshot) =>
        JsonSerializer.Deserialize<ProfileSnapshot>(snapshot, Options) ?? throw new InvalidOperationException("The profile version snapshot is empty.");
}
