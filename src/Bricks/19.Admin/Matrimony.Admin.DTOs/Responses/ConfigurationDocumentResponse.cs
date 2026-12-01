using System.Text.Json;

namespace Matrimony.Admin.DTOs.Responses;

public sealed record ConfigurationDocumentResponse(
    string Area,
    string Key,
    JsonElement? Published,
    JsonElement? Draft,
    int Version,
    bool HasDraft,
    DateTimeOffset? PublishedOn,
    DateTimeOffset? DraftSavedOn);
