using Matrimony.Matching.Domain.Entities;
using Matrimony.Matching.Domain.Repositories;
using Matrimony.Matching.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Matching.Infrastructure.Repositories;

public sealed class MatchScoringSettingsRepository(MatchingDbContext context) : IMatchScoringSettingsRepository
{
    public MatchScoringSettings Add(MatchScoringSettings entity) => context.MatchScoringSettings.Add(entity).Entity;

    public Task<MatchScoringSettings?> FindCurrentAsync(CancellationToken cancellationToken) =>
        context.MatchScoringSettings.OrderByDescending(settings => settings.CreatedOn).FirstOrDefaultAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => context.SaveChangesAsync(cancellationToken);
}
