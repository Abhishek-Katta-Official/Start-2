using Matrimony.PrivacySafety.Domain.Entities;
using Matrimony.PrivacySafety.Domain.Enums;
using Matrimony.PrivacySafety.Domain.Repositories;
using Matrimony.PrivacySafety.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.PrivacySafety.Infrastructure.Repositories;

public sealed class SafetyRestrictionRepository(PrivacySafetyDbContext context) : ISafetyRestrictionRepository
{
    public void Add(SafetyRestriction restriction) => context.SafetyRestrictions.Add(restriction);

    public Task<SafetyRestriction?> FindAsync(Guid restrictionId, CancellationToken cancellationToken) =>
        context.SafetyRestrictions.FirstOrDefaultAsync(restriction => restriction.Id == restrictionId, cancellationToken);

    public async Task<IReadOnlyList<SafetyRestriction>> ListBySubjectAsync(Guid subjectUserId, CancellationToken cancellationToken) =>
        await context.SafetyRestrictions.AsNoTracking()
            .Where(restriction => restriction.SubjectUserId == subjectUserId)
            .OrderByDescending(restriction => restriction.CreatedOn)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<SafetyRestriction>> ListPendingApprovalAsync(int take, CancellationToken cancellationToken) =>
        await context.SafetyRestrictions.AsNoTracking()
            .Where(restriction => restriction.Status == RestrictionStatus.PendingApproval)
            .OrderBy(restriction => restriction.CreatedOn)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<SafetyRestriction>> ListDueToExpireAsync(DateTimeOffset now, int take, CancellationToken cancellationToken) =>
        await context.SafetyRestrictions
            .Where(restriction => restriction.Status == RestrictionStatus.Active && restriction.EndsOn != null && restriction.EndsOn <= now)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlySet<RestrictionType>> ListTypesInForceAsync(Guid subjectUserId, DateTimeOffset now, CancellationToken cancellationToken) =>
        (await InForce(now).Where(restriction => restriction.SubjectUserId == subjectUserId).Select(restriction => restriction.RestrictionType).ToListAsync(cancellationToken)).ToHashSet();

    public async Task<IReadOnlyList<Guid>> ListSubjectIdsInForceAsync(IReadOnlyCollection<RestrictionType> types, DateTimeOffset now, CancellationToken cancellationToken) =>
        await InForce(now).Where(restriction => types.Contains(restriction.RestrictionType)).Select(restriction => restriction.SubjectUserId).Distinct().ToListAsync(cancellationToken);

    public Task<int> CountInForceAsync(DateTimeOffset now, CancellationToken cancellationToken) => InForce(now).CountAsync(cancellationToken);

    private IQueryable<SafetyRestriction> InForce(DateTimeOffset now) =>
        context.SafetyRestrictions.AsNoTracking().Where(restriction => restriction.Status == RestrictionStatus.Active && (restriction.EndsOn == null || restriction.EndsOn > now));
}
