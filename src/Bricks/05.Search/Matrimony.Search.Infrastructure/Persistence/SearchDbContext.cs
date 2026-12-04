using Matrimony.DataLayer;
using Matrimony.Search.Domain.Entities;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Search.Infrastructure.Persistence;

public sealed class SearchDbContext(DbContextOptions<SearchDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "search";

    protected override string Schema => SchemaName;

    public DbSet<SavedSearch> SavedSearches => Set<SavedSearch>();

    public DbSet<CandidateSearchDocument> CandidateSearchDocuments => Set<CandidateSearchDocument>();

    public DbSet<SearchExecution> SearchExecutions => Set<SearchExecution>();

    public DbSet<SearchFieldSetting> SearchFieldSettings => Set<SearchFieldSetting>();

    public DbSet<SearchConfigurationRevision> SearchConfigurationRevisions => Set<SearchConfigurationRevision>();
}
