using Matrimony.Member.Domain.Entities;
using Matrimony.Member.Domain.Enums;
using Matrimony.Member.Domain.Repositories;
using Matrimony.Member.Domain.Rules;
using Matrimony.Member.DTOs.Requests;
using Matrimony.SharedKernel;

namespace Matrimony.Member.BusinessLogicServices.Helpers;

public sealed class MemberSequenceWriter(IMemberNumberSequenceRepository sequences, TenantScopeGuard tenantScope)
{
    public async Task<MemberNumberSequence> SaveAsync(Guid actorUserId, Guid? sequenceId, SaveSequenceRequest request, CancellationToken cancellationToken)
    {
        await EnsureScopeAsync(actorUserId, request, cancellationToken);
        var all = await sequences.ListAsync(cancellationToken);
        EnsurePrefixFree(all, sequenceId, request.Prefix);
        var sequence = sequenceId is { } id ? all.FirstOrDefault(item => item.Id == id) ?? throw MemberErrors.NotFound() : sequences.Add(MemberNumberSequence.Create(request.TenantId, request.BranchId, request.Prefix, request.NumberLength, SequenceResetPeriod.Never));
        Apply(sequence, request, all);
        return sequence;
    }

    private async Task EnsureScopeAsync(Guid actorUserId, SaveSequenceRequest request, CancellationToken cancellationToken)
    {
        if (request.BranchId is { } branchId) await tenantScope.EnsureBranchAsync(actorUserId, branchId, cancellationToken);
        else if (request.TenantId is { } tenantId) await tenantScope.EnsureTenantAsync(actorUserId, tenantId, cancellationToken);
    }

    private static void EnsurePrefixFree(IReadOnlyList<MemberNumberSequence> all, Guid? sequenceId, string prefix)
    {
        if (all.Any(item => item.Id != sequenceId && string.Equals(item.Prefix, prefix.Trim(), StringComparison.OrdinalIgnoreCase))) throw RecordErrors.CodeTaken();
    }

    private static void Apply(MemberNumberSequence sequence, SaveSequenceRequest request, IReadOnlyList<MemberNumberSequence> all)
    {
        sequence.Configure(request.Prefix, request.NumberLength, EnumReader.Read<SequenceResetPeriod>(request.ResetPeriod, "Reset period"));
        if (request.IsActive) all.Where(item => item.Id != sequence.Id && item.IsActive && item.TenantId == sequence.TenantId && item.BranchId == sequence.BranchId).ToList().ForEach(item => item.ChangeActive(false));
        sequence.ChangeActive(request.IsActive);
    }
}
