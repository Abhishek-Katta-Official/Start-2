using Matrimony.DataLayer;
using Matrimony.Interest.Domain.Entities;
using Matrimony.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace Matrimony.Interest.Infrastructure.Persistence;

public sealed class InterestDbContext(DbContextOptions<InterestDbContext> options, ITenantContext tenantContext)
    : MatrimonyDbContext(options, tenantContext)
{
    public const string SchemaName = "engagement";

    protected override string Schema => SchemaName;

    public DbSet<InterestRequest> InterestRequests => Set<InterestRequest>();

    public DbSet<EngagementSettings> EngagementSettings => Set<EngagementSettings>();
}
