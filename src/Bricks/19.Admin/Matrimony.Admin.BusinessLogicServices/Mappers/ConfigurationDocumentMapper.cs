using System.Text.Json;
using Matrimony.Admin.Domain.Entities;
using Matrimony.Admin.DTOs.Responses;

namespace Matrimony.Admin.BusinessLogicServices.Mappers;

public static class ConfigurationDocumentMapper
{
    public static ConfigurationDocumentResponse MapToResponse(this ConfigurationDocument document) =>
        new(document.Area, document.Key, ToJson(document.PublishedContent), ToJson(document.DraftContent), document.Version, document.HasDraft, document.PublishedOn, document.DraftSavedOn);

    public static PublishedConfigurationResponse? MapToPublished(this ConfigurationDocument document) =>
        ToJson(document.PublishedContent) is { } content ? new(document.Key, document.Version, content) : null;

    public static IReadOnlyList<ConfigurationDocumentResponse> MapToResponses(this IEnumerable<ConfigurationDocument> documents) =>
        documents.Select(MapToResponse).ToList();

    public static JsonElement? ToJson(string? content) =>
        content is null ? null : JsonDocument.Parse(content).RootElement.Clone();
}
