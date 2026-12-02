using Matrimony.Profile.DTOs.Requests;
using Matrimony.Profile.DTOs.Responses;

namespace Matrimony.Profile.BusinessLogicServices.Interfaces;

public interface IProfileConfigurationService
{
    Task<IReadOnlyList<ProfileFieldResponse>> ListEffectiveAsync(Guid? tenantId, Guid? branchId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProfileFieldResponse>> ListForMemberAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<ProfileScopeConfigurationResponse> ReadScopeAsync(string scope, Guid? scopeId, Guid actorUserId, CancellationToken cancellationToken);

    Task<ProfileScopeConfigurationResponse> ReplaceScopeAsync(string scope, Guid? scopeId, ReplaceFieldOverridesRequest request, Guid actorUserId, CancellationToken cancellationToken);
}
