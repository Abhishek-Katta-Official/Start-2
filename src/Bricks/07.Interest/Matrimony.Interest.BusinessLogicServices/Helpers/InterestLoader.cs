using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Rules;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestLoader(IInterestRequestRepository interests, IInterestConnectionRepository connections, IInterestPolicyRepository policies)
{
    public async Task<InterestRequest> RequireAsync(Guid interestId, CancellationToken cancellationToken) =>
        await interests.FindAsync(interestId, cancellationToken) ?? throw InterestErrors.NotFound();

    public async Task<InterestRequest> RequireForMemberAsync(Guid interestId, Guid memberUserId, CancellationToken cancellationToken) =>
        await interests.FindAsync(interestId, cancellationToken) is { } interest && interest.Involves(memberUserId) ? interest : throw InterestErrors.NotFound();

    public async Task<InterestConnection> RequireConnectionForMemberAsync(Guid connectionId, Guid memberUserId, CancellationToken cancellationToken) =>
        await connections.FindAsync(connectionId, cancellationToken) is { } connection && connection.Includes(memberUserId) ? connection : throw InterestErrors.ConnectionNotFound();

    public async Task<InterestPolicy> RequirePolicyAsync(Guid policyId, CancellationToken cancellationToken) =>
        await policies.FindAsync(policyId, cancellationToken) ?? throw InterestErrors.PolicyNotFound();
}
