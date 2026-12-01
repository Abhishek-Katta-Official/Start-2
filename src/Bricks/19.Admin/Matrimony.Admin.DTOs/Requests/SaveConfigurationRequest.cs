using System.Text.Json;

namespace Matrimony.Admin.DTOs.Requests;

public sealed record SaveConfigurationRequest(JsonElement Content);
