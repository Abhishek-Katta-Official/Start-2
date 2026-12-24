using Matrimony.Matchmaker.Domain.Entities;
using Matrimony.Matchmaker.Domain.Repositories;
using Matrimony.Matchmaker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Matchmaker.Infrastructure.Repositories;

public sealed class MatchmakerActivityRepository(MatchmakerDbContext context) : IMatchmakerActivityRepository
{
    public void Add(MatchmakerActivity activity) => context.MatchmakerActivities.Add(activity);

    public Task<bool> IsRecordedAsync(Guid sourceEventId, Guid memberUserId, CancellationToken cancellationToken) =>
        context.MatchmakerActivities.AnyAsync(activity => activity.SourceEventId == sourceEventId && activity.MemberUserId == memberUserId, cancellationToken);

    public async Task<IReadOnlyList<MatchmakerActivity>> ListAboutRecordAsync(Guid matchmakerId, int take, CancellationToken cancellationToken) =>
        await context.MatchmakerActivities.AsNoTracking()
            .Where(activity => activity.MatchmakerId == matchmakerId && activity.MemberUserId == null)
            .OrderByDescending(activity => activity.OccurredOn)
            .Take(take)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<MatchmakerActivity>> ListLatestAsync(Guid memberUserId, Guid? tenantId, int take, CancellationToken cancellationToken) =>
        await context.MatchmakerActivities.AsNoTracking()
            .Where(activity => activity.MemberUserId == memberUserId && (tenantId == null || activity.TenantId == tenantId))
            .OrderByDescending(activity => activity.OccurredOn)
            .ThenBy(activity => activity.Action)
            .Take(take)
            .ToListAsync(cancellationToken);
}
