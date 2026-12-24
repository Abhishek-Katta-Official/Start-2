using Matrimony.Verification.Domain.Entities;
using Matrimony.Verification.Domain.Enums;
using Matrimony.Verification.Domain.Repositories;
using Matrimony.Verification.Domain.Rules;
using Matrimony.Verification.Domain.Values;
using Matrimony.Verification.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Verification.Infrastructure.Repositories;

public sealed class VerificationCaseRepository(VerificationDbContext context) : IVerificationCaseRepository
{
    public void Add(VerificationCase item) => context.VerificationCases.Add(item);

    public Task<VerificationCase?> FindAsync(Guid caseId, CancellationToken cancellationToken) =>
        context.VerificationCases.FirstOrDefaultAsync(item => item.Id == caseId, cancellationToken);

    public async Task<IReadOnlyList<VerificationCase>> ListByMemberAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await context.VerificationCases.Where(item => item.MemberUserId == memberUserId).OrderByDescending(item => item.RequestedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<VerificationCase>> ListVerifiedAsync(IReadOnlyCollection<Guid> memberUserIds, DateTimeOffset now, CancellationToken cancellationToken) =>
        await context.VerificationCases.AsNoTracking()
            .Where(item => memberUserIds.Contains(item.MemberUserId) && item.Status == VerificationCaseStatus.Verified && (item.ValidUntil == null || item.ValidUntil > now))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<VerificationCase>> ListInScopeAsync(VerificationScopeFilter scope, IReadOnlyCollection<VerificationCaseStatus> statuses, int take, CancellationToken cancellationToken) =>
        await context.VerificationCases.AsNoTracking()
            .Where(item => statuses.Contains(item.Status))
            .Where(item => scope.IsPlatformWide || (item.PlacedTenantId != null && scope.TenantIds.Contains(item.PlacedTenantId.Value)) || (item.PlacedBranchId != null && scope.BranchIds.Contains(item.PlacedBranchId.Value)))
            .OrderBy(item => item.SubmittedOn)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<VerificationCase>> ListDueToExpireAsync(DateTimeOffset now, int take, CancellationToken cancellationToken) =>
        await context.VerificationCases.Where(item => item.Status == VerificationCaseStatus.Verified && item.ValidUntil <= now).Take(take).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<VerificationCase>> ListDueForReminderAsync(DateTimeOffset now, int take, CancellationToken cancellationToken)
    {
        var limit = now + VerificationPolicy.RenewalWindow;
        return await context.VerificationCases.Where(item => item.Status == VerificationCaseStatus.Verified && item.ExpiryReminderSentOn == null && item.ValidUntil <= limit).Take(take).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<VerificationCase>> ListDueForPurgeAsync(DateTimeOffset now, int take, CancellationToken cancellationToken) =>
        await context.VerificationCases.Where(item => item.EvidenceRetainedUntil <= now).Take(take).ToListAsync(cancellationToken);
}
