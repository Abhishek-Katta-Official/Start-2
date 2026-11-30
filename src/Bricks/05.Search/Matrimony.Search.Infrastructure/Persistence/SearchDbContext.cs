using Matrimony.Search.Domain.Entities;
using Matrimony.DataLayer;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Search.Infrastructure.Persistence;

public sealed class SearchDbContext(DbContextOptions<SearchDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "search";

    protected override string Schema => SchemaName;

    public DbSet<SavedSearch> SavedSearches => Set<SavedSearch>();
}
