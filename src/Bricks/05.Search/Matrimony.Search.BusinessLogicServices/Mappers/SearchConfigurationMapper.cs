using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.Search.Domain.Entities;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Values;
using Matrimony.Search.DTOs.Requests;
using Matrimony.Search.DTOs.Responses;
using Matrimony.SharedKernel.Extensions;

namespace Matrimony.Search.BusinessLogicServices.Mappers;

public static class SearchConfigurationMapper
{
    public static SearchFieldOverride MapToOverride(this SearchFieldOverrideRequest request) =>
        new(
            request.FieldCode?.Trim().ToUpperInvariant() ?? string.Empty,
            request.Label.TrimToNull(),
            request.HelpText.TrimToNull(),
            request.DisplayOrder,
            request.Visible,
            request.Enabled,
            request.Operators?.Select(value => SearchEnumParser.ParseOperator(value, SearchOperator.In)).Distinct().ToList(),
            request.MinValue,
            request.MaxValue);

    public static SearchFieldOverrideResponse MapToResponse(this SearchFieldOverride setting) =>
        new(setting.FieldCode, setting.Label, setting.HelpText, setting.DisplayOrder, setting.Visible, setting.Enabled, (setting.Operators ?? []).Select(op => op.ToString()).ToList(), setting.MinValue, setting.MaxValue);

    public static SearchScopeConfigurationResponse MapToScopeResponse(this IReadOnlyList<EffectiveSearchField> fields, SearchConfigurationScope scope, Guid? scopeId, int revision, IReadOnlyList<SearchFieldOverride> overrides) =>
        new(scope.ToString(), scopeId, revision, fields.MapToResponses(true), overrides.Select(MapToResponse).ToList());

    public static SearchConfigurationRevisionResponse MapToResponse(this SearchConfigurationRevision revision) =>
        new(revision.RevisionNumber, revision.ChangedByUserId, revision.OverrideCount, revision.PublishedOn);

    public static SearchIndexHealthResponse MapToResponse(this CandidateIndexHealth health) =>
        new(health.DocumentCount, health.DiscoverableCount, health.LastIndexedOn, health.OldestIndexedOn, health.ProjectionVersion);
}
