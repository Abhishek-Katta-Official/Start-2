using System.Text.Json;
using System.Text.Json.Serialization;
using Matrimony.Preferences.Domain.Values;

namespace Matrimony.Preferences.Infrastructure.Persistence.Conversions;

public static class PreferenceJson
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    public static string Write(List<PreferenceCriterion> criteria) => JsonSerializer.Serialize(criteria, Options);

    public static List<PreferenceCriterion> Read(string json) =>
        string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<PreferenceCriterion>>(json, Options) ?? [];
}
