using Matrimony.Interest.DTOs.Requests;
using Matrimony.Interest.DTOs.Responses;

namespace Matrimony.Interest.BusinessLogicServices.Interfaces;

public interface IInterestPolicyService
{
    Task<EffectiveInterestPolicyResponse> ReadEffectiveAsync(Guid memberUserId, CancellationToken cancellationToken);

    Task<IReadOnlyList<InterestPolicyResponse>> ListAsync(string? scope, Guid? scopeId, CancellationToken cancellationToken);

    Task<InterestPolicyResponse> CreateDraftAsync(Guid userId, InterestPolicyRequest request, CancellationToken cancellationToken);

    Task<InterestPolicyResponse> UpdateDraftAsync(Guid userId, Guid policyId, InterestPolicyRequest request, CancellationToken cancellationToken);

    Task<InterestPolicyResponse> PublishAsync(Guid userId, Guid policyId, CancellationToken cancellationToken);
}
