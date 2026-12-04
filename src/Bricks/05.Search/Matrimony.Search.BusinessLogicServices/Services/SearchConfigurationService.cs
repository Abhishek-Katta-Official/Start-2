using Matrimony.Search.BusinessLogicServices.Helpers;
using Matrimony.Search.BusinessLogicServices.Interfaces;
using Matrimony.Search.BusinessLogicServices.Mappers;
using Matrimony.Search.Domain.Enums;
using Matrimony.Search.Domain.Repositories;
using Matrimony.Search.Domain.Rules;
using Matrimony.Search.DTOs.Requests;
using Matrimony.Search.DTOs.Responses;

namespace Matrimony.Search.BusinessLogicServices.Services;

public sealed class SearchConfigurationService(ISearchFieldSettingRepository settings, SearchFieldResolver resolver, SearchConfigurationAuthority authority, SearchFieldSettingWriter writer) : ISearchConfigurationService
{
    public async Task<IReadOnlyList<SearchFieldResponse>> ListEffectiveFieldsAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken) =>
        (await resolver.ReadAsync(tenantId, branchId, cancellationToken)).MapToResponses(true);

    public async Task<SearchScopeConfigurationResponse> ReadScopeAsync(string scope, Guid? scopeId, Guid actorUserId, CancellationToken cancellationToken)
    {
        var level = SearchEnumParser.ParseScope(scope);
        var tenantOfScope = await authority.EnsureAsync(actorUserId, level, scopeId, cancellationToken);
        return await BuildScopeAsync(level, OwnScopeId(level, scopeId), tenantOfScope, cancellationToken);
    }

    public async Task<SearchScopeConfigurationResponse> ReplaceScopeAsync(string scope, Guid? scopeId, ReplaceSearchFieldOverridesRequest request, Guid actorUserId, CancellationToken cancellationToken)
    {
        var level = SearchEnumParser.ParseScope(scope);
        var tenantOfScope = await authority.EnsureAsync(actorUserId, level, scopeId, cancellationToken);
        var parent = SearchFieldConfigurationRules.Resolve(await resolver.ReadParentLayersAsync(level, tenantOfScope, cancellationToken));
        await writer.ReplaceAsync(level, OwnScopeId(level, scopeId), (request.Overrides ?? []).Select(value => value.MapToOverride()).ToList(), parent, actorUserId, cancellationToken);
        return await BuildScopeAsync(level, OwnScopeId(level, scopeId), tenantOfScope, cancellationToken);
    }

    public async Task<IReadOnlyList<SearchConfigurationRevisionResponse>> ListRevisionsAsync(string scope, Guid? scopeId, Guid actorUserId, CancellationToken cancellationToken)
    {
        var level = SearchEnumParser.ParseScope(scope);
        await authority.EnsureAsync(actorUserId, level, scopeId, cancellationToken);
        var revisions = await settings.ListRevisionsAsync(level, OwnScopeId(level, scopeId), cancellationToken);
        return revisions.Select(revision => revision.MapToResponse()).ToList();
    }

    private async Task<SearchScopeConfigurationResponse> BuildScopeAsync(SearchConfigurationScope level, Guid? scopeId, Guid? tenantOfScope, CancellationToken cancellationToken)
    {
        var parents = await resolver.ReadParentLayersAsync(level, tenantOfScope, cancellationToken);
        var own = await resolver.ReadLayerAsync(level, scopeId, cancellationToken);
        var revision = await settings.FindLatestRevisionAsync(level, scopeId, cancellationToken);
        return SearchFieldConfigurationRules.Resolve([.. parents, own]).MapToScopeResponse(level, scopeId, revision, own);
    }

    private static Guid? OwnScopeId(SearchConfigurationScope level, Guid? scopeId) => level == SearchConfigurationScope.Platform ? null : scopeId;
}
