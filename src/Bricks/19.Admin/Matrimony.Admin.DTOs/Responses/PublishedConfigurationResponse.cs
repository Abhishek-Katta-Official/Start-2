using System.Text.Json;

namespace Matrimony.Admin.DTOs.Responses;

public sealed record PublishedConfigurationResponse(string Key, int Version, JsonElement Content);
