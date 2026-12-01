using Matrimony.Matching.Domain.Entities;
using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Matching.Infrastructure.Persistence;

public sealed class MatchingDbContext(DbContextOptions<MatchingDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "matching";

    protected override string Schema => SchemaName;

    public DbSet<MatchCandidate> MatchCandidates => Set<MatchCandidate>();

    public DbSet<MatchScoringSettings> MatchScoringSettings => Set<MatchScoringSettings>();

    public DbSet<MatchRecommendation> MatchRecommendations => Set<MatchRecommendation>();

    public DbSet<MatchOverride> MatchOverrides => Set<MatchOverride>();
}
