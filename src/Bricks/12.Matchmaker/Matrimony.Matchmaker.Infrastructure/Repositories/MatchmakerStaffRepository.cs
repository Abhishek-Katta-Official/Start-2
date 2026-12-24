using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.Matchmaker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Matchmaker.Infrastructure.Repositories;

public sealed class MatchmakerStaffRepository(MatchmakerDbContext context) : IMatchmakerStaffRepository
{
    private IQueryable<MatchmakerStaff> AcrossTenants => context.MatchmakerStaff.IgnoreQueryFilters().Where(entity => !entity.IsDeleted);

    public MatchmakerStaff Add(MatchmakerStaff matchmaker) => context.MatchmakerStaff.Add(matchmaker).Entity;

    public Task<bool> HasOpenRecordAsync(Guid userId, CancellationToken cancellationToken) =>
        AcrossTenants.AnyAsync(entity => entity.UserId == userId && entity.Status != MatchmakerStaffStatus.Archived, cancellationToken);

    public async Task<IReadOnlyDictionary<Guid, int>> CountOpenByBranchAsync(IReadOnlyCollection<Guid> branchIds, CancellationToken cancellationToken) =>
        await AcrossTenants
            .Where(entity => branchIds.Contains(entity.BranchId) && entity.Status != MatchmakerStaffStatus.Archived)
            .GroupBy(entity => entity.BranchId)
            .ToDictionaryAsync(group => group.Key, group => group.Count(), cancellationToken);

    public Task<MatchmakerStaff?> FindAsync(Guid id, CancellationToken cancellationToken) =>
        context.MatchmakerStaff.AsNoTracking().FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<MatchmakerStaff>> ListAsync(CancellationToken cancellationToken) =>
        await context.MatchmakerStaff
            .AsNoTracking()
            .OrderBy(entity => entity.CreatedOn)
            .ToListAsync(cancellationToken);

    public Task<MatchmakerStaff?> FindInAnyTenantAsync(Guid id, CancellationToken cancellationToken) =>
        AcrossTenants.FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);

    public async Task<IReadOnlyList<MatchmakerStaff>> ListInAnyTenantAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) =>
        await AcrossTenants.AsNoTracking().Where(entity => ids.Contains(entity.Id)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MatchmakerStaff>> ListInScopeAsync(MatchmakerScopeFilter scope, CancellationToken cancellationToken) =>
        await AcrossTenants
            .AsNoTracking()
            .Where(entity => scope.IsPlatformWide || scope.TenantIds.Contains(entity.TenantId) || scope.BranchIds.Contains(entity.BranchId))
            .OrderBy(entity => entity.DisplayName)
            .ToListAsync(cancellationToken);
}
