using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberNumberIssuer(IMemberNumberSequenceRepository sequences)
{
    public async Task<string> IssueAsync(Guid? tenantId, Guid? branchId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var sequence = SelectSequence((await sequences.ListAsync(cancellationToken)).Where(item => item.IsActive).ToList(), tenantId, branchId);
        var value = await sequences.IncrementAsync(sequence.Id, now, cancellationToken);
        return sequence.Format(value, now);
    }

    private static MemberNumberSequence SelectSequence(IReadOnlyList<MemberNumberSequence> active, Guid? tenantId, Guid? branchId) =>
        active.FirstOrDefault(item => branchId != null && item.BranchId == branchId)
        ?? active.FirstOrDefault(item => tenantId != null && item.TenantId == tenantId && item.BranchId == null)
        ?? active.FirstOrDefault(item => item.TenantId == null && item.BranchId == null)
        ?? throw RecordErrors.SequenceInvalid();
}
