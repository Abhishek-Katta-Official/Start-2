using Matrimony.Interest.BusinessLogicServices.Helpers;
using Matrimony.Interest.BusinessLogicServices.Interfaces;
using Matrimony.Interest.BusinessLogicServices.Mappers;
using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.DTOs.Requests;
using Matrimony.Interest.DTOs.Responses;
using Matrimony.SharedKernel;

namespace Matrimony.Interest.BusinessLogicServices.Services;

public sealed class InterestPolicyService(
    IInterestPolicyRepository policies,
    InterestPolicyReader reader,
    InterestPolicyAuthority authority,
    InterestPolicyPublisher publisher,
    InterestLoader loader) : IInterestPolicyService
{
    public async Task<EffectiveInterestPolicyResponse> ReadEffectiveAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        (await reader.ReadForMemberAsync(memberUserId, cancellationToken)).MapToResponse();

    public async Task<IReadOnlyList<InterestPolicyResponse>> ListAsync(string? scope, Guid? scopeId, CancellationToken cancellationToken) =>
        (await policies.ListAsync(EnumReader.ReadOptional<InterestPolicyScope>(scope, "Scope"), scopeId, cancellationToken)).Select(policy => policy.MapToResponse()).ToList();

    public async Task<InterestPolicyResponse> CreateDraftAsync(Guid userId, InterestPolicyRequest request, CancellationToken cancellationToken)
    {
        var scope = EnumReader.Read<InterestPolicyScope>(request.Scope, "Scope");
        await authority.EnsureCanManageAsync(userId, scope, request.ScopeId, cancellationToken);
        var policy = InterestPolicy.CreateDraft(scope, request.ScopeId, await policies.NextVersionAsync(scope, request.ScopeId, cancellationToken), request.Settings.MapToSettings(), request.Notes);
        await authority.EnsureTightensParentAsync(policy, cancellationToken);
        return (await publisher.SaveDraftAsync(userId, policies.Add(policy), Domain.Rules.InterestAuditActions.PolicyDrafted, cancellationToken)).MapToResponse();
    }

    public async Task<InterestPolicyResponse> UpdateDraftAsync(Guid userId, Guid policyId, InterestPolicyRequest request, CancellationToken cancellationToken)
    {
        var policy = await loader.RequirePolicyAsync(policyId, cancellationToken);
        await authority.EnsureCanManageAsync(userId, policy.Scope, policy.ScopeId, cancellationToken);
        policy.Update(request.Settings.MapToSettings(), request.Notes);
        await authority.EnsureTightensParentAsync(policy, cancellationToken);
        return (await publisher.SaveDraftAsync(userId, policy, Domain.Rules.InterestAuditActions.PolicyUpdated, cancellationToken)).MapToResponse();
    }

    public async Task<InterestPolicyResponse> PublishAsync(Guid userId, Guid policyId, CancellationToken cancellationToken)
    {
        var policy = await loader.RequirePolicyAsync(policyId, cancellationToken);
        await authority.EnsureCanManageAsync(userId, policy.Scope, policy.ScopeId, cancellationToken);
        await authority.EnsureTightensParentAsync(policy, cancellationToken);
        return (await publisher.PublishAsync(userId, policy, cancellationToken)).MapToResponse();
    }
}
