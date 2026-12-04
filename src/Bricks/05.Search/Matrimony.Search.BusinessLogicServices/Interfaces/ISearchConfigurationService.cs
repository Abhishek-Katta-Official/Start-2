using Matrimony.Search.DTOs.Requests;
using Matrimony.Search.DTOs.Responses;

namespace Matrimony.Search.BusinessLogicServices.Interfaces;

public interface ISearchConfigurationService
{
    Task<IReadOnlyList<SearchFieldResponse>> ListEffectiveFieldsAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken);

    Task<SearchScopeConfigurationResponse> ReadScopeAsync(string scope, Guid? scopeId, Guid actorUserId, CancellationToken cancellationToken);

    Task<SearchScopeConfigurationResponse> ReplaceScopeAsync(string scope, Guid? scopeId, ReplaceSearchFieldOverridesRequest request, Guid actorUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<SearchConfigurationRevisionResponse>> ListRevisionsAsync(string scope, Guid? scopeId, Guid actorUserId, CancellationToken cancellationToken);
}
