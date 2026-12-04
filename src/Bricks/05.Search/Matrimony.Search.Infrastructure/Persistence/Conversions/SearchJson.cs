using System.Text.Json;
using System.Text.Json.Serialization;

namespace Matrimony.Search.Infrastructure.Persistence.Conversions;

public static class SearchJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    public static string Write<TValue>(List<TValue> values) => JsonSerializer.Serialize(values, Options);

    public static List<TValue> Read<TValue>(string json) =>
        string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<TValue>>(json, Options) ?? [];
}
