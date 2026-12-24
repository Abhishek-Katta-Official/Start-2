using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Enums;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Domain.Values;
using Matrimony.Matchmaker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Matchmaker.Infrastructure.Repositories;

public sealed class MatchmakerAssignmentRepository(MatchmakerDbContext context) : IMatchmakerAssignmentRepository
{
    private IQueryable<MatchmakerAssignment> Active => context.MatchmakerAssignments.Where(assignment => assignment.Status == MatchmakerAssignmentStatus.Active);

    public MatchmakerAssignment Add(MatchmakerAssignment assignment) => context.MatchmakerAssignments.Add(assignment).Entity;

    public void RequireUnchanged(MatchmakerAssignment assignment) =>
        context.Entry(assignment).Property(entity => entity.LastServedOn).IsModified = true;

    public Task<MatchmakerAssignment?> FindActiveAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        Active.FirstOrDefaultAsync(assignment => assignment.MemberUserId == memberUserId, cancellationToken);

    public Task<MatchmakerAssignment?> ReadActiveAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        Active.AsNoTracking().FirstOrDefaultAsync(assignment => assignment.MemberUserId == memberUserId, cancellationToken);

    public Task<MatchmakerAssignment?> ReadServingAsync(Guid memberUserId, Guid matchmakerUserId, DateTimeOffset servedOn, CancellationToken cancellationToken) =>
        context.MatchmakerAssignments.AsNoTracking()
            .Where(assignment => assignment.MemberUserId == memberUserId && assignment.MatchmakerUserId == matchmakerUserId)
            .Where(assignment => assignment.AssignedOn <= servedOn && (assignment.EndedOn == null || assignment.EndedOn >= servedOn))
            .OrderByDescending(assignment => assignment.AssignedOn)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<MatchmakerAssignment>> ListByMemberAsync(Guid memberUserId, CancellationToken cancellationToken) =>
        await context.MatchmakerAssignments.AsNoTracking().Where(assignment => assignment.MemberUserId == memberUserId).OrderByDescending(assignment => assignment.AssignedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MatchmakerAssignment>> ListActiveByMatchmakerUserAsync(Guid matchmakerUserId, CancellationToken cancellationToken) =>
        await Active.AsNoTracking().Where(assignment => assignment.MatchmakerUserId == matchmakerUserId).OrderByDescending(assignment => assignment.AssignedOn).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MatchmakerAssignment>> ListActiveInScopeAsync(MatchmakerScopeFilter scope, CancellationToken cancellationToken) =>
        await Active.AsNoTracking()
            .Where(assignment => scope.IsPlatformWide || scope.TenantIds.Contains(assignment.TenantId) || scope.BranchIds.Contains(assignment.BranchId))
            .OrderByDescending(assignment => assignment.AssignedOn)
            .ToListAsync(cancellationToken);

    public Task<int> CountActiveAsync(Guid matchmakerId, CancellationToken cancellationToken) =>
        Active.CountAsync(assignment => assignment.MatchmakerId == matchmakerId, cancellationToken);

    public async Task<IReadOnlyList<MatchmakerCaseload>> ListCaseloadsAsync(IReadOnlyCollection<Guid> matchmakerIds, CancellationToken cancellationToken) =>
        await Active
            .Where(assignment => matchmakerIds.Contains(assignment.MatchmakerId))
            .GroupBy(assignment => assignment.MatchmakerId)
            .Select(group => new MatchmakerCaseload(group.Key, group.Count(), group.Count(assignment => assignment.ChangeRequestedOn != null)))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlySet<Guid>> ListEverAssignedMembersAsync(CancellationToken cancellationToken) =>
        (await context.MatchmakerAssignments.Select(assignment => assignment.MemberUserId).Distinct().ToListAsync(cancellationToken)).ToHashSet();
}
