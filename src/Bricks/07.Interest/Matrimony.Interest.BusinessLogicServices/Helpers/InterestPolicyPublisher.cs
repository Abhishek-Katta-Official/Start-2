using Matrimony.Interest.Domain.Entities;
using Matrimony.Interest.Domain.Enums;
using Matrimony.Interest.Domain.Repositories;
using Matrimony.Interest.Domain.Rules;
using Matrimony.Interest.Domain.Values;
using Matrimony.SharedKernel.Interests;

namespace Matrimony.Interest.BusinessLogicServices.Helpers;

public sealed class InterestPolicyPublisher(IInterestPolicyRepository policies, InterestEventWriter events, InterestAuditWriter audits, InterestCommitter committer, InterestClock clock)
{
    public async Task<InterestPolicy> SaveDraftAsync(Guid userId, InterestPolicy policy, string auditAction, CancellationToken cancellationToken)
    {
        audits.Write(new InterestAuditEntry(auditAction, PolicyId: policy.Id, Metadata: $"scope={policy.Scope};version={policy.Version}"), ChangeBy(userId));
        await committer.CommitAsync(cancellationToken);
        return policy;
    }

    public async Task<InterestPolicy> PublishAsync(Guid userId, InterestPolicy policy, CancellationToken cancellationToken)
    {
        var change = ChangeBy(userId);
        (await policies.FindPublishedAsync(policy.Scope, policy.ScopeId, cancellationToken))?.Supersede(change.Now);
        policy.Publish(userId, change.Now);
        events.WritePolicy(InterestEventTypes.InterestPolicyPublished, policy, change);
        return await SaveDraftAsync(userId, policy, InterestAuditActions.PolicyPublished, cancellationToken);
    }

    private InterestChange ChangeBy(Guid userId) => clock.Change(new InterestActor(userId, userId, InterestSource.Admin));
}
