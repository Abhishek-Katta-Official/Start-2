using Matrimony.SharedKernel.Authorization;
using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Domain.Rules;
using Matrimony.Verification.Domain.Values;

namespace Matrimony.Verification.BusinessLogicServices.Helpers;

public sealed class VerificationCaseLoader(IVerificationCaseRepository cases, IVerificationEvidenceRepository evidence, IVerificationRecordRepository records, IVerificationAuditRepository audit, IStaffScopeReader scopes)
{
    public async Task<VerificationCase> RequireForMemberAsync(VerificationActor actor, Guid caseId, CancellationToken cancellationToken) =>
        await cases.FindAsync(caseId, cancellationToken) is { } item && item.MemberUserId == actor.MemberUserId ? item : throw VerificationErrors.NotFound();

    public async Task<VerificationCase> RequireForStaffAsync(Guid staffUserId, Guid caseId, CancellationToken cancellationToken)
    {
        var item = await cases.FindAsync(caseId, cancellationToken) ?? throw VerificationErrors.NotFound();
        var scope = await scopes.ReadAsync(staffUserId, cancellationToken);
        return scope.CoversPlacement(new(item.PlacedTenantId, item.PlacedBranchId)) ? item : throw VerificationErrors.NotFound();
    }

    public Task<IReadOnlyList<VerificationEvidence>> ListEvidenceAsync(VerificationCase item, CancellationToken cancellationToken) => evidence.ListAsync([item.Id], cancellationToken);

    public async Task RequireEvidenceAsync(VerificationCase item, CancellationToken cancellationToken)
    {
        if ((await ListEvidenceAsync(item, cancellationToken)).Count == 0) throw VerificationErrors.Invalid("evidence_required", "Add at least one document first.");
    }

    public async Task<VerificationCaseFile> ReadFileAsync(VerificationCase item, Guid staffUserId, CancellationToken cancellationToken) =>
        new(
            item,
            await ListEvidenceAsync(item, cancellationToken),
            await records.ListReviewsAsync(item.Id, cancellationToken),
            await records.FindOpenAppealAsync(item.Id, cancellationToken),
            await audit.ListOpenedEvidenceIdsAsync(item.Id, staffUserId, cancellationToken));
}
